# Patch: Area Audio From sfx Index

> **Status:** Complete
> **Author:** Claude Fable 5.2
> **Parent:** User
> **Directive:** Look at `sfx/index.txt`, try to implement.
> **Source Plan:** Direct
> **Result:** Partial Success — 17 of 31 indexed sounds wired; rest need Expedition Framework (EF) features. Not yet heard in game
> **Related Projex:** `2611181936-area-audio-rails-patch.md` (EF repo — the `audio` rails this uses)

---

## Summary

Index entries that fit EF as it stands → implemented. Entries needing something EF lacks → listed under Notes, untouched.

Sources stay in `sfx/` (untracked). Used ones converted mp3 → ogg into `Sounds/`, short names; game registers each as `night_expeditions_reborn:FILE_NAME`. Audio files are NOT in the repo, per user: `Sounds/` is untracked like `sfx/`.

---

## Changes

### Sound files

**Files:** `Sounds/*.ogg` (17, Created on disk, ~2.7 MB, untracked)
- ffmpeg, `libvorbis -q:a 4`
- "Down and far" entries (Annex + Foundry timed sounds): baked `lowpass=f=1600,aecho=0.8:0.6:90:0.35` + 0.15 s fade in, 0.6 s fade out. "Down" = rail `volume`, not baked
- Loops + hit sounds: converted only
- Source → name: see table under Notes; a fresh clone must rebuild `Sounds/` from `sfx/` with this recipe

### Areas

**File:** `ExpeditionFramework/areas.json` — `ne_sump` | `ne_annex` | `ne_foundry`
- Each: `"ambience": ""` (own loops replace game's dumping-ground ambience) + `audio` rails
- Sump: `sump_water` 0.6 + `sump_drips` 0.5 loops | `sump_mouse` every 15–60 s, 0.5
- Annex: `annex_cave` loop 0.25 | every 15–60 s one of `annex_alarm`, `annex_radar`, `annex_chains_drag`, `annex_chains`, 0.35
- Foundry: `foundry_lava` 0.6 + `foundry_factory` 0.25 loops | every 15–60 s one of `foundry_impact_1`, `foundry_impact_2`, `foundry_door`, `foundry_steam`, 0.35

### Hit sounds

- `ExpeditionFramework/combat.json`: `melee` `sound_else` + `gun_butt` `sound`: `blunt_impact` → `punch`
- `ExpeditionFramework/combat.json` `defeated` hook: `body_fall` when `self.#human`. Lands ~0.45 s after the blow — EF holds back a second sound asked for in one press
- `ExpeditionFramework/kit.json` reload, pistol branch: `pistol_cock` after `pistol_reload` (same hold-back)

### Build + docs

- `NightExpeditionsReborn.csproj`: `Sounds\*.ogg` → `$(InstallDir)Sounds\`
- `README.md`: `Sounds/*.ogg` row in file table

---

## Verification

**Method:** `ef-sim lint --strict` | `ef-sim run` | `dotnet build -c Release` with scratch `InstallDir`

**Result:**
```
lint night_expeditions_reborn: 0 error(s), 4 warning(s)     # all 4: jp.csv / zh.csv placeholder mismatches
build: 0 warnings, 0 errors; 17 files in <InstallDir>/Sounds
ef-sim night_expeditions_reborn: 3 check(s) failed          # expect.packing[2], [4], [5]
```

Sim's 3 failures: packing wording (`ammo for the gun` vs `matching ammo`). Same 3 on `git archive HEAD` before this patch → not caused here, not fixed here.

**Status:** PASS for load + build. Playback NOT verified — needs a night in game.

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| `2611181936-area-audio-rails-patch.md` | EF feature this depends on | none |

---

## Notes

**Needs both mods rebuilt into `Mods/`.** Installed EF predates `audio`: with it, `"ambience": ""` gives silence and `audio` is an unknown key. `dotnet build -c Release` in ExpeditionFramework, then here.

**Not implemented — EF can't express it yet:**

| Index entry | Missing |
|---|---|
| Dice roll on every die rolled | Hook per rolled die |
| Footsteps for patrol, cut on action | Stoppable sound |
| 3 pistol shots "stably mapped", SMG burst | Per-item fire sound override; fire sound comes from the game item |
| Search: random one of two | Random pick for action `sound` (pack dice would shift run rolls) |
| Splash cut in 2, random on entering water | Same random pick; also unclear which rooms count as entering water |

**Not implemented — no clear hook found in pack:** rat squeak (when: appear | attack | down?) | cough for sick NPC (no sick NPC found; `sick` is a player status) | sword hit on block/parry (no block/parry action found).

**Guesses to check by ear:** all rail volumes | "far" filter strength | `body_fall` also fires for soft knockouts and bosses | `pistol_cock` on pistols only, not on `capacity >= 8` guns.

**Source → `Sounds/` name** (`far` = filter above):

| Name | Source in `sfx/` |
|---|---|
| `annex_cave` | `soundreality-sci-fi-cave-ambience-444358.mp3` |
| `annex_alarm` (far) | `freesound_community-security-alarm-80493.mp3` |
| `annex_radar` (far) | `kuzu420-radar-beeping-192404.mp3` |
| `annex_chains_drag` (far) | `dragon-studio-heavy-chains-dragging-515264.mp3` |
| `annex_chains` (far) | `alex_jauk-scary-chain-noises-256451.mp3` |
| `sump_water` | `dany_photo-water-423114.mp3` |
| `sump_drips` | `freesound_community-water-drips-76848.mp3` |
| `sump_mouse` | `freesound_community-mouse-36220.mp3` |
| `foundry_lava` | `freesound_community-lava-loop-3-28887.mp3` |
| `foundry_factory` | `freesound_community-factory-atmosphere-6930.mp3` |
| `foundry_impact_1` (far) | `nastynewfie-metal-impact-sound-effect-625061.mp3` |
| `foundry_impact_2` (far) | `nastynewfie-metal-impact-2-sound-effect-625062.mp3` |
| `foundry_door` (far) | `soundeffectsparty-sci-fi-heavy-hydraulic-door-metallic-slide-and-pneumatic-seal-504954.mp3` |
| `foundry_steam` (far) | `freesound_community-steam-sfx-26907.mp3` |
| `punch` | `khoamthanh-punch-knuckle-blunt-medium-503895.mp3` |
| `pistol_cock` | `freesound_community-pistol-cock-6014.mp3` |
| `body_fall` | `freesound_community-human-impact-on-ground-6982.mp3` |

mp3 → ogg decode keeps the mp3's leading padding (~25–50 ms) → loops may tick at the seam.
