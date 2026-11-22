# Player Weapon Sounds and Item Tags Migration

> **Status:** Complete
> **Author:** Claude Opus 5.5 (planner)
> **Source:** Direct request (orchestrated): "Player weapon sounds. Per-gun shot sounds (the three pistols and the SMG burst) need a new Expedition Framework feature. Melee sounds by tag wait on the item_tags plan, which also needs the ApplyStats patch."
> **Parent:** 2611220519-item-sound-walkthrough.md
> **Related Projex:** EF `.projex/closed/` 2611220519-item-tags-and-weapon-tags-walkthrough.md (§ Consumer Breakage), 2611220519-item-sound-walkthrough.md, 2611220519-item-sound-plan.md (§ NE Consumer Notes); NE closed/2611220215-enemy-attacks-and-fight-sounds-walkthrough.md (Recommendations)
> **Worktree:** Yes
> **Log:** 2611220724-player-weapon-sounds-and-item-tags-migration-log.md
> **Completed:** 2026-11-22
> **Walkthrough:** 2611220724-player-weapon-sounds-and-item-tags-migration-walkthrough.md
> **Partial Execution:** post-audit level fix for `pistol_shot` (re-rendered at −5.5 dB from source, so it sits under `pistol_1911` by loudness) and the `defeated` fall-delay comment completed via [closed/2611220908-pistol-shot-level-and-fall-delay-comment-patch.md](closed/2611220908-pistol-shot-level-and-fall-delay-comment-patch.md)

---

## Summary

EF main (0022c86) renamed `item_groups` to `item_tags`, replaced the `stuns` stat with the `stun` tag, tagged the game's weapons with the damage vocabulary, and added a per-item `sound` to `item_stats`. NE at d221e22 no longer loads on it, and its stun weapons would stop stunning without any error. This plan migrates NE (two edits, output byte-identical to the old engine), then uses the new features: four new oggs give the game's pistols and the SMGs their own shots, and a player melee blow now sounds like its outcome, as an enemy's already does: a cutting weapon's hit slashes (one of two, picked each hit), every other hit punches, and a miss only whooshes.

**Scope:** NE repo only: `ExpeditionFramework/rules.json`, `ExpeditionFramework/combat.json`, four docs, `CREDITS.md`, plus untracked `Sounds/` and `sfx/index.txt` in the main checkout. No EF change.
**Estimated Changes:** 7 tracked files (2 pack JSON, 4 docs, CREDITS.md); 4 new untracked oggs; 1 untracked index edit.

---

## Objective

### Problem / Gap / Need
1. **NE fails to load** on EF main: rules.json:3 `"item_groups"` → problem `unknown section "item_groups"`, no areas.
2. **Stun weapons stop stunning silently**: combat.json:242 reads `item.stuns`, which is now always 0 (EF moved tazer/stun_baton/stun_gun to the `stun` tag).
3. Docs and comments still name the `stuns` stat.
4. The human's sfx notes ask for three pistol shots mapped stably to pistols (two "tuned down a bit") and the fnp90 burst for SMGs. EF now supports this with `item_stats.<id>.sound`.
5. Player melee plays one press sound for every weapon, hit or miss: the game's item sound (or `punch`), then `whoosh` on a miss. The human's slash note asks for a random pick, and only on a hit (sfx/index.txt:190 "Randomly pick for slash attacks that hit."), which is how the enemy rule already plays slashes (combat.json:80-85). EF's weapon tags make the `cut` test possible for the player's weapons.

