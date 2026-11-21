# Enemy Attacks and Fight Sounds

> **Status:** Complete
> **Author:** Claude Opus 5.5 (plan-projex subagent of orchestrator)
> **Parent:** 2611220040-enemy-attacks-and-tag-vocabulary-walkthrough.md
> **Source:** Direct request (NE follow-up of EF plan 2611212322-enemy-attacks-and-tag-vocabulary-plan.md § NE Follow-ups) + human-confirmed decisions relayed by orchestrator
> **Related Projex:** 2611212322-enemy-attacks-and-tag-vocabulary-plan.md (EF) | 2611220040-enemy-attacks-and-tag-vocabulary-walkthrough.md (EF) | 2611182125-index-content-sounds-patch.md | 2611212147-shock-and-knockout-sounds-patch.md
> **Worktree:** Yes
> **Log:** 2611220215-enemy-attacks-and-fight-sounds-log.md
> **Completed:** 2026-11-22
> **Walkthrough:** 2611220215-enemy-attacks-and-fight-sounds-walkthrough.md

---

## Summary

All 23 NE enemies get EF `attacks` (tags + own hit/miss line, reusing existing `ne_enemy_*_hit_N`/`_miss_N` keys). Shared intents pick them (`attack`, `heavy` → `#heavy`, `take_aim` → `#single_shot`). One pack-side tag rule (`attack_sound` + `cond`) gives every enemy hit/miss a sound: machine-gun for `#full_auto`, a shot for ranged delivery, slashes for `#cut`, punch for `#blunt`, hammer smash for a missed heavy blunt blow; never a melee sound for an attack with neither `#blunt` nor `#cut`. Player's non-attack hits thud with a new combat-impact sound instead of stock `debris_impact2`; revolvers get their own reload sound. Seven new `Sounds/*.ogg` from `sfx/`.

**Scope:** NE pack data (`ExpeditionFramework/{enemies,combat,kit,rules}.json`), NE docs, CREDITS.md, gitignored `Sounds/` + `sfx/index.txt`. No EF change, no C#, no localization change.
**Estimated Changes:** 4 pack JSON files (23 enemy entries, 4 intents, 2 new shared effects, 1 effect rewired, 1 hook, 1 reload cond, 2 item_stats rows) | 3 docs | CREDITS.md | 7 new untracked .ogg | sfx/index.txt

---

## Objective

### Problem / Gap / Need
- Enemy hit/miss lines are random `{self}_hit`/`{self}_miss` variants: the line (shiv vs knee) is independent of anything, so no sound can match it. EF `feec827` added per-enemy attacks with tags and `attack_sound`; NE uses none of it.
- Enemy attacks are silent (only a cover clang on a miss). Every player hit plays stock `debris_impact2`.
- `sfx/index.txt` entries without `[DONE]`: combat-impact, hammer-smash, two slashes, machine-gun, revolver reload (this plan) | 3 pistols, fnp90 (blocked, see Out of Scope).

### Success Criteria
- [ ] SC1: All 23 enemies in `enemies.json` have `attacks` exactly as § Attack Table (names, tags, hit/miss keys, own sound fields).
- [ ] SC2: Every attack's `hit`/`miss` key exists in `Localization/en.csv`, `jp.csv`, `zh.csv`.
- [ ] SC3: Intents: `attack` → `"attack": true`; `heavy` → `"#heavy"`; `take_aim` → `"#single_shot"`; `aimed_shot` → `true`.
- [ ] SC4: `enemy_attack` shows `{attack.$hit}` / `{attack.$miss}` with `has_hit`/`has_miss` fallback to the old `{self}_hit`/`{self}_miss` variants; heavy/aimed hit lines and cover miss line unchanged; plays `enemy_hit_sound` before `hurt` and `enemy_miss_sound` on a miss.
- [ ] SC5: Sound rule outcome per attack equals § Attack Table "Hit → / Miss →" columns; no attack lacking both `blunt` and `cut` reaches punch/slash/whoosh/hammer through the rule.
- [ ] SC6: Player `damaged` hook plays `night_expeditions:combat_impact` (not `debris_impact2`) only when no enemy attack is in progress; shock sting unchanged.
- [ ] SC7: Reloading `revolver` or `gsx_snub_revolver` plays `night_expeditions:revolver_reload` (no pistol reload, no cock); other guns unchanged.
- [ ] SC8: 7 new Vorbis files in `<repo-root>/Sounds/`; 6 CREDITS.md rows; `[DONE]` lines in `sfx/index.txt`.
- [ ] SC9: ef-sim lint: 0 errors, the same 31 warnings as baseline; ef-sim run: `all checks passed`; `tools/matched.py` exit 0; NE builds into a scratch InstallDir.
- [ ] SC10: `docs/extending.md`, `docs/rules.md`, `README.md` describe attacks / sounds as built.

### Out of Scope
- Player gun-fire sounds per item (`9mm-pistol-shoot-short-reverb`, `single-pistol-gunshot-33`, `perdition-1911` → pistols; `fnp90-burst` → `smg`, `gsx_compact_smg`). Blocked: the shoot action's `"sound": "item"` plays the game item's sound at press (`ExpeditionRun` → `Bridge.PlayItemSound`); an action's `sound` is one static string and no effect can play "the item's own sound", so moving shot sounds into `do` by tag would silence every unmapped gun (other packs', Gunsmith's). Needs an EF feature (e.g. per-item sound in `item_stats`, or `sound` cases on actions). Follow-up.
- Player melee sounds by item vocabulary tags (`#cut` on items) — waits on EF item_groups→item_tags plan (+ EF main.json weapon tags, `#stun`).
- Per-attack heavy/aimed lines (generic `ne_enemy_heavy_hit`/`ne_enemy_aimed_hit` stay); attack-naming tells.
- Any localization edit; any balance change (to-hit, damage, weights all unchanged).
- Revolvers skipping the brass-drop sound after a shot (possible later, 1-line cond).
- EF version bump / release (see Dependencies).

