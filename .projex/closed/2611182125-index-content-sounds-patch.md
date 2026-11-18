# Patch: Index Content Sounds

> **Status:** Complete
> **Author:** Claude Fable 5.2
> **Parent:** User
> **Directive:** Patch the content: wire the remaining `sfx/index.txt` entries into the pack.
> **Source Plan:** Direct
> **Result:** Partial Success — 14 entries wired, lints and sims; not yet heard in game. 6 entries wait on per-item sounds in Expedition Framework (EF); 1 has no file
> **Related Projex:** `2611182039-search-and-shell-sounds-patch.md` | `2611182101-held-sounds-rail-conditions-appeared-hook-patch.md` (EF repo — `until`, rail `when`/`once`, `appeared` used here)

---

## Summary

Placement inferred from user notes (cover = metal blocked; cough = wounded person asking for medicine; glass = medic vial case) and pack text.

| Index entry | Sound | Where |
|---|---|---|
| Patrol footsteps, cut on action | `footsteps` | `events.json` `patrol` `enter`; `until: "action"`, fade 0.4, volume 0.7 |
| Low-health loop | `danger` | `areas.json` rail ×3; `when: player.hp * 3 < player.max_hp`, fade 3, volume 0.12 |
| Area entry | `enter_area` | `areas.json` rail ×3; `once`, `start` 0.5, fade 1.5, volume 0.7 |
| Drone appears | `drone_wake` | `enemies.json` `ne_enemy_drone`, `ne_enemy_drone_swarm` `on.appeared`; channel `drone_wake` |
| Rats | `rat_squeak` | `enemies.json` `ne_enemy_rats` `on.appeared`; channel `rats` |
| Metal blocked (cover) | `block_1` \| `block_2` | `combat.json` `enemy_attack` failure, when `player.in_cover` |
| Cough | `cough` | `events.json` `stranger` `enter`, delay 0.6 |
| Glass knocked over | `glass_smash` | `events.json` `take_stim`: both loud branches |
| Splash ×2 | `splash_1` \| `splash_2` | `areas.json` `sump_flood`, with the rising-water line |
| Grenade | `grenade` | `events.json` door blow |
| Flash grenade | `flashbang` | `combat.json` `flashbang` action; `events.json` barricade `flash` |
| Backpack before searching bodies | `open_backpack`, `chance_to_skip` 50 | `events.json` `subdued` `strip`; `dark_body` `search` |
| Lost ≥ 1/3 health in a hit | `shock`, volume 0.45 | `kit.json` `damaged`; `rules.json` `hurt` now passes `hit.n` |
| Missed blunt | `whoosh` | `combat.json` `swing_miss` |

---

## Changes

**Files:** `ExpeditionFramework/areas.json` | `combat.json` | `enemies.json` | `events.json` | `kit.json` | `rules.json`

Only behaviour change outside sound: `rules.json` `hurt` adds `"hit": { "n": "arg.n" }` to its `damage`, so the `damaged` hook can read how much one blow took. No roll, no amount changed.

**On disk, untracked:** 16 new `Sounds/*.ogg` (36 total). Plain `libvorbis -q:a 4` conversions, except `splash_1` = `-ss 2.30 -t 2.95`, `splash_2` = `-ss 6.35 -t 2.95`, both 0.35 s fade out. `sfx/index.txt`: 14 `[DONE]` lines added (27 total).

| Name | Source in `sfx/` |
|---|---|
| `footsteps` | `freesound_community-footsteps-in-a-hallway-47842.mp3` |
| `danger` | `oskarsiljins-danger-situation-sound-effect-15635.mp3` |
| `enter_area` | `freesound_community-entering-from-street-to-restricted-area-86667.mp3` |
| `drone_wake` | `freesound_community-wake-up-the-robot-84894.mp3` |
| `rat_squeak` | `u_3yocsblk00-rat-squeaking-sound-effecthd-570216.mp3` |
| `block_1` | `soundnotfrown-sword-hit-416334.mp3` |
| `block_2` | `u_57dzwigavg-bounce-492161.mp3` |
| `cough` | `freesound_community-cough-cough-103526.mp3` |
| `glass_smash` | `freesound_community-bottle-smash-107832.mp3` |
| `splash_1` | `freesound_community-jump-into-water-splash-sound-6999.mp3` |
| `splash_2` | `freesound_community-jump-into-water-splash-sound-6999.mp3` |
| `grenade` | `daviddumaisaudio-grenade-explosion-14-190266.mp3` |
| `flashbang` | `dragon-studio-bang-487680.mp3` |
| `open_backpack` | `firefly_7-open-backpack-600901.mp3` |
| `shock` | `kalsstockmedia-sudden-shock-reveal-bass-283846.mp3` |
| `whoosh` | `freesound_community-whoosh-6316.mp3` |

---

## Verification

**Method:** `ef-sim lint --strict` | `ef-sim run` (EF at `cd384ee`)

**Result:**
```
lint night_expeditions_reborn: 0 error(s), 4 warning(s)     # locale placeholders, older
ef-sim night_expeditions_reborn: 3 check(s) failed          # expect.packing[2], [4], [5], older
```

Same 3 packing-wording failures as before the audio work; no new failure.

**Status:** PASS for load + sim. Playback NOT verified.

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| `2611182009-area-audio-from-sfx-index-patch.md` | Listed most of these as blocked | none (point-in-time record) |

---

## Notes

**Needs EF `cd384ee` or later installed.** Older EF rejects `until`, rail `when`/`once`/`start`/`fade` and the `appeared` hook → pack fails to load.

**Not wired:**

| Entry | Why |
|---|---|
| 3 pistol shots, SMG burst, machine gun, revolver reload | Fire/reload sound comes from the game item; needs EF per-item sounds |
| Slash hits (2), missed hammer | Pack has no blade/hammer item groups; same EF piece |
| Knocked out | Index entry has no file name |
| Grenade on boss weak-point explosive (`enemies.json`) | Left out; door blow only |

**Judgement calls to check by ear:**
- `whoosh` plays on every missed melee swing, not blunt only (no blunt group to test).
- Cover sound plays on any enemy miss in cover, ranged or melee.
- `shock` only via `hurt`; damage dealt to the player by a direct `damage` effect elsewhere would not carry `hit.n`.
- `shock` (8.1 s) and `debris_impact2` both play on a big hit.
- Splash only in the Sump's rising-water set piece; `sunken` event untouched.
- Cough plays for every stranger intro, including the "known" and "keeps away" variants.
- Footsteps clip is 10.9 s, not looped: silence after that if the player waits.
- Low-health loop turns on/off only after an action — healing mid-turn is heard at the end of that action.
- All volumes are guesses.