### Success Criteria
- [ ] SC1: rules.json has `"item_tags"` and no `"item_groups"`; combat.json has no `item.stuns` and reads `item.#stun` for both `stuns` and `soft`.
- [ ] SC2: After Step 2, on EF main, lint output (without the summary line) and `run --runs 4000 --digest --tally` output are byte-identical to the old-engine (EF 2516c4f) baseline on NE d221e22. Lint ends `0 error(s), 31 warning(s)`.
- [ ] SC3: `Sounds/pistol_9mm.ogg`, `pistol_shot.ogg`, `pistol_1911.ogg`, `smg_burst.ogg` exist (vorbis, 48 kHz stereo), trimmed to the lengths in Step 3, with no leading silence of 0.05 s or more; the two "tune down" files are 3 dB below source.
- [ ] SC4: Every game gun and `gsx_compact_smg` resolves to the sound in § Sound Map, and no pack sound reaches a game melee weapon (checked by `check_item_sounds.py`, 22 items, 0 mismatches).
- [ ] SC5: Every `"sound"`/`"audio"` id `night_expeditions:<name>` in the pack JSON has `<repo-root>/Sounds/<name>.ogg`.
- [ ] SC6: CREDITS.md credits the four files; sfx/index.txt has a `[DONE]` line for each of the four sources and updated punch/slash lines.
- [ ] SC7: Docs say `stun` tag, not `stuns` stat (melee.md, non-lethal.md, testing.md, rules.json comment), and describe gun and melee sounds (rules.md, melee.md, extending.md).
- [ ] SC8: After Step 4, lint/run/digest still match the Step 1 baseline (item sounds are not props, EfSim's bridge ignores every sound, and the new `cond` reads no dice), `matched.py` keeps its baseline exit code, and NE builds into a scratch InstallDir.
- [ ] SC9: Player melee makes one swing sound per press, chosen by the outcome: the `melee` and `gun_butt` actions have no press sound; `swing_hit` plays `slash_1` or `slash_2` at random for a `#cut` weapon and `punch` for every other hit (fists and gun butt included); `swing_miss` keeps `whoosh`; `body_fall` still lands about 0.45 s after the blow.

### Out of Scope
- Any EF change (sound-spec objects with volume/pitch/pools as item sounds, unsetting a pack sound, Gunsmith gun tags).
- Gunsmith's pistols (`gsx_pocket_pistol`, `gsx_service_10`, `gsx_gilded_pistol`, `gsx_hand_cannon`, `gsx_malorian`, `gsx_ll_pistol`), the revolvers, the shotgun, Gunsmith's carbine/riot/slug guns: they keep their own sounds.
- Dropping NE's `non_lethal` tags on tazer/stun_baton/stun_gun (now redundant with `#stun` for melee softness, but harmless, and docs/non-lethal.md presents them as the example of the tag). Not removed.
- Renaming the `swing_hit` param `stuns` (NE's own name; EF walkthrough says it may stay).
- ~~Hit-time melee sounds (a sound chosen on hit vs miss) and random slash picks for the player: EF item sounds are one id played on press.~~ Superseded 2026-11-22: in scope (Step 4), played from `swing_hit` as effects instead of as item sounds.
- `#cut`/`#pierce`/`#blunt` item `sound` entries: the melee press no longer plays an item sound, so they would do nothing.
- A stab sound for `#pierce` or a zap for the tazer and stun gun: sfx/ has no source for either; those hits punch (see Open Questions).
- Installing into `../../Mods` (the game may be running).

---

## Context

### Current State
- rules.json:3 `"item_groups": { ... }` (values valid as `item_tags` unchanged). rules.json:25-29 comment, :30-39 `item_stats` (tazer/stun_baton/stun_gun `non_lethal`, glass_shard_shiv/pipe_weapon `makeshift`, hatchet, revolver tags).
- combat.json:207 shoot action `"sound": "item", "sound_else": "pistol_fire"`; :237 melee action `"sound": "item", "sound_else": "night_expeditions:punch"`; :241-242 comment + `swing_hit { ..., "stuns": "item.stuns", "soft": "item.#non_lethal || item.stuns" }`; :255 gun_butt fixed `night_expeditions:punch`; :70-74 `swing_miss` plays `whoosh`.
- EF: `"sound": "item"` calls `PlayItemSound(item, sound_else)` (EF src/Core/ExpeditionRun.cs:1048). GameSounds.PlayItem (EF src/Game/GameSounds.cs) picks the pack sound (`RunItem.PackSound`), else the game's `weapon.soundUse`, else `sound_else`. A firearm's pack sound plays whole on the shot channel. Any other item's sound goes through `Play`, and the press's dice sound may cut it short. EfSim's KitBridge.PlayItemSound is a no-op, so item sounds never reach digests.
- EF `#tag` order: the item's own entry wins. Otherwise `#tag` entries apply in first-appearance order (framework, then packs in load order, files in include order, top to bottom), and the later one wins. EF main.json's only `#tag` keys are `#melee` and `#firearm`, and neither has a sound.
- EF main.json weapon tags (docs/combat.md § The game's weapons): cut: box_cutter, skinning_knife, combat_machete; cut+pierce: glass_shard_shiv, kitchen_knife, combat_knife; cut+heavy: kitchen_cleaver, hatchet; blunt: pipe_weapon; blunt+heavy: crowbar; blunt+energy+stun: stun_baton; energy+stun: tazer, stun_gun; pistols `printed_gun`, `handmade_pistol`, `glock_receiver` (+ `heavy_handmade_pistol` heavy), revolver, `smg` (full_auto), shotgun. EF gunsmith.json lists `gsx_compact_smg` (capacity 8).
- The game's own melee sounds exist (asset strings include `knife_stab`, `blunt_impact`). Today they play as the melee press sound. Once the press is silent (Step 4), player melee never plays them.
- EF sound timing (EF src/Game/GameSounds.cs): a plain id (`{ "sound": "id" }`, an action's press sound, a non-gun item sound) is claimed per frame. The first plays now, later distinct ids play `LaterSoundDelay` 0.45 s later (:10, :162-169), and a repeated id is dropped. A sound-spec (`{ "sound": { "sounds": [...] } }`) bypasses the claim (:103-112) and plays on its own source with an even pick by Unity's random, never the run's dice. The `defeated` hook's plain `body_fall` (combat.json:396-397) lands late today only because the press sound claimed first. With a silent press, a spec slash on a kill would not claim, and the fall would land on the blow. sfx/index.txt:87-88 wants it "a bit late" ("about 0.45s after the blow").
- EfSim's KitBridge `PlaySound`/`PlaySounds` are no-ops (EF tools/EfSim/KitBridge.cs:124, :126): no sound effect reaches a digest.
- Sources measured (`<repo-root>/sfx/`, all 0 dB peak except fnp90 at −1.7 dB): 9mm-7152 1.49 s, shot at 0.025 s; gunshot-33-37187 2.50 s, silent after 0.95 s; perdition-1911-82365 1.82 s, a faint blip at 0.355 s and the shot at 0.467 s (−25 dB gate), silent after 1.25 s; fnp90-burst-100583 1.66 s, burst 0.29–1.25 s (−18 dB gate), sound from 0.262 s (−40 dB gate).
- Feasibility probe (planner, scratch `git archive` copy of d221e22 with the two migration seds and the § Sound Map entries): EF-main lint `0 error(s), 31 warning(s)`, and the resolver gives 22 items, 0 mismatches. Revision probe (2026-11-22, same method, with the Step 4 combat.json edits and the six gun entries): lint `0 error(s), 31 warning(s)`; `run --runs 4000 --digest --tally` byte-identical to the Step-2-only tree; the V12 greps give `1 0 1 1 1 0`.

### Sound Map

| Item | Resolved sound | Why |
|---|---|---|
| `printed_gun`, `glock_receiver` | `pistol_9mm` (9mm-pistol-shoot-short-reverb, −3 dB) | 9mm, Glock-pattern |
| `handmade_pistol` | `pistol_shot` (single-pistol-gunshot-33, −3 dB; [PATCHED] −5.5 dB, see 2611220908-pistol-shot-level-and-fall-delay-comment-patch.md) | a lighter, generic crack |
| `heavy_handmade_pistol` | `pistol_1911` (perdition-1911) | heavy .45 report for the heavy pistol |
| `smg`, `gsx_compact_smg` | `smg_burst` (fnp90-burst) | "For SMGs." |
| `box_cutter`, `skinning_knife`, `combat_machete`, `kitchen_cleaver`, `hatchet`, `glass_shard_shiv`, `kitchen_knife`, `combat_knife` | on a hit: `slash_1` or `slash_2`, picked each hit | `#cut` ("Randomly pick for slash attacks that hit.") |
| `pipe_weapon`, `crowbar`, `stun_baton`, `tazer`, `stun_gun`, fists, gun butt | on a hit: `punch` | not `#cut` ("For blunt."; punch is already NE's sound "for fists/gun butt and melee weapons without their own sound") |
| every melee weapon, fists, gun butt | on a miss: `whoosh` only; on the press: nothing | `swing_miss` unchanged; press sound dropped |
| revolver, shotgun, Gunsmith pistols (e.g. `gsx_service_10`) | game's own | not in scope |

Each pistol keeps one shot ("stably"). Melee hit sounds follow the `cut` tag the enemy rule tests (combat.json:83), so another mod's `#cut` weapon slashes too. Superseded 2026-11-22: the first map (`#cut` → slash_1, `#pierce` → slash_2, `#blunt` → punch, as item sounds) played on the press, hit or miss, and could not pick at random.

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/rules.json` | tag sets, item stats | `item_groups`→`item_tags`; comment; 6 gun sound entries |
| `ExpeditionFramework/combat.json` | melee actions, swing templates, defeated hook | `item.stuns`→`item.#stun` (2×), comment; melee/gun_butt press sound dropped; `swing_hit` hit sound (`cut` param); `body_fall` delayed spec |
| `docs/melee.md` | melee model | `stun` tag wording (:17, table :39/:40/:43); swing-sound paragraph |
| `docs/non-lethal.md` | soft hits | :3-4 `stuns` stat → `stun` tag |
| `docs/testing.md` | sim rows | :28 "with no `stuns`" → "without the `stun` tag" |
| `docs/rules.md` | other rules | gun-shot bullet in § Ammo |
| `docs/extending.md` | modder guide | bullet: the `cut` tag makes NER melee hits slash |
| `CREDITS.md` | sound credits | 2 rows |
| `<repo-root>/Sounds/*.ogg` (untracked) | audio | 4 new files |
| `<repo-root>/sfx/index.txt` (untracked) | human's sound notes | 4 `[DONE]` lines, punch/slash lines updated |

### Dependencies
- **Requires:** EF main at 0022c86 or later (item_tags, `#stun`, weapon tags, item_stats `sound`), and EF 2516c4f reachable for the baseline. Both are true now.
- **Blocks:** NE loading on current EF; the EF item-sound J1 in-game check, which uses NE as its consumer.

### Constraints
- Never install into `../../Mods`. Build only into `<scratch>/ne-install/`.
- Never stage or delete the human's untracked `.projex/` imagine/eval docs or `art-reference/`. `Sounds/` and `sfx/` are gitignored and live only in the main checkout (`<repo-root>`).
- context-mode hook: whole-file reads and outputs over about 4 KB come back as stubs. Read with `sed -n` ranges of 20-40 lines and grep. Edit with exact-string edits or a local python script that reads from disk; never write back text read through the hook. Append logs (`cat >>`). Verify with `grep -c ctx_search <file>` = 0 and `wc -l`.
- Audio convention: ffmpeg → libvorbis `-q:a 4`, 48 kHz stereo; seek on the input (`-ss` before `-i`) when a fade follows; ids `night_expeditions:<name>`.
- JSON files are JSONC (`//` comments) — keep the comment style.

### Assumptions
- A1: The old engine (EF 2516c4f) and EF main give byte-identical lint/digest for the migrated NE (proven by the EF walkthrough on d221e22). Step 2 verifies this first.
- A2: `item_stats` `sound` adds no lint warning and no digest change (probe: 31 warnings; KitBridge no-op). Step 4 verifies.
- A3: An `item_stats` entry for `gsx_compact_smg` is harmless without Gunsmith installed (NE already has `gsx_snub_revolver`; probe lint clean).
- A4: Level match by measurement is acceptable until the in-game listen (J1); nobody listens during execution.
- A5: Step 4's combat.json edits keep V1–V3 identical: sound effects are bridge no-ops in EfSim, and the new `cond` reads only `arg.cut`, no dice. Removing an action's `sound` adds no lint warning. Step 4 verifies.

### Impact Analysis
- **Direct:** rules.json, combat.json, 4 docs, CREDITS.md, 4 oggs, sfx/index.txt.
- **Adjacent:** shoot action :207 picks the new gun sounds with no edit; the shell_drop cue (:213-216) still follows the shot. Melee (:237) and gun_butt (:255) lose their press sound, so a miss is `swing_miss`'s `whoosh` (:71-74) alone. The `defeated` hook's `body_fall` (:397) becomes a delayed spec: a shot, grenade or punch kill hears it 0.45 s after the blow as now, and a slash kill does too. round_soft :668 unchanged.
- **Downstream:** another mod's `#cut` melee weapon slashes on a hit; every other mod melee weapon punches on a hit, and its game sound no longer plays in NE melee. The EF item-sound J1 can run once this lands.

---

## Implementation

### Overview
Isolate in a worktree and record an old-engine baseline. Migrate and prove equivalence. Then cut the four sounds, map them, move the melee sound from the press to the hit/miss outcome, document, and run the full suite. `<repo-root>` = main NE checkout; `<work-root>` = the worktree; `<EF>` = `../ExpeditionFramework` (main checkout, 0022c86, run EfSim from there); `<scratch>` = a session scratch dir outside both repos.

### Step 1: Worktree and old-engine baseline

**Objective:** Isolate execution; record what Step 2 must reproduce.
**Confidence:** High
**Depends on:** None

**Files:** none tracked (worktree under `.projexwt/` per execute-projex; `<scratch>` outputs).

**Changes:**
- `git -C <repo-root> status --porcelain` lists only the human's untracked `.projex/*imagine*.md`, `*eval*.md` and `art-reference/`. (`projex/sprint/2611122249-night-ledger` is a closed sprint's leftover branch, last commit "close night-ledger". Leave it.)
- Create the worktree (`projex-worktree`) and record `<work-root>`.
- Old engine: `mkdir <scratch>/ef-old && git -C <EF> archive 2516c4f | tar -x -C <scratch>/ef-old`. Archive only: do not add an EF worktree.
- From `<scratch>/ef-old`:
  - `dotnet run -c Release --project tools/EfSim -- lint <work-root> --strict > <scratch>/lint-before.txt`
  - `... run <work-root> --runs 2000 > <scratch>/run-before.txt`
  - `... run <work-root> --runs 4000 --digest --tally > <scratch>/digest-before.txt`
  - `python <work-root>/tools/matched.py <work-root>/sim.json <scratch>/digest-before.txt; echo $? > <scratch>/matched-before.txt`
- Record the failure on EF main: from `<EF>`, `dotnet run -c Release --project tools/EfSim -- lint <work-root> --strict > <scratch>/lint-unmigrated.txt`. Expect `unknown section "item_groups"` in it and an error count of at least 1.

**Rationale:** NE d221e22 cannot load on EF main, so the reference output must come from the engine it was written for. The archive keeps the EF repo untouched.
**Verification:** `tail -1 <scratch>/lint-before.txt` = `lint night_expeditions: 0 error(s), 31 warning(s)`; `tail -1 <scratch>/run-before.txt` = `ef-sim night_expeditions: all checks passed`; `grep -c 'item_tags' <scratch>/lint-unmigrated.txt` ≥ 1.
**If this fails:** If the baseline numbers differ, record the new ones and compare against them. If ef-old does not build, use the EF walkthrough's figures (31 warnings, digest 138 lines) and compare only those (V2 becomes a judgment).

---

### Step 2: Migrate to item_tags and the stun tag

**Objective:** SC1, SC2: NE loads on EF main and behaves exactly as before.
**Confidence:** High
**Depends on:** Step 1
**Do-Projex: Encouraged**
**Verify-Projex: Encouraged**

**Files:**
- `<work-root>/ExpeditionFramework/rules.json`
- `<work-root>/ExpeditionFramework/combat.json`

**Changes:**

```jsonc
// rules.json:3 — Before:
  "item_groups": {
// After:
  "item_tags": {

// rules.json:25-26 — Before:
  // NER's own stun weapons count as non-lethal through the same tag any pack can give its items
  // (item_stats tags add up across packs). Combat logic only ever reads the tag or the stuns stat, never item ids.
// After:
  // NER's own stun weapons count as non-lethal through the same tag any pack can give its items
  // (item_stats tags add up across packs). Combat logic only ever reads tags, never item ids.
```

```jsonc
// combat.json:241-242 — Before:
            // Tag first: any pack opts a weapon in with item_stats tags ["non_lethal"]; stuns covers stun weapons that only carry the stat.
            "success": [ { "swing_hit": { "sides": "val.melee_sides", "stuns": "item.stuns", "soft": "item.#non_lethal || item.stuns" } } ],
// After:
            // Any pack opts a weapon in with item_stats tags ["non_lethal"]; the framework's stun tag (tazer, stun baton, stun gun)
            // also stuns.
            "success": [ { "swing_hit": { "sides": "val.melee_sides", "stuns": "item.#stun", "soft": "item.#non_lethal || item.#stun" } } ],
```

**Rationale:** These are the two required items from the EF § Consumer Breakage, and the EF walkthrough proved them sufficient. The redundant `non_lethal` tags stay (see Out of Scope).
**Verification:** V1, V2, V3, V4.
**If this fails:** `git -C <work-root> checkout -- ExpeditionFramework/rules.json ExpeditionFramework/combat.json`. If the digest differs, `diff` it against the baseline and stop: a difference means A1 is wrong (another EF behaviour change). Report it instead of patching around it.

---

### Step 3: Sound files, credits, index

**Objective:** SC3, SC6.
**Confidence:** Medium (trim points and gain are by measurement, not by ear)
**Depends on:** None (can run beside Step 2)
**Do-Projex: Encouraged**

**Files:**
- `<repo-root>/Sounds/{pistol_9mm,pistol_shot,pistol_1911,smg_burst}.ogg` (untracked)
- `<work-root>/CREDITS.md`
- `<repo-root>/sfx/index.txt` (untracked)

**Changes:** run in `<repo-root>`:

```bash
ffmpeg -y -i sfx/freesound_community-9mm-pistol-shoot-short-reverb-7152.mp3 -ar 48000 -ac 2 -af volume=-3dB -c:a libvorbis -q:a 4 Sounds/pistol_9mm.ogg
ffmpeg -y -i sfx/freesound_community-single-pistol-gunshot-33-37187.mp3 -t 1.0 -ar 48000 -ac 2 -af "volume=-3dB,afade=t=out:st=0.8:d=0.2" -c:a libvorbis -q:a 4 Sounds/pistol_shot.ogg
ffmpeg -y -ss 0.45 -i sfx/freesound_community-perdition-1911-pistol-82365.mp3 -t 1.1 -ar 48000 -ac 2 -af "afade=t=out:st=0.9:d=0.2" -c:a libvorbis -q:a 4 Sounds/pistol_1911.ogg
ffmpeg -y -ss 0.26 -i sfx/freesound_community-fnp90-burst-100583.mp3 -t 1.25 -ar 48000 -ac 2 -af "afade=t=out:st=1.05:d=0.2" -c:a libvorbis -q:a 4 Sounds/smg_burst.ogg
```

The 1911 cut starts at 0.45 s, past the blip at 0.355 s and just before the shot at 0.467 s. If V6 finds leading silence, move `-ss` later by the reported `silence_end` (never past 0.467). fnp90 keeps the whole burst, about 1 s of fire. It plays whole, because EF plays a pack gun sound uncut.

CREDITS.md: insert after the `pistol_cock.ogg` row:
```
| `pistol_9mm.ogg`, `pistol_shot.ogg`, `pistol_1911.ogg` | freesound_community | https://pixabay.com/sound-effects/film-special-effects-9mm-pistol-shoot-short-reverb-7152/<br>https://pixabay.com/sound-effects/film-special-effects-single-pistol-gunshot-33-37187/<br>https://pixabay.com/sound-effects/film-special-effects-perdition-1911-pistol-82365/ |
| `smg_burst.ogg` | freesound_community | https://pixabay.com/sound-effects/film-special-effects-fnp90-burst-100583/ |
```

sfx/index.txt: edit with a local python script that reads the file from disk. Do not read-modify-write through the hook. Insert each line after the matching intent line, matched by the source's URL line plus the intent text:
- after the 9mm-7152 entry's `Tune this down a bit. Stably map this to some of the pistols.`: `[DONE] Sounds/pistol_9mm.ogg (3 dB down), the shot of the printed gun and the Glock receiver`
- after the gunshot-33-37187 entry's same intent line: `[DONE] Sounds/pistol_shot.ogg (3 dB down, cut to 1s), the shot of the handmade pistol` ([PATCHED] now "5.5 dB down", see 2611220908-pistol-shot-level-and-fall-delay-comment-patch.md)
- after `Stably map this to some of the pistols.` (1911 entry): `[DONE] Sounds/pistol_1911.ogg (lead-in cut), the shot of the heavy handmade pistol`
- after `For SMGs.`: `[DONE] Sounds/smg_burst.ogg (lead-in cut, burst whole), the shot of the SMG and Gunsmith's compact SMG`
- replace `[DONE] Sounds/punch.ogg, for fists/gun butt and melee weapons without their own sound` with `[DONE] Sounds/punch.ogg, on every melee hit that isn't a slash: blunt weapons (lead pipe, crowbar, stun baton), the tazer and stun gun, fists and a gun butt`
- replace `[DONE] Sounds/slash_1.ogg (samurai-slash), slash_2.ogg (slashkut); one picked when an enemy's cutting attack hits` with that text plus `, or when your cutting weapon hits (knives, machete, cleaver, hatchet, box cutter, glass shiv)`

Before writing, the script asserts that each anchor matches exactly once. Afterwards, check `wc -l sfx/index.txt` = 201 + 4 = 205.

**Rationale:** −3 dB is "tune down a bit" for the two files the notes say so for. The 1911 and fnp90 sources only lose dead lead-in, which would otherwise delay the shot after the press. Names follow the existing `<what>_<variant>` style (`pistol_cock`, `slash_1`).
**Verification:** V5, V6, V9.
**If this fails:** delete the four oggs; `git -C <work-root> checkout -- CREDITS.md`; the script keeps `sfx/index.txt.bak` before writing. Restore it, then delete the backup once V9 passes.

---

### Step 4: Map gun shots and melee hit sounds

**Objective:** SC4, SC5, SC9.
**Confidence:** High
**Depends on:** Steps 2, 3
**Verify-Projex: Encouraged**

**Files:**
- `<work-root>/ExpeditionFramework/rules.json`
- `<work-root>/ExpeditionFramework/combat.json`

**Changes:**

```jsonc
// rules.json item_stats — Before (comment lines 27-29 kept as they are; last entry):
    "revolver": { "tags": ["revolver"] },
    "gsx_snub_revolver": { "tags": ["revolver"] }
  },
// After:
    "revolver": { "tags": ["revolver"] },
    "gsx_snub_revolver": { "tags": ["revolver"] },
    // sound is what the shoot action plays for the gun ("sound": "item"). Each of the game's pistols keeps one shot and
    // the SMGs fire a burst; other guns keep the game's. Melee sounds follow the blow's outcome (swing_hit, combat.json).
    "printed_gun": { "sound": "night_expeditions:pistol_9mm" },
    "glock_receiver": { "sound": "night_expeditions:pistol_9mm" },
    "handmade_pistol": { "sound": "night_expeditions:pistol_shot" },
    "heavy_handmade_pistol": { "sound": "night_expeditions:pistol_1911" },
    "smg": { "sound": "night_expeditions:smg_burst" },
    "gsx_compact_smg": { "sound": "night_expeditions:smg_burst" }
  },
```

combat.json: the melee and gun_butt actions lose their press sound, `swing_hit` plays the blow's sound, and `body_fall` keeps its lateness.

```jsonc
// combat.json swing_hit (:56-58) — Before:
    "swing_hit": {
      "params": { "sides": 3, "stuns": 0, "soft": 0 },
      "do": [
        { "set": { "var": "run.dmg", ...
// After (the rest of the template unchanged):
    "swing_hit": {
      "params": { "sides": 3, "stuns": 0, "soft": 0, "cut": 0 },
      "do": [
        // The blow's sound, before the damage: a cutting weapon slashes, one of two picked each hit as an enemy's cut is
        // (enemy_hit_sound); every other hit, fists and a gun butt too, is a punch. The press has no sound of its own, so
        // a miss is only swing_miss's whoosh.
        { "cond": [
          { "when": "arg.cut", "do": [ { "sound": { "sounds": [ { "audio": "night_expeditions:slash_1" }, { "audio": "night_expeditions:slash_2" } ] } } ] },
          { "do": [ { "sound": "night_expeditions:punch" } ] }
        ] },
        { "set": { "var": "run.dmg", ...

// melee action (:237) — delete the line:
          "sound": "item", "sound_else": "night_expeditions:punch",
// melee success (:242, as Step 2 left it) — Before:
            "success": [ { "swing_hit": { "sides": "val.melee_sides", "stuns": "item.#stun", "soft": "item.#non_lethal || item.#stun" } } ],
// After:
            "success": [ { "swing_hit": { "sides": "val.melee_sides", "stuns": "item.#stun", "soft": "item.#non_lethal || item.#stun", "cut": "item.#cut" } } ],

// gun_butt action (:255) — delete the line:
          "sound": "night_expeditions:punch",

// defeated hook (:396-397) — Before:
          // The fall lands a moment after the blow: the framework holds back a second sound asked for in the same press.
          { "if": { "when": "self.#human", "then": [ { "sound": "night_expeditions:body_fall" } ] } },
// After:
          // The fall lands a moment after the blow, on a delay of its own: a picked slash is not held back like a press's
          // second sound, so without it the fall would land with the slash. One channel, so a grenade that drops several
          // people plays one fall.
          { "if": { "when": "self.#human", "then": [ { "sound": { "sounds": [ { "audio": "night_expeditions:body_fall" } ], "delay": 0.45, "channel": "body_fall" } } ] } },
```

The shoot action (:207) needs no edit: it already uses `"sound": "item"`. Afterwards it is the only `"sound": "item"` in the file.

**Rationale:** Per-id entries for guns make each pistol's shot stable and leave Gunsmith's and other mods' guns alone. A `#firearm` entry would override every mod's gun. Melee: the human's slash note asks for a random pick and only on a hit. An item sound is one id played on the press, hit or miss, so it can do neither. The sound moves to the outcome, the way the enemy side does it (enemy_hit_sound/enemy_miss_sound, combat.json:80-92): `swing_hit` plays the hit sound, `swing_miss` already whooshes, and the press goes silent, so no press plays two swing sounds. The `cut` test is passed as an arg evaluated at the call, like `stuns` and `soft`, so gun_butt's call (no item) takes the default 0 and punches. Every non-cut hit punches, per its notes ("For blunt."; already the sound "for fists/gun butt and melee weapons without their own sound"). The `body_fall` spec keeps the human's "a bit late" now that a slash press's first sound is not a claimed one. 0.45 s is EF's `LaterSoundDelay`, so shot and punch kills hear it exactly as now. With no `#tag` sound entries, no `#heavy` question arises for guns.
**Verification:** V1, V2, V3, V7, V8, V12.
**If this fails:** remove the added comment and six entries from rules.json and revert the five combat.json edits above, restoring the Step 2 state of both files.

---

### Step 5: Docs

**Objective:** SC7.
**Confidence:** High
**Depends on:** Steps 2, 4
**Do-Projex: Encouraged**

**Files:** `<work-root>/docs/{melee,non-lethal,testing,rules,extending}.md`

**Changes:** (old → new text; backticks below are the docs' own)

- melee.md:16-17, end of the paragraph:
  > Before: ``Stun weapons keep the framework's `stuns` and NER's `non_lethal` tag.``
  > After: ``Stun weapons carry the framework's `stun` tag and NER's `non_lethal` tag.`` (rewrap the line as needed)
- melee.md table :39, :40, :43: each cell word `stuns` → `stun` (6 occurrences, e.g. `d4 +1, stun`).
- melee.md, new paragraph after that paragraph (before "Curated numbers go in any pack's"), wrapped at the file's ~120 columns:
  > A blow that lands sounds like the weapon. A cutting one (the framework's `cut` tag: knives, machete, cleaver, hatchet, box cutter, glass shiv) slashes, with one of two slashes picked each hit, as an enemy's cut does. Every other hit, fists and a gun butt included, is a punch. A miss is a whoosh, and the swing itself makes no sound, so the game's own weapon sounds don't play. Another mod's weapon with the `cut` tag slashes too.
- non-lethal.md:3-4:
  > Before: ``a melee weapon tagged `non_lethal` or with the`` / ``` `stuns` stat (tazer, stun baton, stun gun)```
  > After: ``a melee weapon tagged `non_lethal` or `stun` (tazer, stun baton, stun gun)`` (rewrap the two lines)
- testing.md:28:
  > Before: ``fictional melee item tagged `non_lethal` with no `stuns`,``
  > After: ``fictional melee item tagged `non_lethal` but not `stun`,``
- rules.md § Ammo, new bullet before "- A shot from a gun with no playable sound always falls back to the pistol sound." (two-space continuation indent like its neighbours):
  > - Each of the game's pistols has its own shot: the printed gun and the Glock receiver a 9mm, the handmade pistol a lighter crack, the heavy handmade pistol a .45. The SMG and Gunsmith's compact SMG fire a burst. Other guns, Gunsmith's pistols among them, keep the game's sound.
- extending.md § Items: no patch needed, new bullet after the `makeshift` bullet:
  > - The framework's `cut` tag makes a melee weapon's hits slash in NER; every other melee hit is a punch. See [Melee weapons](melee.md).

**Rationale:** Covers Consumer Breakage item 3, and documents the player-facing behaviour where the matching rules already live. README :95 ("the sounds of a fight") already covers the new files.
**Verification:** V4, V10.
**If this fails:** `git -C <work-root> checkout -- docs/`.

---

### Step 6: Full suite and scratch build

**Objective:** SC8 and everything together.
**Confidence:** High
**Depends on:** Steps 1–5

**Files:** scratch only (`<scratch>/check_item_sounds.py`, outputs, `<scratch>/ne-install/`).

**Changes:** create `<scratch>/check_item_sounds.py` (not committed). It is the § Appendix script. It resolves each item's sound by EF's rule: the item's own entry, else the last matching `#tag` entry in first-appearance order, framework before NE. Then run V1–V12.

**Rationale:** EfSim cannot observe item sounds (KitBridge no-op), so a resolver over the same data is the only deterministic check of the map.
**Verification:** V1–V12 all pass.
**If this fails:** fix in the step that owns the failing check; rerun the whole suite.

---

## Verification Plan

### Deterministic Suite

Run EfSim from `<EF>` (EF main) unless noted. Bash.

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | SC2, SC8 / Steps 2, 4 | `dotnet run -c Release --project tools/EfSim -- lint <work-root> --strict > <scratch>/lint-after.txt; diff <(grep -v '^lint ' <scratch>/lint-before.txt) <(grep -v '^lint ' <scratch>/lint-after.txt); tail -1 <scratch>/lint-after.txt` | diff empty; `lint night_expeditions: 0 error(s), 31 warning(s)` | load failure (item_groups), new warnings from the sound entries |
| V2 | SC2, SC8 | `dotnet run -c Release --project tools/EfSim -- run <work-root> --runs 2000 > <scratch>/run-after.txt; tail -1 <scratch>/run-after.txt` | `ef-sim night_expeditions: all checks passed`, exit 0 | broken effects, missing text, offered-option regressions |
| V3 | SC2, SC8 | `dotnet run -c Release --project tools/EfSim -- run <work-root> --runs 4000 --digest --tally > <scratch>/digest-after.txt; cmp <scratch>/digest-before.txt <scratch>/digest-after.txt; python <work-root>/tools/matched.py <work-root>/sim.json <scratch>/digest-after.txt; echo $?` | cmp exit 0; echoed code = `<scratch>/matched-before.txt` | stun weapons not stunning (item.stuns → 0 changes soft takedowns), any behaviour drift |
| V4 | SC1, SC7 | `cd <work-root>; grep -c '"item_groups"' ExpeditionFramework/rules.json; grep -c '"item_tags"' ExpeditionFramework/rules.json; grep -c -F 'item.stuns' ExpeditionFramework/combat.json; grep -c 'stuns stat' ExpeditionFramework/rules.json; git grep -w stuns -- docs | wc -l; grep -o -F 'item.#stun' ExpeditionFramework/combat.json | wc -l` | `0`, `1`, `0`, `0`, `0`, `2` | missed rename, leftover stat reads, doc mentions (incl. melee.md table cells) |
| V5 | SC3 | `cd <repo-root>; for f in pistol_9mm pistol_shot pistol_1911 smg_burst; do ffprobe -v error -select_streams a:0 -show_entries stream=codec_name,sample_rate,channels:format=duration -of csv=p=0 Sounds/$f.ogg; done` | 4 results, each `vorbis,48000,2`; durations ≤ 1.55, ≤ 1.05, ≤ 1.15, ≤ 1.30 s | missing/wrong-format/untrimmed files |
| V6 | SC3 | `cd <repo-root>; for f in pistol_9mm pistol_shot pistol_1911 smg_burst; do ffmpeg -hide_banner -i Sounds/$f.ogg -af silencedetect=n=-40dB:d=0.05 -f null - 2>&1 | grep -c 'silence_start: 0$'; done; for f in pistol_9mm pistol_shot; do ffmpeg -hide_banner -i Sounds/$f.ogg -af volumedetect -f null - 2>&1 | grep max_volume; done` | four `0`; both max_volume between −3.6 and −2.4 dB | dead lead-in delaying the shot; gain not baked |
| V7 | SC4 | `python -I <scratch>/check_item_sounds.py <EF> <work-root>` | last line `items 22 mismatches 0`, exit 0 | wrong id, a pack sound reaching a melee weapon or an unmapped gun |
| V8 | SC5 | `grep -ohE '"(sound|audio)": "night_expeditions:[a-z0-9_]+' <work-root>/ExpeditionFramework/*.json | sed 's/.*night_expeditions://' | sort -u | while read n; do [ -f "<repo-root>/Sounds/$n.ogg" ] || echo MISSING $n; done` | no output | id without a file (typo, unrendered sound) |
| V9 | SC6 | `grep -c -F -e pistol_9mm.ogg -e smg_burst.ogg <work-root>/CREDITS.md; grep -c -e '^.DONE. Sounds/pistol_9mm' -e '^.DONE. Sounds/pistol_shot' -e '^.DONE. Sounds/pistol_1911' -e '^.DONE. Sounds/smg_burst' -e 'on every melee hit that' -e 'or when your cutting weapon hits' <repo-root>/sfx/index.txt; wc -l < <repo-root>/sfx/index.txt; grep -c ctx_search <repo-root>/sfx/index.txt <work-root>/CREDITS.md` | `2`; `6`; `205`; both `0` | credits/index not updated; hook stub written into a file |
| V10 | SC7 | `cd <work-root>/docs; grep -c 'stun. tag' melee.md; grep -c 'or .stun. (tazer' non-lethal.md; grep -c 'A blow that lands sounds like' melee.md; grep -c 'its own shot' rules.md; grep -c 'hits slash' extending.md; grep -c ctx_search melee.md non-lethal.md testing.md rules.md extending.md` | ≥1; 1; 1; 1; 1; all 0 | docs not updated; stubbed doc |
| V11 | SC8 | `dotnet build <work-root>/NightExpeditions.csproj -c Release "-p:InstallDir=<scratch>/ne-install/" "-p:GameManaged=<abs path to Probably Stolen>/Probably Stolen_Data/Managed/"; ls <scratch>/ne-install/ExpeditionFramework/rules.json` | exit 0, 0 warnings; file exists | build break; install never touches `../../Mods` |
| V12 | SC9 | `cd <work-root>/ExpeditionFramework; grep -c -F '"sound": "item"' combat.json; grep -c -F 'sound_else": "night_expeditions:punch' combat.json; grep -c -F '"cut": "item.#cut"' combat.json; grep -c -F '{ "when": "arg.cut", "do": [ { "sound": { "sounds": [ { "audio": "night_expeditions:slash_1" }, { "audio": "night_expeditions:slash_2" } ] } } ] }' combat.json; grep -c -F '"audio": "night_expeditions:body_fall" } ], "delay": 0.45' combat.json; grep -c -F '"sound": "night_expeditions:punch",' combat.json` | `1`, `0`, `1`, `1`, `1`, `0` | a press sound left on melee or gun_butt (two sounds per hit), a slash that is fixed or plays on a miss, `cut` not passed, the body fall landing on a slash |

The worktree sits two levels deeper than the main checkout, so the csproj's relative `GameManaged` must be overridden. The worktree has no `Sounds/`, so the scratch install has no audio; V5/V6/V8 check `<repo-root>/Sounds/` instead.

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 (user, in game, after a normal install once the game is closed): each mapped pistol fires its own shot; the SMG plays the whole burst, and shell drops still follow; an unmapped gun (revolver, a Gunsmith pistol) keeps the game's sound; a knife, machete or glass-shiv hit plays one of the two slashes (both heard within a few hits), a pipe, crowbar, stun-baton, tazer, fist or gun-butt hit plays a punch, and every miss plays only the whoosh, with nothing on the press itself; a person dropped by a slash, a punch or a shot falls about 0.45 s after the blow; the two pistols tuned down sit comfortably beside the 1911 | SC3, SC4 | Unity playback and loudness by ear; no harness plays audio |
| A melee hit's punch or a miss's whoosh cut short by the dice sound (plain ids share the game's channel; a slash spec has its own source) | SC9 | Timing in the game's audio mixer only |

### Acceptance Criteria Validation
| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| SC1 | V4 | 0 / 1 / 0 / 0 / 0 / 2 |
| SC2 | V1, V2, V3 (after Step 2) | identical to old-engine baseline |
| SC3 | V5, V6, J1 | 4 vorbis files, trimmed, gain baked |
| SC4 | V7, J1 | 22 items, 0 mismatches |
| SC5 | V8 | no MISSING |
| SC6 | V9 | 2 / 6 / 205 / 0 |
| SC7 | V4, V10 | no stuns mentions; new paragraphs present |
| SC8 | V1, V2, V3, V11 (after Step 4) | unchanged; builds |
| SC9 | V12, J1 | 1 / 0 / 1 / 1 / 1 / 0 |

---

## Rollback Plan

Per-step rollback is in each step above. If the whole implementation must be abandoned:

1. Abandon the worktree branch (`projex-abandon`). Note that NE then stays broken on EF main, so at least Step 2 should land.
2. Delete `<repo-root>/Sounds/{pistol_9mm,pistol_shot,pistol_1911,smg_burst}.ogg` and restore `<repo-root>/sfx/index.txt.bak`.
3. Remove `<scratch>` (ef-old archive, outputs, ne-install).

---

## Revision Log

- **2026-11-22:** Melee sound moved from the press to the outcome. Dropped the `#cut`/`#pierce`/`#blunt` item `sound` entries. Melee and gun_butt lose their press sound; `swing_hit` plays a random `slash_1`/`slash_2` for `#cut` and `punch` otherwise; `swing_miss` keeps `whoosh`; `body_fall` becomes a 0.45 s delayed spec so it still lands after a slash. Touched: Summary, Problem 5, SC4, SC8, new SC9, Out of Scope, Context, Sound Map, Key Files, A5, Impact, Step 3 index lines, Step 4, Step 5 melee/extending text, V7, V9, V10, new V12, J1, judgment check, acceptance table, Design Decisions, Risks, Open Questions, Appendix expectations. Gun mapping and migration unchanged. Trigger: orchestrator review. sfx/index.txt:190 says "Randomly pick for slash attacks that hit." An item sound is one id played on the press, hit or miss (EF ExpeditionRun.cs:1048), so it could do neither. The enemy rule already picks on a hit (combat.json:80-85).

---

## Notes

### Design Decisions
- **Pistol assignment:** 9mm → printed_gun + glock_receiver; gunshot-33 → handmade_pistol; 1911 → heavy_handmade_pistol. All four game pistols get a shot, and the revolver keeps its own. Gunsmith's pistols are left out because EF's NE Consumer Notes say "Gunsmith's other guns keep their sounds", and mapping a mod's guns without hearing them is a guess. Adding `"gsx_service_10": { "sound": "night_expeditions:pistol_1911" }` etc. later is a one-line change.
- ~~**One slash per weapon, not a random pick:** an EF item sound is a single id (EF Out of Scope: sound-spec objects). Splitting `#cut`/`#pierce` uses both slash files and stays stable per weapon.~~ Superseded 2026-11-22 by the next decision.
- **Melee sound by outcome, not by item sound:** a hit picks `slash_1`/`slash_2` for `#cut` and plays `punch` otherwise, a miss plays `whoosh`, the press plays nothing. This is the human's "Randomly pick for slash attacks that hit" and mirrors enemy_hit_sound/enemy_miss_sound. Keeping a press sound would put two swing sounds on every hit, so it goes, even for the tazer and stun gun, whose game sound was only reachable on the press.
- **Stun baton, tazer and stun gun punch:** none is `#cut`; the baton is `blunt` ("For blunt."), and there is no zap source for their `energy` nature. Punch is already NE's sound for melee weapons without their own.
- **Kept `non_lethal` on the stun weapons:** redundant for `soft` once `#stun` is read. Keeping it changes no behaviour and keeps non-lethal.md's example true.

### Risks
- Old-engine archive fails to build → fall back per Step 1 "If this fails". (The EF walkthrough already used the same method.)
- NE melee no longer plays any weapon's own sound, the game's (`knife_stab`, `blunt_impact`, the tazer's) or another mod's, and no `item_stats` sound can change a melee hit. This is the requested "melee sounds by tag", documented in melee.md/extending.md. A per-weapon override would need a new arg or a hit-side hook, which is left for a later need.
- A kill now plays `body_fall` from its own 0.45 s delay rather than EF's hold-back. If EF changes `LaterSoundDelay`, the two drift apart (cosmetic).
- The SMG burst (~1 s) overlaps the next press only if the player shoots again within a second. Play3 restarts the shot channel, the same as the game's clips. Acceptable (EF risk note).
- The −3 dB and the trims were set by measurement. J1 may ask for retuning, which is a re-render of the oggs only.

### Split Verdict
`No split — single scope, within size budget` (one NE scope and one repo; 6 steps, but Step 4 edits the file Step 2 migrates and both feed one digest comparison).

### Open Questions
- (non-blocking, for J1) The tazer and stun gun now punch on a hit and lose the game's own press sound. If the human wants a zap, an sfx/ source would get its own `#energy` case in `swing_hit` before the punch fallback.

---

## Appendix: check_item_sounds.py

```python
import json, re, sys
def jc(path):
    s = open(path, encoding="utf-8-sig").read()
    out, i, ins = [], 0, False
    while i < len(s):
        c = s[i]
        if ins:
            out.append(c)
            if c == "\\": out.append(s[i + 1]); i += 1
            elif c == '"': ins = False
        elif c == '"': ins = True; out.append(c)
        elif s.startswith("//", i):
            while i < len(s) and s[i] != "\n": i += 1
            continue
        else: out.append(c)
        i += 1
    return json.loads(re.sub(r",(\s*[}\]])", r"\1", "".join(out)))
ef_root, ne_root = sys.argv[1], sys.argv[2]
packs = [jc(ef_root + "/ExpeditionFramework/main.json"), jc(ne_root + "/ExpeditionFramework/rules.json")]
expect = {
    "printed_gun": "pistol_9mm", "glock_receiver": "pistol_9mm", "handmade_pistol": "pistol_shot",
    "heavy_handmade_pistol": "pistol_1911", "smg": "smg_burst", "gsx_compact_smg": "smg_burst",
    "revolver": "game", "shotgun": "game", "gsx_service_10": "game",
    # melee plays no item sound (Step 4); "game" here only proves no pack sound reached the weapon
    "box_cutter": "game", "skinning_knife": "game", "combat_machete": "game",
    "kitchen_cleaver": "game", "hatchet": "game",
    "glass_shard_shiv": "game", "kitchen_knife": "game", "combat_knife": "game",
    "pipe_weapon": "game", "crowbar": "game", "stun_baton": "game",
    "tazer": "game", "stun_gun": "game",
}
order = []  # #tag keys in first-appearance order: framework first, then NE
for p in packs:
    for k in p.get("item_stats", {}):
        if k.startswith("#") and k not in order: order.append(k)
bad = 0
for item, want in expect.items():
    tags, own, by_tag = set(), None, {}
    for p in packs:
        for tag, ids in p.get("item_tags", {}).items():
            if item in ids: tags.add(tag)
        e = p.get("item_stats", {}).get(item, {})
        tags |= set(e.get("tags", []))
        if "sound" in e: own = e["sound"]
    snd = own
    if snd is None:
        for k in order:
            for p in packs:
                e = p.get("item_stats", {}).get(k, {})
                if k[1:] in tags and "sound" in e: snd = e["sound"]
    got = snd.split(":", 1)[1] if snd else "game"
    print(item, got, "" if got == want else "<- want " + want)
    bad += got != want
print("items", len(expect), "mismatches", bad)
sys.exit(1 if bad else 0)
```