---

## Context

### Current State
- `combat.json` `enemy_attack` (params `kind` 0/1/2): melee enemy not close → charge; else d20 check. Success: say heavy/aimed generic line or `{self}_hit` variants 2; `hurt`; maybe bleed. Failure: say `ne_enemy_miss_cover` (in cover) or `{self}_miss` variants 2; in cover play `block_1|block_2` vol 0.8. No other sound.
- `{self}` = enemy id → keys `ne_enemy_<x>_hit_0/1`, `_miss_0/1`: 92 keys, 4 per enemy, all 3 CSVs.
- Intents `attack`, `heavy`, `take_aim` (next `aimed_shot`), `aimed_shot` have no `attack` field. Behaviors: `melee`/`melee_boss` set `heavy`; `ranged`/`ranged_boss` set `take_aim`.
- `kit.json` night kit `on.damaged`: `self.#player && self.hp > 0` → `debris_impact2`; then shock sting (`hit.n * 3 >= self.max_hp`). `knocked_out` hook plays `debris_impact` + `knocked_out`.
- `kit.json` `reload`: `capacity >= 8` → `smg_reload`; else `pistol_reload` + `night_expeditions:pistol_cock`. EF item_stats: `revolver` cap 6 (main.json), `gsx_snub_revolver` cap 5 (gunsmith.json) → both take the pistol branch now.
- `rules.json` `item_stats` already tags items by id (`non_lethal`, `makeshift`).
- EF semantics (docs/combat.md § Attacks, § Sounds; docs/text.md § Key templates): attack picked at intent choice, cached; `next` keeps it; prefer list narrows, never requires; `attack.#TAG`, `attack.has_hit`, `attack.has_miss`, `{attack.$hit}` readable in the intent's do and every hook fired meanwhile (player `damaged`); `attack_sound` plays `hit_sound|miss_sound` → `sound` → `else`; `else` also runs with no attack in progress. Attack keys resolve in the pack of the showing line (NE's) unless pack-qualified.
- Baseline (EF `feec827`, NE working tree with human rename, 2026-11-22): `lint night_expeditions: 0 error(s), 31 warning(s)` (exit 1 under --strict because of warnings; 27 quoted-rumour + 4 jp/zh placeholder warnings); `run --runs 2000` → `ef-sim night_expeditions: all checks passed`, exit 0.
- Source durations: combat-impact 1.08 s | hammer-smash 2.12 s | samurai-slash 0.72 s | slashkut 0.55 s | machine-gun 4.05 s | clean-revolver-reload 3.37 s | steam-sfx 25.08 s.
- Prior sound conventions: `ffmpeg -i sfx/<src>.mp3 -ar 48000 -ac 2 -c:a libvorbis -q:a 4 Sounds/<name>.ogg`; trims via `-ss/-t` + `afade`; CREDITS.md table row per sound; `[DONE] Sounds/<name>.ogg, <where/how>` under the index entry.

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/enemies.json` | 23 enemy defs | add `attacks` per § Attack Table |
| `ExpeditionFramework/combat.json` | `enemy_attack`, intents | 2 new shared effects; `enemy_attack` lines + sounds; 4 intents get `attack` |
| `ExpeditionFramework/kit.json` | night kit hooks, reload | `damaged` sound swap + attack skip; revolver reload branch |
| `ExpeditionFramework/rules.json` | `item_stats` | tag `revolver`, `gsx_snub_revolver` as `revolver` |
| `docs/extending.md` | modder guide | enemy example gets `attacks`; tag→sound paragraph |
| `docs/rules.md` | player rules | one Fighting bullet |
| `README.md` | file table | `Sounds/*.ogg` row wording |
| `CREDITS.md` | sound sources | 6 rows |
| `Sounds/*.ogg` (gitignored, `<repo-root>`) | built mod audio | 7 new files |
| `sfx/index.txt` (gitignored, `<repo-root>`) | human's sound intents | `[DONE]` lines |

### Dependencies
- **Requires:** human's id rename (`night_expeditions_reborn` → `night_expeditions`, csproj rename; 19 files incl. combat/enemies/kit.json) committed on `master` first — this plan edits 3 of those files and assumes post-rename ids. EF `../ExpeditionFramework` at ≥ `feec827` (attacks, `attack_sound`).
- **Blocks:** NE player gun-fire sounds (needs EF per-item sound feature); NE item-vocabulary sounds (needs EF item-tags plan).
- **Release note:** NE and EF manifests both say 1.0.0; NE built from this plan loads only on an EF that has `attacks`. Publishing NE needs an EF release (version bump) containing `feec827` first. Not done here.

### Constraints
- Never install into `../../Mods` (game may be running): build with `-p:InstallDir=` a scratch dir.
- Source hygiene (SKILL.md): no projex ids/labels in JSON comments; rationale comments name the rejected alternative.
- Keep existing JSON style: `enemies.json` multi-line, but each attack on one line (EF docs style); `combat.json` compact.
- Key reuse: no new localization keys; jp/zh untouched.
- Sounds/ and sfx/ are gitignored and exist only in the main checkout (`<repo-root>`): audio work happens there, never in the worktree.

### Assumptions
- A1: `attack.#beam` / `attack.#spray` in a `when` raise no lint warning even though only `spray` is used (verify in V1; if `#beam` warns, keep it only if the warning is about unused attack tags in general — otherwise drop `#beam` from both rules and note it).
- A2: `cond` with no matching case and no default does nothing (miss rule relies on it for silent misses). Verify in EF docs/effects.md § cond at Step 4.
- A3: `"pistol_fire"` is a valid stock game sound id for the `sound` effect (EF Showcase uses it in `lash_hit_sound`).
- A4: `attack.has_hit` reads 1 inside the player `damaged` hook fired by `hurt` within an intent with an attack (EF docs § Attacks "Reading it"); 0 elsewhere.
- A5: ef-sim's seeded rows tolerate the extra attack-pick roll (statistics unchanged; per-seed numbers may shift). Mechanics are unchanged, so V2/V3 must still pass.

### Impact Analysis
- **Direct:** 4 pack JSON files, 3 docs, CREDITS.md, gitignored audio.
- **Adjacent:** every fight (sounds per enemy turn); framework sound queue spaces several sounds in one press (shot → enemy burst → shock sting).
- **Downstream:** other packs' enemies using NE intents (per docs/extending.md): with no `attacks` they get no attack → old `{self}_hit` lines, rule fallback sounds (impact on hit, silent miss). Balance tables (docs/balance.md) not expected to move.

---

## Attack Table

Keys: `H0` = `ne_enemy_<id>_hit_0`, `M1` = `ne_enemy_<id>_miss_1`, etc. Weight: default 1 everywhere (= today's 50/50 variants). "Own" = attack's own sound field (bypasses the rule). Hit/Miss columns = expected result (rule or own). `—` = no sound.

| Enemy (`ne_enemy_`) | Attack | Tags | Hit / Miss key | Own | Hit → | Miss → |
|---|---|---|---|---|---|---|
| stranger | shiv | cut | H0 / M0 | | slash | whoosh |
| stranger | knee | blunt | H1 / M1 | | punch | whoosh |
| peddler | blade | cut | H0 / M0 | | slash | whoosh |
| peddler | cart | blunt | H1 / M1 | | punch | whoosh |
| lookout | blade | cut | H0 / M0 | | slash | whoosh |
| lookout | drop | blunt | H1 / M1 | | punch | whoosh |
| rats | swarm | natural, pierce | H0 / M0 | | impact | — |
| rats | bite | natural, pierce | H1 / M1 | | impact | — |
| scav | zip_gun | projectile, kinetic, single_shot | H0 / M0 | | shot | shot |
| scav | panic_shot | projectile, kinetic | H1 / M1 | | shot | shot |
| knifer | slash | cut | H0 / M0 | | slash | whoosh |
| knifer | stab | cut | H1 / M1 | | slash | whoosh |
| pump_warden | wrench | blunt, heavy | H0 / M0 | | punch | hammer |
| pump_warden | rush | blunt | H1 / M1 | | punch | whoosh |
| brood_mother | teeth | natural, pierce | H0 / M0 | | impact | — |
| brood_mother | jaws | natural, pierce | H1 / M1 | | impact | — |
| sluice_boss | rifle | projectile, kinetic, single_shot | H0 / M0 | | shot | shot |
| sluice_boss | double_tap | projectile, kinetic, semi_auto | H1 / M1 | | shot | shot |
| drone | burst | projectile, kinetic, full_auto | H0 / M0 | | burst | burst |
| drone | flechette | projectile, pierce, single_shot | H1 / M1 | `miss_sound`: servo | shot | servo |
| looter | round | projectile, kinetic, semi_auto | H0 / M0 | | shot | shot |
| looter | carbine | projectile, kinetic, semi_auto, loud | H1 / M1 | | shot | shot |
| enforcer | arc_baton | blunt, energy, stun | H0 / M0 | | punch | whoosh |
| enforcer | takedown | blunt | H1 / M1 | | punch | whoosh |
| rival | baton | blunt | H0 / M0 | | punch | whoosh |
| rival | read | blunt | H1 / M1 | | punch | whoosh |
| lockdown | rotary | projectile, kinetic, full_auto, loud | H0 / M0 | | burst | burst |
| lockdown | slug | projectile, kinetic, single_shot, heavy, loud | H1 / M1 | `miss_sound`: servo | shot | servo |
| riot_captain | shield | blunt | H0 / M0 | | punch | whoosh |
| riot_captain | maul | blunt, cut, heavy | H1 / M1 | | slash | hammer |
| drone_swarm | crossfire | projectile, kinetic, full_auto | H0 / M0 | | burst | burst |
| drone_swarm | flechettes | projectile, pierce, full_auto | H1 / M1 | | burst | burst |
| welder | torch | burn | H0 / M0 | `sound`: hiss | hiss | hiss |
| welder | sweep | burn | H1 / M1 | `sound`: hiss | hiss | hiss |
| slag_bot | dross | thrown, burn | H0 / M0 | `sound`: hiss | hiss | hiss |
| slag_bot | jet | spray, burn | H1 / M1 | `sound`: hiss | hiss | hiss |
| scrap_hound | jaws | natural, pierce | H0 / M0 | | impact | — |
| scrap_hound | claws | natural, cut | H1 / M1 | | slash | whoosh |
| scarred_hound | fangs | natural, pierce | H0 / M0 | | impact | — |
| scarred_hound | rake | natural, cut | H1 / M1 | | slash | whoosh |
| foreman | sledge | blunt, heavy | H0 / M0 | | punch | hammer |
| foreman | gauntlet | blunt | H1 / M1 | | punch | whoosh |
| crane_operator | rifle | projectile, kinetic, single_shot | H0 / M0 | | shot | shot |
| crane_operator | hook | blunt, heavy | H1 / M1 | `miss_sound`: whoosh | punch | whoosh |
| slag_leader | slam | natural, pierce, heavy | H0 / M0 | | impact | — |
| slag_leader | jaws | natural, pierce | H1 / M1 | | impact | — |

Sound ids: burst = `night_expeditions:machine_gun` | shot = `pistol_fire` (stock) | slash = one of `night_expeditions:slash_1`, `slash_2` | punch = `night_expeditions:punch` | impact = `night_expeditions:combat_impact` | hammer = `night_expeditions:hammer_smash` | whoosh = `night_expeditions:whoosh` | hiss = `night_expeditions:steam_hiss` | servo = `{ "sounds": [ { "audio": "night_expeditions:drone_wake" } ], "volume": 0.5 }`.

Judgment behind the table (from the en.csv lines):
- Pairing is `hit_N` with `miss_N`; every pair reads as one weapon except foreman `gauntlet` (M1 describes a wide hammer swing — still a plain miss, whoosh fits) and peddler `cart` (M1: ducks behind wheels; whoosh harmless).
- Hammer (#heavy blunt): foreman sledge (H0/M0 "sledge buckles the floor plates"), pump_warden wrench (M0 "wrench craters the concrete"), riot_captain maul (M1 "rings like a church bell against the concrete"; H1 "serrated … rakes, tearing" → also `cut` so its hit slashes). Crane hook is heavy blunt but its miss "scythes past your shoulder" is no smash → own `miss_sound` whoosh. Slag_leader slam is `heavy` so the heavy intent picks it, but no `blunt` (jaws), so no hammer.
- Automatic fire: drone burst ("three-round burst"), lockdown rotary ("both barrels", "fusillade"), both drone_swarm attacks ("crossfire", "hailstorm", "synchronized fire").
- Misses where nothing fires: drone M1 ("gimbal stutters, losing lock"), lockdown M1 ("barrels spin down without firing") → servo whirr instead of a gunshot.
- Flame/slag: `spray` would reach the gunshot rule and `thrown`/`burn` alone the impact fallback; both wrong for a torch or molten slag → own `sound` steam hiss.
- `#heavy` preference hits: foreman, pump_warden, riot_captain, slag_leader (all `melee_boss`); others fall back to any. `#single_shot` preference hits: scav, sluice_boss, drone, lockdown, crane_operator; looter, drone_swarm, slag_bot fall back to any.

---

## Implementation

### Overview
Bootstrap worktree after the rename lands → convert audio in the main checkout → enemy attacks → combat wiring → kit/rules → docs → full suite. Steps 3–5 are data-only and only meaningful together; lint/run after each.

### Step 1: Prerequisite, worktree, baseline

**Objective:** Isolate execution and record the baseline the suite compares against.
**Confidence:** High
**Depends on:** human's rename committed on `master`

**Files:** none (worktree under `.projexwt/`)

**Changes:**
- Confirm `git -C <repo-root> status --porcelain` no longer lists the 19 rename files (only untracked imagine/eval projex + `art-reference/` may remain). If the rename is still uncommitted → stop, Blocked.
- Create worktree per execute-projex (`projex-worktree`); record `<work-root>`.
- Baseline from EF folder: `dotnet run -c Release --project tools/EfSim -- lint <work-root> --strict > <scratch>/lint-before.txt`; `... run <work-root> --runs 2000 > <scratch>/run-before.txt`; `... run <work-root> --runs 4000 --digest --tally > <scratch>/digest-before.txt`. Then `python <work-root>/tools/matched.py <work-root>/sim.json <scratch>/digest-before.txt` and record its exit code (V3 expects the same).

**Rationale:** Rename touches 3 target files; editing before it lands would mix the human's change into this branch.
**Verification:** lint-before last line `lint night_expeditions: 0 error(s), 31 warning(s)`; run-before ends `all checks passed`.
**If this fails:** Baseline differs → record the new numbers; V1/V2 compare against them instead.

---

### Step 2: Sound files, credits, index

**Objective:** 7 new oggs in `<repo-root>/Sounds/`; credits + index updated.
**Confidence:** Medium (trim points and gain are by measurement, not by ear)
**Depends on:** None
**Do-Projex: Encouraged**

**Files:**
- `<repo-root>/Sounds/{combat_impact,hammer_smash,slash_1,slash_2,machine_gun,revolver_reload,steam_hiss}.ogg` (untracked)
- `<work-root>/CREDITS.md`
- `<repo-root>/sfx/index.txt` (untracked)

**Changes:** base command `ffmpeg -y -i sfx/<src> -ar 48000 -ac 2 [-ss S -t T] [-af <filters>] -c:a libvorbis -q:a 4 Sounds/<name>.ogg` (run in `<repo-root>`).

| Name | Source (`sfx/`) | Trim / filter |
|---|---|---|
| `combat_impact` | `universfield-combat-impact-352458.mp3` | whole |
| `hammer_smash` | `dragon-studio-hammer-smash-effect-382731.mp3` | whole |
| `slash_1` | `freesound_community-samurai-slash-6845.mp3` | whole |
| `slash_2` | `freesound_community-slashkut-108175.mp3` | whole |
| `machine_gun` | `dragon-studio-machine-gun-sfx-631486.mp3` | one burst: find onset with `silencedetect=n=-40dB:d=0.1`; `-ss <onset> -t 1.5`, `afade=t=out:st=1.2:d=0.3` |
| `revolver_reload` | `freesound_community-clean-revolver-reload-6889.mp3` | whole |
| `steam_hiss` | `freesound_community-steam-sfx-26907.mp3` | loudest 1.2 s (pick via `astats`/`ebur128` per-second RMS); `afade=t=in:d=0.05,afade=t=out:st=0.8:d=0.4`; no far filter (unlike `foundry_steam`) |

Gain: measure `volumedetect` `max_volume` of `Sounds/punch.ogg`; for each new file whose `max_volume` differs by > 2 dB, bake `volume=<diff>dB` into `-af` so it lands within ±2 dB of punch. Machine gun: then a further −3 dB (sustained fire reads louder than a single blow).

CREDITS.md rows (insert before `enter_area.ogg` row or at table end, same format):
```
| `combat_impact.ogg` | universfield | https://pixabay.com/sound-effects/film-special-effects-combat-impact-352458/ |
| `hammer_smash.ogg` | dragon-studio | https://pixabay.com/sound-effects/film-special-effects-hammer-smash-effect-382731/ |
| `slash_1.ogg`, `slash_2.ogg` | freesound_community | https://pixabay.com/sound-effects/film-special-effects-samurai-slash-6845/<br>https://pixabay.com/sound-effects/film-special-effects-slashkut-108175/ |
| `machine_gun.ogg` | dragon-studio | https://pixabay.com/sound-effects/film-special-effects-machine-gun-sfx-631486/ |
| `revolver_reload.ogg` | freesound_community | https://pixabay.com/sound-effects/film-special-effects-clean-revolver-reload-6889/ |
| `steam_hiss.ogg` | freesound_community | https://pixabay.com/sound-effects/film-special-effects-steam-sfx-26907/ |
```

`sfx/index.txt` — add one line after each entry's intent line (steam entry: after its existing `[DONE]` line of the Foundry group):
- combat-impact: `[DONE] Sounds/combat_impact.ogg, when you are hurt by anything but an enemy's attack, and for an enemy attack with no sound of its kind (bites); replaces the game's debris sound`
- hammer-smash: `[DONE] Sounds/hammer_smash.ogg, when an enemy's heavy blunt blow misses (foreman's sledge, pump warden's wrench, riot captain's maul)`
- slashkut + samurai-slash (one line after the shared intent): `[DONE] Sounds/slash_1.ogg (samurai-slash), slash_2.ogg (slashkut); one picked when an enemy's cutting attack hits`
- machine-gun: `[DONE] Sounds/machine_gun.ogg, one 1.5s burst, on every attack of the drone's burst, Lockdown's rotary barrels and the drone swarm`
- revolver-reload: `[DONE] Sounds/revolver_reload.ogg, on reloading the revolver or Gunsmith's snub revolver (instead of the pistol reload)`
- steam: `[DONE] Sounds/steam_hiss.ogg, a 1.2s close cut, for the welder's torch and the slag bot's attacks`

**Rationale:** Same pipeline as previous sound patches. Gain matching by measurement because nobody can listen during execution.
**Verification:** V7, V8.
**If this fails:** delete the new oggs; revert CREDITS.md; remove added index lines.

---

### Step 3: Enemy attacks

**Objective:** SC1, SC2.
**Confidence:** High
**Depends on:** Step 1
**Do-Projex: Encouraged**

**Files:** `<work-root>/ExpeditionFramework/enemies.json`

**Changes:** for each enemy, insert an `attacks` field right after `behavior`, from § Attack Table, one attack per line. Example (drone; others follow the same shape):

```json
// Before:
      "behavior": "ranged",
// After:
      "behavior": "ranged",
      "attacks": {
        "burst": { "tags": ["projectile", "kinetic", "full_auto"], "hit": "ne_enemy_drone_hit_0", "miss": "ne_enemy_drone_miss_0" },
        // Its miss line has the gimbal lose lock and fire nothing, so it whirs instead of taking the gunshot the tag rule gives a projectile.
        "flechette": { "tags": ["projectile", "pierce", "single_shot"], "hit": "ne_enemy_drone_hit_1", "miss": "ne_enemy_drone_miss_1",
                       "miss_sound": { "sounds": [ { "audio": "night_expeditions:drone_wake" } ], "volume": 0.5 } }
      },
```

Own-sound attacks carry a one-line comment naming what the tag rule would have played and why that is wrong (welder/slag_bot: "spray reaches the gunshot and burn alone the thud; a torch and molten slag hiss"; crane hook: "a heavy blunt miss is the hammer smash; the hook swings past, it hits nothing"; lockdown slug: as drone). Welder `torch`/`sweep` and slag_bot `dross`/`jet`: `"sound": "night_expeditions:steam_hiss"`.

**Rationale:** Reusing keys keeps jp/zh/en intact and preserves today's line distribution (two attacks, weight 1 each ≈ variants 2). Own sound fields only where the tag rule would be audibly wrong; tags stay truthful to the text so future rules (player-side vocabulary) read them correctly.
**Verification:** V4 (attack table + keys), V1.
**If this fails:** `git -C <work-root> checkout -- ExpeditionFramework/enemies.json`.
**Verify-Projex: Encouraged** (46 hand-written entries; easy to swap a key or tag)

---

### Step 4: Combat wiring

**Objective:** SC3, SC4, SC5.
**Confidence:** High
**Depends on:** Step 3

**Files:** `<work-root>/ExpeditionFramework/combat.json`

**Changes:**

(a) New shared effects, inserted just before `// The enemy in self attacks.`:

```json
    // The sound of the attack in progress: its own hit_sound, miss_sound or sound when it has one, else by its tags,
    // first match first. Delivery comes before damage form, so a bayonet charge that is a projectile is heard as a shot;
    // an attack with neither blunt nor cut never gets a melee sound, and a miss with nothing that fits is silent rather
    // than a whoosh for a bite.
    "enemy_hit_sound": [ { "attack_sound": { "on": "hit", "else": [ { "cond": [
      { "when": "attack.#full_auto", "do": [ { "sound": "night_expeditions:machine_gun" } ] },
      { "when": "attack.#projectile || attack.#beam || attack.#spray", "do": [ { "sound": "pistol_fire" } ] },
      { "when": "attack.#cut", "do": [ { "sound": { "sounds": [ { "audio": "night_expeditions:slash_1" }, { "audio": "night_expeditions:slash_2" } ] } } ] },
      { "when": "attack.#blunt", "do": [ { "sound": "night_expeditions:punch" } ] },
      { "do": [ { "sound": "night_expeditions:combat_impact" } ] }
    ] } ] } } ],
    "enemy_miss_sound": [ { "attack_sound": { "on": "miss", "else": [ { "cond": [
      { "when": "attack.#full_auto", "do": [ { "sound": "night_expeditions:machine_gun" } ] },
      { "when": "attack.#projectile || attack.#beam || attack.#spray", "do": [ { "sound": "pistol_fire" } ] },
      { "when": "attack.#heavy && attack.#blunt", "do": [ { "sound": "night_expeditions:hammer_smash" } ] },
      { "when": "attack.#blunt || attack.#cut", "do": [ { "sound": "night_expeditions:whoosh" } ] }
    ] } ] } } ],
```

(b) `enemy_attack` success/failure:

```json
// Before (success):
            { "say": { "cases": [
              { "when": "arg.kind == 1", "text": "ne_enemy_heavy_hit", "args": ["self.name", "run.harm"], "tone": "bad" },
              { "when": "arg.kind == 2", "text": "ne_enemy_aimed_hit", "args": ["self.name", "run.harm"], "tone": "bad" },
              { "text": "{self}_hit", "variants": 2, "args": ["self.name", "run.harm"], "tone": "bad" }
            ] } },
            { "hurt": "run.harm" },
// After (success):
            { "say": { "cases": [
              { "when": "arg.kind == 1", "text": "ne_enemy_heavy_hit", "args": ["self.name", "run.harm"], "tone": "bad" },
              { "when": "arg.kind == 2", "text": "ne_enemy_aimed_hit", "args": ["self.name", "run.harm"], "tone": "bad" },
              { "when": "attack.has_hit", "text": "{attack.$hit}", "args": ["self.name", "run.harm"], "tone": "bad" },
              { "text": "{self}_hit", "variants": 2, "args": ["self.name", "run.harm"], "tone": "bad" }
            ] } },
            // Before the hurt: the damaged hook stays quiet at 0 health, so a sound played there would drop on a knockout blow.
            { "enemy_hit_sound": {} },
            { "hurt": "run.harm" },

// Before (failure):
              { "text": "{self}_miss", "variants": 2, "args": ["self.name"], "tone": "enemy" }
            ] } },
            { "if": { "when": "player.in_cover", ...block_1|block_2... } }
// After (failure):
              { "when": "attack.has_miss", "text": "{attack.$miss}", "args": ["self.name"], "tone": "enemy" },
              { "text": "{self}_miss", "variants": 2, "args": ["self.name"], "tone": "enemy" }
            ] } },
            { "enemy_miss_sound": {} },
            { "if": { "when": "player.in_cover", ...unchanged... } }
```

Update the `enemy_attack` comment: `// The enemy in self attacks with the attack its intent picked. kind: 0 normal, 1 heavy, 2 aimed. An enemy without attacks (another pack's) uses its {self}_hit / {self}_miss lines.`

(c) Intents:
```json
"attack": { "label": "ne_intent_attack", "tone": "enemy", "attack": true, "do": [ { "enemy_attack": {} } ] },
"heavy":      { ..., "attack": "#heavy", ... }            // prefers a heavy weapon, any attack without one
"take_aim":   { ..., "attack": "#single_shot", ... }      // aimed_shot keeps it through next
"aimed_shot": { ..., "attack": true, ... }
```
(insert `"attack"` after `"interruptible"` / `"tone"`, keep everything else verbatim).

**Rationale:** One rule, two shared effects, single place to tune. Sound before `hurt` rather than in the `damaged` hook (rejected: hook skips at 0 hp → silent knockout blow; and the hook can't see miss). Shared fallback lines keep foreign enemies working. `attack: true` on `aimed_shot` only matters if something forces it; `next` keeps take_aim's pick.
**Verification:** V1, V2, V5, V6.
**If this fails:** `git -C <work-root> checkout -- ExpeditionFramework/combat.json`.
**Verify-Projex: Encouraged** (rule order is the whole contract of the human's sound rule)

---

### Step 5: Player hit sound and revolver reload

**Objective:** SC6, SC7.
**Confidence:** High
**Depends on:** Step 2 (files exist), Step 4
**Do-Projex: Encouraged**

**Files:** `<work-root>/ExpeditionFramework/kit.json`, `<work-root>/ExpeditionFramework/rules.json`

**Changes:**
```json
// kit.json night kit on.damaged — Before:
          { "if": { "when": "self.#player && self.hp > 0", "then": [ { "sound": "debris_impact2" } ] } },
// After:
          // An enemy's attack plays its own sound (enemy_attack, combat.json), so this thud is for every other hurt: bleeding,
          // a trap, a fall. Playing it for attacks too would stack a thud on every gunshot and slash.
          { "if": { "when": "self.#player && self.hp > 0 && !attack.has_hit", "then": [ { "sound": "night_expeditions:combat_impact" } ] } },

// kit.json reload — Before:
        { "cond": [ { "when": "item.capacity >= 8", "do": [ { "sound": "smg_reload" } ] }, { "do": [ { "sound": "pistol_reload" }, { "sound": "night_expeditions:pistol_cock" } ] } ] },
// After:
        { "cond": [
          { "when": "item.#revolver", "do": [ { "sound": "night_expeditions:revolver_reload" } ] },
          { "when": "item.capacity >= 8", "do": [ { "sound": "smg_reload" } ] },
          { "do": [ { "sound": "pistol_reload" }, { "sound": "night_expeditions:pistol_cock" } ] }
        ] },

// rules.json item_stats — add after "hatchet":
    "hatchet": { "ne_sides_adj": 3 },
    "revolver": { "tags": ["revolver"] },
    "gsx_snub_revolver": { "tags": ["revolver"] }
```
Update the `item_stats` comment block's sentence "Combat logic only ever reads the tag or the stuns stat, never item ids." → keep, and append: "revolver picks the cylinder reload sound (kit.json reload)."

**Rationale:** Revolver detection via item_stats tag, not ids in logic (house rule in that comment); a capacity cut can't tell a 6-shot revolver from a 6-round pistol. `!attack.has_hit` is the documented attack-in-progress read; every NE attack has a hit key.
**Verification:** V1, V5.
**If this fails:** checkout both files.

---

### Step 6: Docs

**Objective:** SC10.
**Confidence:** High
**Depends on:** Steps 3–5
**Do-Projex: Encouraged**

**Files:** `<work-root>/docs/extending.md`, `docs/rules.md`, `README.md`

**Changes:**
- `docs/extending.md` § Adding an enemy or a fight: add to the smuggler example, after `behavior`:
  `"attacks": { "pistol": { "tags": ["projectile", "kinetic", "semi_auto"], "hit": "my_smuggler_hit", "miss": "my_smuggler_miss" } },`
  and after the example paragraph add: NER's intents pick from `attacks` (heavy blows prefer `heavy`, aimed shots `single_shot`); the line shown is the attack's `hit`/`miss` key, which NER's line looks up in NER's pack unless it names one, so write `"my_mod:my_smuggler_hit"` (update the example keys to that form); the sound follows the tags — `full_auto` a burst, `projectile`/`beam`/`spray` a shot, `cut` a slash, `blunt` a punch (a missed `heavy` blunt blow a hammer smash), anything else a thud on a hit and nothing on a miss — or the attack's own `sound`/`hit_sound`/`miss_sound`; an enemy without `attacks` uses `{id}_hit_0/1`, `{id}_miss_0/1`. Link [Attacks](../../ExpeditionFramework/docs/combat.md#attacks).
- `docs/rules.md` § Fighting, new bullet: "Each enemy fights with its own weapons. A heavy blow uses its heaviest one when it has one, an aimed shot its single-shot gun, and the line and sound say which."
- `README.md` `Sounds/*.ogg` row: "Each area's loops and far-off noises, and a few hits" → "Each area's loops and far-off noises, and the sounds of a fight".

**Rationale:** Modders copying an NE enemy must know attacks exist and that foreign keys need a pack prefix (EF docs/text.md § Keys from other packs).
**Verification:** V9 + judgment J3.
**If this fails:** checkout the three docs.

---

### Step 7: Full suite

**Objective:** SC9 and everything above together.
**Confidence:** High
**Depends on:** Steps 1–6

**Files:** scratch only (`<scratch>/check_attacks.py`, outputs, build dir) — removed or outside the worktree before close.

**Changes:** create `<scratch>/check_attacks.py` (not committed):

```python
import json, re, sys
root = sys.argv[1]
def jc(path):
    s = open(path, encoding="utf-8-sig").read()
    out, i, ins = [], 0, False
    while i < len(s):
        c = s[i]
        if ins:
            out.append(c)
            if c == "\": out.append(s[i+1]); i += 1
            elif c == '"': ins = False
        elif c == '"': ins = True; out.append(c)
        elif s.startswith("//", i):
            while i < len(s) and s[i] != "
": i += 1
            continue
        else: out.append(c)
        i += 1
    return json.loads(re.sub(r",(s*[}]])", r"", "".join(out)))
en = jc(root + "/ExpeditionFramework/enemies.json")["enemies"]
keys = {lang: {l.split(",", 1)[0] for l in open(f"{root}/Localization/{lang}.csv", encoding="utf-8-sig")} for lang in ("en", "jp", "zh")}
def rule(t, hit):
    if "full_auto" in t: return "burst"
    if {"projectile", "beam", "spray"} & t: return "shot"
    if hit:
        if "cut" in t: return "slash"
        if "blunt" in t: return "punch"
        return "impact"
    if "heavy" in t and "blunt" in t: return "hammer"
    if {"blunt", "cut"} & t: return "whoosh"
    return "-"
bad, n = [], 0
for eid, e in en.items():
    atk = e.get("attacks") or {}
    if not atk: bad.append(eid + ": no attacks")
    for name, a in atk.items():
        n += 1
        t = set(a.get("tags", []))
        for f in ("hit", "miss"):
            for lang, ks in keys.items():
                if a.get(f) not in ks: bad.append(f"{eid}.{name}.{f} {a.get(f)} missing in {lang}")
        for hit in (True, False):
            own = a.get("hit_sound" if hit else "miss_sound") or a.get("sound")
            got = "own" if own else rule(t, hit)
            if not {"blunt", "cut"} & t and got in ("slash", "punch", "whoosh", "hammer"):
                bad.append(f"{eid}.{name}: melee sound {got} without blunt/cut")
            print(f"{eid}.{name} {'hit' if hit else 'miss'} {got}")
print(f"enemies {len(en)} attacks {n} problems {len(bad)}")
for b in bad: print("BAD", b)
sys.exit(1 if bad or len(en) != 23 else 0)
```

Run every row of § Deterministic Suite; build into scratch InstallDir; diff lint/digest against Step 1 files.

**Rationale:** Attack keys and the sound outcome per attack are invisible to lint (dynamic keys) and to ef-sim (no audio); the script makes both deterministic.
**Verification:** V1–V10.
**If this fails:** fix the failing step; never relax an expectation without recording why in the execution log.

---

## Verification Plan

### Deterministic Suite

Run EfSim commands from `../ExpeditionFramework` (the EF repo); `<work-root>` = the NE worktree; `<scratch>` = a session scratch dir outside both repos.

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | SC9, Steps 3–5 | `dotnet run -c Release --project tools/EfSim -- lint <work-root> --strict > <scratch>/lint-after.txt; diff <(grep -v '^lint ' <scratch>/lint-before.txt) <(grep -v '^lint ' <scratch>/lint-after.txt)` and `tail -1 <scratch>/lint-after.txt` | diff empty; last line `lint night_expeditions: 0 error(s), 31 warning(s)` | schema errors, bad prefer tags, unknown sound/effect ids, new warnings |
| V2 | SC9 | `dotnet run -c Release --project tools/EfSim -- run <work-root> --runs 2000 > <scratch>/run-after.txt; tail -n 1 <scratch>/run-after.txt` | `ef-sim night_expeditions: all checks passed`, exit 0 | missing text while playing (attack keys), broken effects, offered-option regressions |
| V3 | SC9 | `dotnet run -c Release --project tools/EfSim -- run <work-root> --runs 4000 --digest --tally > <scratch>/digest-after.txt; python <work-root>/tools/matched.py <work-root>/sim.json <scratch>/digest-after.txt` | exit 0 | balance drift breaking the Foundry/Annex matched gap |
| V4 | SC1, SC2, SC5 | `python <scratch>/check_attacks.py <work-root>` | last summary `enemies 23 attacks 46 problems 0`, exit 0; each printed outcome equals § Attack Table Hit/Miss column ("own" where Own is set) | missing/misspelled keys, wrong tags, melee sound on non-melee attack |
| V5 | SC3, SC6, SC7 | `cd <work-root>/ExpeditionFramework; grep -c '"attack": true' combat.json; grep -c '"attack": "#heavy"' combat.json; grep -c '"attack": "#single_shot"' combat.json; grep -c debris_impact2 kit.json; grep -c -F '!attack.has_hit' kit.json; grep -c -F 'item.#revolver' kit.json; grep -c -F '"tags": ["revolver"]' rules.json` | 2, 1, 1, 0, 1, 1, 2 | intents not wired, stock thud left, revolver branch missing |
| V6 | SC4 | `grep -c -F -e attack.has_hit -e attack.has_miss -e enemy_hit_sound -e enemy_miss_sound <work-root>/ExpeditionFramework/combat.json` | ≥ 6 lines (2 defs + 2 calls + 2 cases) | lines/sounds not wired |
| V7 | SC8 | `for f in combat_impact hammer_smash slash_1 slash_2 machine_gun revolver_reload steam_hiss; do ffprobe -v error -select_streams a:0 -show_entries stream=codec_name:format=duration -of csv=p=0 <repo-root>/Sounds/$f.ogg; done` | 7 results, codec `vorbis`; machine_gun ≤ 1.6 s; steam_hiss ≤ 1.3 s | missing/wrong-format/untrimmed files |
| V8 | SC8 | `grep -c -F -e combat_impact.ogg -e hammer_smash.ogg -e slash_1.ogg -e machine_gun.ogg -e revolver_reload.ogg -e steam_hiss.ogg <work-root>/CREDITS.md; grep -c -e '^.DONE. Sounds/combat_impact' -e '^.DONE. Sounds/hammer_smash' -e '^.DONE. Sounds/slash_1' -e '^.DONE. Sounds/machine_gun' -e '^.DONE. Sounds/revolver_reload' -e '^.DONE. Sounds/steam_hiss' <repo-root>/sfx/index.txt` | 6, 6 | credits/index not updated |
| V9 | SC10 | `grep -c '"attacks"' <work-root>/docs/extending.md; grep -c 'heaviest' <work-root>/docs/rules.md; grep -c 'sounds of a fight' <work-root>/README.md` | ≥1, 1, 1 | docs not updated |
| V10 | SC9 | `dotnet build <work-root>/NightExpeditions.csproj -c Release "-p:InstallDir=<scratch>/ne-install/" "-p:GameManaged=<abs path to Probably Stolen>/Probably Stolen_Data/Managed/"` then `ls <scratch>/ne-install/ExpeditionFramework/enemies.json` | exit 0; file exists | build break; install never touches `../../Mods` |

(The worktree sits two levels deeper than the main checkout, so the csproj's relative `GameManaged` must be overridden. Its `Sounds/` is empty — the scratch install has no audio; sounds are checked in `<repo-root>/Sounds/` by V7.)

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1: In-game listen after merge + normal install by the human: a melee fight (stranger/knifer: slash/whoosh), a drone or Lockdown (burst, servo on the spin-down miss), foreman (hammer on a missed sledge), welder (hiss), bleeding tick (impact), revolver reload | SC5–SC8 | Playback, loudness and ordering in the game's sound queue; ef-sim has no audio |
| J2: Pairing/tags read right against the en.csv lines (§ Attack Table judgment notes) | SC1 | Semantic match of prose to tags |
| J3: Docs paragraphs accurate and in house tone | SC10 | Prose quality |

### Acceptance Criteria Validation
| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| SC1 | V4, J2 | 23 enemies, 46 attacks, table match |
| SC2 | V4, V2 | 0 missing keys; run passes |
| SC3 | V5, V1 | counts 2/1/1; no lint error |
| SC4 | V6, V2 | wired; run passes |
| SC5 | V4, J1 | outcomes = table; no melee sound without blunt/cut |
| SC6 | V5, J1 | no debris_impact2; has_hit guard |
| SC7 | V5, J1 | revolver branch + 2 tags |
| SC8 | V7, V8 | 7 oggs; 6 + 6 lines |
| SC9 | V1, V2, V3, V10 | as listed |
| SC10 | V9, J3 | present |

---

## Rollback Plan

1. `projex-abandon` with `--worktree` (drops the branch and worktree; master untouched).
2. Delete the 7 new oggs from `<repo-root>/Sounds/` and the added `[DONE]` lines from `<repo-root>/sfx/index.txt` (both untracked; git can't restore them — note what was added in the execution log).

---

## Notes

### Risks
- Sound stacking in one press (player shot, enemy burst, shock sting): framework spaces them, may still crowd. Mitigation: J1; volumes baked per Step 2; can lower via `volume` in the rule later.
- `pistol_fire` for every enemy gun, rifles included: generic. Mitigation: per-attack `hit_sound`/`miss_sound` once the pistol/rifle oggs are mapped (player-side follow-up).
- Rule duplicates miss/hit delivery cases; a future tag added to one must be added to the other. Mitigation: they sit adjacent with one comment.
- EF release ordering (see Dependencies): shipping NE before an EF release with attacks breaks loading.
- `drone_wake` doubles as the servo miss and the "drone appears" sound; may read odd. Mitigation: J1; fallback is to drop the two `miss_sound` overrides (gunshot then plays).

### Follow-ups (not this plan)
- EF: per-item fire sound (pack-set) → NE maps 9mm / gunshot-33 (both tuned down) / 1911 to pistols, fnp90 to `smg`, `gsx_compact_smg`.
- EF item-tags plan → NE tags its own items / player melee sounds by vocabulary.
- Revolvers drop no brass after a shot.
- Optional per-attack heavy/aimed lines, tells naming the weapon.

### Split Verdict
`No split — heuristic tripped but steps tightly coupled` (rationale: ~565 lines and 7 steps trip the size heuristic, ~42 KB; one NE pack scope, no cross-repo/upstream mixing. Steps 3–5 share one contract — attack keys/tags in enemies.json, the rule and lines in combat.json, the attack-in-progress guard in kit.json — and none is useful or testable alone; Step 2 audio is what Steps 4–5 reference. A split would only add ordering overhead.)

### Open Questions
- (none)
