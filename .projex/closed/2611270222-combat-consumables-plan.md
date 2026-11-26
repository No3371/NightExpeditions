# Combat consumables for Night Expeditions

> **Status:** Complete
> **Author:** Claude Opus 5.5 (plan subagent, depth 1)
> **Parent:** 2611270153-combat-consumables-eval.md
> **Source:** 2611270153-combat-consumables-eval.md (§ A1 obtainability, § A2 anchors, § A3 effects) + orchestrator decisions on its Open Questions
> **Related Projex:** 2611270153-combat-consumables-eval.md | 2611270226-combat-consumable-gaps-plan.md (EF repo: EF gap plan for G1/G2/G3, awaits user approval) | 2611270345-combat-consumables-execution-audit.md | 2611270401-combat-consumables-audit-fixes-patch.md
> **Log:** 2611270222-combat-consumables-log.md
> **Completed:** 2026-11-27
> **Walkthrough:** 2611270222-combat-consumables-walkthrough.md
> **Worktree:** Yes — execution worktree under `NightExpeditions/.projexwt/` stacked on base `feat/combat-consumables`; close squashes into `feat/combat-consumables` (never `master`)

---

## Summary

Nine base-game drugs and injectors the player already owns become usable on a night out: buffs, a gamble, an enemy debuff, a knockout save, a cleanse, a resist and a regen. All of it is NE pack data (one new file `ExpeditionFramework/consumables.json` for the actions, new statuses in `rules.json`, plus small digest-neutral edits to NE's own `hurt`, crit, hit and bleed/sick rules), text in en/jp/zh, sim rows, docs and player text. No EF change, no C# change, no new loot or store source.

**Scope:** NE repo only (`.projex/` root scope). Data, localization, `sim.json`, `docs/`, README, Workshop description.
**Estimated Changes:** 1 new data file, 6 data files edited, 3 CSVs, `sim.json`, 1 new doc + 5 docs edited, README, `workshop/description.bbcode` (≈ 15 files).

**Items (decompile-verified, eval § A1):** caffeine_pill | smelling_salt | fanta_pill (fentanyl) | dream_dust | nightmare_dust (crafted only, kept) | pure_white_injector | black_injector (Synaprest) | large_purple_injector (Immunivax) | pink_injector. **Dropped:** bandage_item, hemostatic_bandage_item, salve — already EF `#medicine` (EF `main.json` item_stats: heal + `stops_bleeding`), so NE's heal button covers them. Turquoise Combat Stimulant: not obtainable (crew/station layer only), balance anchor only.

---

## Objective

### Problem / Gap / Need
Players carry drugs and injectors bought in the store, but NE offers nothing for them on a night (only `#medicine` heal and `#antitoxin`). The brief asks for in-fight buffs, cures and gambles that fit EF's model, consume on use, and leave baseline balance untouched.

### Success Criteria
- [ ] SC1: Nine actions exist, one per item family, each consuming one item, offered per the action table (Step 3); all nine ids are in `sim.json` `expect.offered` and ef-sim reports them offered.
- [ ] SC2: Baseline untouched: ef-sim rows `runs[0]`–`runs[56]` table lines and digests at committed counts are byte-identical to the pre-change capture.
- [ ] SC3: `ef-sim lint` output identical to the pre-change capture (0 errors, same 31 pre-existing warnings; no new missing-key or placeholder warnings in en/jp/zh).
- [ ] SC4: New doser rows `runs[57]`–`runs[59]` run clean: every drug rule of both doser bots picks at least once; tally shows `surges > 0`, `0 < crashes <= surges`, `0 < ko_saves <= 1`.
- [ ] SC5: Balance band at 4000 runs: each doser row's KO% is within 40%–95% of its twin's KO% (57↔3, 58↔8, 59↔18); `matched.py` gate still PASS.
- [ ] SC6: `tools/rumour_keys.py` and `tools/zoh_members.py` outputs identical to pre-change capture.
- [ ] SC7: Docs: new `docs/consumables.md` (exact rules and numbers as shipped), linked from `docs/README.md` and README; `docs/testing.md`, `docs/balance.md`, `docs/extending.md` updated. Player text (en/jp/zh lines, README bullet, Workshop bullet) states current behaviour, no modder jargon.
- [ ] SC8: Changed-file set equals the Key Files list; no EF file, no `loot.json`, `manifest.xml`, `src/`, `tools/`, version string, `art-reference/` or `workshop/screenshots/` touched; nothing written to any `Mods` folder.

### Out of Scope
- Any EF change (EF gaps G1–G3 go to a separate EF plan; see Notes).
- New loot, peddler or store sources for these items (baseline sim rows/digests must not move).
- The existing `antitoxin` button / `#antitoxin` (green_injector may be unobtainable, eval F3) — untouched.
- Counterfeit/expired/unusable Immunivax: every copy acts genuine (G1).
- Confirm prompts on expensive injectors; base-game addiction/health side effects.
- C# (`src/`), version bumps, install, push, publish.

---

## Context

### Current State
- **Player model:** template `night_area` (`areas.json`): `player: { hp: max(10, 30 - game.wounds * 2), defense: 12, search_mod, shot_mod, sick_mod }`, `kits: ["night", "fighting"]`, HUD status row at `hud.rows[2].parts` (cover/aim/bleeding/sick/shaky/steady keyed on `player.<flag>`).
- **Hit:** `values.shot_mod` (`rules.json`) reads `player.shot_mod`; `values.melee_mod` reads only `val.sick` and range. Player crit = `run.natural == 20` at `combat.json` `shot_hit` (2 sites) and `swing_hit` (2 sites). Enemy crit (`enemy_attack` `run.harm`/`run.crit`) stays.
- **Damage to player:** only NE shared effect `hurt` (`rules.json` `effects.hurt`, params `n`, `sounded`) → `damage to: player, armor: ignore, hit {n, sounded}`. Callers: `enemy_attack` (`combat.json`, `{ "hurt": { "n": "run.harm", "sounded": 1 } }`), bleeding tick (`n 1, sounded 1`), traps/events (`{ "hurt": "run.harm" }` scalar → first param `n`, EF packs.md).
- **Bleed/sick:** `start_bleeding` (`rules.json` effects) guards `!player.bleeding`; status `bleeding` ticks in `on.after_action` with `run.skip_bleed` skip; status `sick` applied only at `events.json` tainted-water `wade` failure.
- **Precedents:** `kits.night.interactions` `antitoxin` (`uses: { select: "#antitoxin", each: false, consume: 1 }`), `heal` (`in: [room, standoff, combat]`); `kits.fighting` `flashbang` (boss DC 11) and `read_boss` (`once`, `turn: false`); cooler `take_stim` d6 gamble (`events.json`).
- **EF semantics relied on (EF docs + `src/Core/ExpeditionRun.cs`):** consume at press step 2; `turn: false` skips enemy turn and `after_action`; `once` = per room; status `turns` tick only at enemy-turn step 3, `rooms` tick on `NextRoom`, removed when either hits 0; re-applying resets length; status `stats` add to `player.STAT`; unset names read 0; hooks run kits → area → room → encounter → subject → subject's statuses (so player statuses get `after_action`, `room_enter`, player `turn_start`, `combat_end`); kit `turn_start` also fires per enemy (`self` = enemy); no status-expiry hook (G2); `damage` of 0 still fires `damaged`.
- **Tooling baseline (measured at plan time, EF `main` d3b8704 exported):** `lint` → `0 error(s), 31 warning(s)` (exit 0 without `--strict`; `--strict` fails on those pre-existing warnings); `run --digest --tally` (2000/row, ~2.5 min) → 57 rows, exit 0, `ef-sim night_expeditions: all checks passed`; `matched.py` at 2000 runs: gap +4.02 PASS; `rumour_keys.py` and `zoh_members.py` exit 0.
- **ef-sim facts:** finds the framework relative to its own binary (`bin/Release/net8.0` → 5 levels up), so it runs from any built EF copy; main table uses fixed column widths (`PackRun.cs`), so new kit/bot names cannot reflow rows 0–56; `item_tags` apply to kit items by id (green_injector in `random2` offers `antitoxin`).
- **`matched.py`:** every Annex row must be in `PAIRS`/`EXCLUDED`; Sump/Foundry rows may be appended unpaired. New rows therefore go in Sump and Foundry only.
- **Build hazard:** `NightExpeditions.csproj` `InstallMod` runs after every build and copies to `..\..\Mods\NightExpeditions\` relative to the project. No NE build is needed (no C# change) and none is run.

### Key Files

| File | Role | Change Summary |
|---|---|---|
| `ExpeditionFramework/consumables.json` | NEW: the feature's actions | item tags, 2 shared effects, kit `consumables` (9 actions + crash hooks) |
| `ExpeditionFramework/main.json` | include list, debug kit | include `consumables.json`; one of each item in `debug_kit` |
| `ExpeditionFramework/rules.json` | values, shared effects, statuses (README: rules.json owns statuses) | `player.hit_mod` in `shot_mod`/`melee_mod`; `hurt` gains `blow` + Numb/Alert; `start_bleeding` Clean guard; bleeding tick Immune skip; 11 new statuses |
| `ExpeditionFramework/combat.json` | fights | 4 player crit sites read `player.crit`; `enemy_attack` passes `blow: 1` |
| `ExpeditionFramework/events.json` | tainted water | `sick` skipped while Immune |
| `ExpeditionFramework/areas.json` | template | `kits` adds `consumables`; 10 HUD status parts |
| `Localization/en.csv`, `jp.csv`, `zh.csv` | text | ~51 new keys each, same block appended in all three |
| `sim.json` | sim | 2 kits, 2 bots, rows 57–59, 9 offered ids, 3 tally names |
| `docs/consumables.md` | NEW mechanics page | rules + numbers as shipped |
| `docs/README.md`, `README.md` | indexes, player text | doc row; README bullet, docs row, Files row |
| `docs/testing.md`, `docs/balance.md`, `docs/extending.md` | dev docs | rows 57–59 + tally; consumables balance; tags for other packs + where numbers live |
| `workshop/description.bbcode` | Workshop text | one bullet |

### Dependencies
- **Requires:** this plan committed on `feat/combat-consumables`; EF source checkout readable (read-only, `git archive` only); .NET 8 SDK; Python 3; Zoh Framework source beside NE (for `zoh_members.py`).
- **Blocks:** nothing. The EF gap plan (G1–G3) is independent; NE ships without it.

### Constraints
- Never touch EF: no edits, no build in the EF checkout, no worktree there. ef-sim is built from a `git archive` export in the scratch dir.
- No NE `dotnet build` (InstallMod would copy into a `Mods` folder). If a build is ever needed it must pass absolute `-p:GameManaged="<game>/Probably Stolen_Data/Managed/"` **and** `-p:InstallDir=<scratch>/ne-install/`.
- Stage files by explicit name; no `git add -A`/`.`; no relative refs (`HEAD~1`, `sha^`); commits end with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. No push, merge to master, version bump, install, publish. Leave `art-reference/`, `workshop/screenshots/` alone.
- Player-facing text (CSV lines, README, Workshop): current behaviour, plain words, no tags/stat names/"turns"/"status". No CSV entry wrapped in quotes (lint warns). jp/zh placeholders match en.
- No new mod capabilities, no reflection.
- Baseline rows/digests must not move: every rules/combat/events edit evaluates identically when all new stats read 0.

### Assumptions (verify early; each has a check)
- A1: Scalar `{ "hurt": "run.harm" }` binds the first param `n` — keep `n` first (EF packs.md). Checked by V1.
- A2: Kit `turn_start` fires per enemy and for the player; guard `self.#player` (EF run-flow.md; NE `damaged` hook uses `self.#player`). Checked by V6 (crashes > 0).
- A3: A player status's `on.after_action` fires after each turn-taking action — proven by the shipped `bleeding` tick, which uses the same hook (Mending relies on it).
- A4: `clear_status` of an absent status is a no-op (NE `combat_start` clears `cover` unconditionally).
- A5: The only player-damage path is `hurt`: `grep -n '"to": "player"' ExpeditionFramework/*.json | grep damage` → only the `hurt` line. Re-run in Step 2.
- A6: `intent` without `who` in a `targets: "focus"` action hits the focused enemy (`target`), as in `flashbang`.

### Impact Analysis
- **Direct:** files above.
- **Adjacent:** every NE fight (hit/crit/hurt formulas) — neutral at 0; HUD row 3 length; `#tool` kit line now lists carried drugs.
- **Downstream:** other packs gain tags to opt their own items in (`stimulant` … `regen_injector`); packs patching `values.shot_mod`/`melee_mod` or `effects.hurt` lose `hit_mod`/Numb/Alert unless they keep them (note in `docs/extending.md`).

---

## Implementation

### Overview
1. Bootstrap pinned ef-sim + capture baseline. 2. Digest-neutral shared edits + the statuses + their en text (prove byte-identical). 3. `consumables.json` + wiring + remaining en text (prove byte-identical; no row carries the items yet). 4. jp/zh (prove lint parity). 5. Sim kits/bots/rows. 6. Balance at 4000 + tuning. 7. Docs and player text. One commit per step.

Placeholders used in commands (bash, Git Bash): `<wt>` execution worktree root | `<ef>` EF source checkout (sibling `ExpeditionFramework` of the NE main checkout) | `<zf>` Zoh Framework source (sibling `ZohFramework`) | `<s>` session scratch dir | `<pin>` = `<s>/ef-pin` | `<sim>` = `<pin>/tools/EfSim/bin/Release/net8.0/ef-sim.exe` | `<br>` the execution branch (`projex/2611270222-combat-consumables`) | `<game>` the game install root (parent of `Modding`). In markdown table cells, `\|` stands for a plain `|` in the expression or command.

---

### Step 1: Bootstrap pinned ef-sim and capture baseline

**Objective:** a fixed EF build to test against, isolated from the EF orchestrator, plus reference outputs of the untouched pack.
**Confidence:** High
**Depends on:** None
**Do-Projex:** Encouraged

**Files:** none in repo (scratch only).

**Changes:**
```bash
git -C <ef> rev-parse main                     # record SHA in the execution log (plan time: d3b8704)
rm -rf <pin> && mkdir -p <pin>
git -C <ef> archive --format=tar <sha> | tar -xf - -C <pin>
dotnet build -c Release <pin>/tools/EfSim
<sim> lint <wt> > <s>/base-lint.txt                       # exit 0, last line: lint night_expeditions: 0 error(s), 31 warning(s)
<sim> run <wt> --digest --tally > <s>/base-2000.txt       # exit 0; ~2.5 min; may need a long timeout
(cd <wt> && python tools/rumour_keys.py) > <s>/base-rk.txt
(cd <wt> && python tools/zoh_members.py <zf>) > <s>/base-zm.txt
ls -la --time-style=full-iso "<game>/Mods/NightExpeditions" > <s>/base-mods.txt   # for V12
```
Use the same `<sim>` for every later run; never rebuild it mid-execution.

**Rationale:** ef-sim locates the framework relative to its binary, so an archived copy is a faithful, frozen EF; building in the EF checkout would race the other orchestrator.
**Verification:** V0.
**If this fails:** archive/build failure → check SDK/SHA; nothing in any repo changed.

---

### Step 2: Digest-neutral shared edits and the new statuses

**Objective:** the hooks and statuses the drugs need, inside NE's own rules, with zero effect while no drug is active.
**Confidence:** High
**Depends on:** Step 1
**Verify-Projex:** Encouraged

**Files:** `ExpeditionFramework/rules.json`, `ExpeditionFramework/combat.json`, `ExpeditionFramework/events.json`, `Localization/en.csv`

**Changes:**

`rules.json` `values`:
```jsonc
// Before
"shot_mod": "(item.accuracy - 30) / 8 + (item.recoil - 40) / 20 + run.aim + player.shot_mod + val.sick - (val.heavy_gun && !run.close ? 1 : 0)",
"melee_mod": "val.sick - (!run.close || run.rushing ? 2 : 0)",
// After: player.hit_mod is a drug's to-hit, for shots and swings alike (0 without one)
"shot_mod": "(item.accuracy - 30) / 8 + (item.recoil - 40) / 20 + run.aim + player.shot_mod + player.hit_mod + val.sick - (val.heavy_gun && !run.close ? 1 : 0)",
"melee_mod": "val.sick + player.hit_mod - (!run.close || run.rushing ? 2 : 0)",
```

`rules.json` `effects.hurt` — keep `n` first (scalar callers bind it). Extend the comment above it: `blow` marks an enemy's blow (only those are dulled by painkillers); the knockout save sits here because NE's `hurt` is the only way NE damages the player and EF data cannot stop a knockout.
```jsonc
// Before
"hurt": { "params": { "n": 1, "sounded": 0 }, "do": [ { "damage": { "to": "player", "amount": "arg.n", "armor": "ignore", "hit": { "n": "arg.n", "sounded": "arg.sounded" } } } ] },
// After
"hurt": { "params": { "n": 1, "sounded": 0, "blow": 0 }, "do": [
  { "set": { "var": "run.hurt_n", "value": "arg.blow && player.numb > 0 ? max(1, arg.n - player.numb) : arg.n" } },
  { "if": { "when": "run.hurt_n < arg.n", "then": [ { "say": { "text": "ne_numb_soak", "args": ["run.hurt_n"], "tone": "good" } } ] } },
  { "if": { "when": "player.alert && run.hurt_n >= player.hp", "then": [
    { "set": { "var": "run.hurt_n", "value": "player.hp - 1" } },
    { "add": { "var": "run.ko_saves", "value": 1 } },
    { "clear_status": { "to": "player", "id": "alert" } },
    { "say": { "text": "ne_alert_save", "tone": "good" } }
  ] } },
  { "damage": { "to": "player", "amount": "run.hurt_n", "armor": "ignore", "hit": { "n": "run.hurt_n", "sounded": "arg.sounded" } } }
] },
```
`run.hurt_n` is read only before the damage's hooks run, so nested damage cannot see it. `run.ko_saves` is read only by ef-sim's tally (same pattern as `run.bays_found`; say so in the comment).

`rules.json` `effects.start_bleeding`:
```jsonc
"start_bleeding": [
  { "if": { "when": "!player.bleeding && player.clean", "then": [ { "say": { "text": "ne_clean_no_bleed", "tone": "good" } } ] } },
  { "if": { "when": "!player.bleeding && !player.clean", "then": [
    { "status": { "to": "player", "id": "bleeding" } },
    { "say": { "text": "ne_bleeding_start", "tone": "bad" } }
  ] } }
],
```

`rules.json` `statuses.bleeding.on.after_action` — Immune skips every other tick:
```jsonc
{ "cond": [
  { "when": "run.skip_bleed", "do": [ { "set": { "var": "run.skip_bleed", "value": 0 } } ] },
  { "when": "player.immune && !run.bleed_rest", "do": [ { "set": { "var": "run.bleed_rest", "value": 1 } } ] },
  { "do": [
    { "set": { "var": "run.bleed_rest", "value": 0 } },
    { "say": { "text": "ne_bleeding_tick", "tone": "bad" } },
    { "hurt": { "n": 1, "sounded": 1 } }
  ] }
] }
```

`rules.json` `statuses` — append (comment: drug statuses, actions in `consumables.json`; fight effects carry `rooms` too because EF keeps a turns-only status into the next fight):
```jsonc
"wired":    { "name": "ne_status_wired",    "turns": 3, "rooms": 2, "stats": { "hit_mod": 1, "search_mod": 1, "wired": 1 } },
"numb":     { "name": "ne_status_numb",     "turns": 4, "rooms": 1, "stats": { "numb": 2, "hit_mod": -1 } },
"high":     { "name": "ne_status_high",     "turns": 3, "rooms": 1, "stats": { "hit_mod": 2, "defense": 1, "high": 1 } },
"bad_trip": { "name": "ne_status_bad_trip", "turns": 3, "rooms": 1, "stats": { "hit_mod": -2, "defense": -2, "bad_trip": 1 } },
"surge":    { "name": "ne_status_surge",    "turns": 3, "rooms": 1, "stats": { "hit_mod": 3, "crit": 2, "defense": 1, "surge": 1 } },
"crash":    { "name": "ne_status_crash",    "turns": 4, "rooms": 2, "stats": { "hit_mod": -2, "defense": -1, "search_mod": -2, "crash": 1 } },
"alert":    { "name": "ne_status_alert",    "rooms": 1, "stats": { "alert": 1 } },
"clean":    { "name": "ne_status_clean",    "rooms": 3, "stats": { "clean": 1 } },
"immune":   { "name": "ne_status_immune",   "stats": { "immune": 1 } },
"mending":  { "name": "ne_status_mending",  "rooms": 2, "stats": { "search_mod": -1, "mending": 1 },
  // A fixed number of heals (run.mend_left, set by the injection) rather than turns: turns count only in fights, and
  // a room-only limit would heal once per search for as long as the rooms last.
  "on": { "after_action": [
    { "if": { "when": "run.mend_left > 0 && player.hp < player.max_hp", "then": [
      { "heal": { "amount": 1 } },
      { "add": { "var": "run.mend_left", "value": -1 } },
      { "say": { "text": "ne_dose_mending_tick", "tone": "good" } }
    ] } },
    { "if": { "when": "run.mend_left <= 0", "then": [
      { "clear_status": { "to": "player", "id": "mending" } },
      { "say": { "text": "ne_dose_mending_done", "tone": "dim" } }
    ] } }
  ] } },
"choking":  { "name": "ne_status_choking",  "turns": 3, "stats": { "attack": -3, "choking": 1 } }
```
(`choking` sits on an enemy: `enemy_attack`'s roll reads `self.attack`, statuses included; it ticks after that enemy acts.)

`combat.json`: the four player crit tests — `shot_hit` (dmg double + crit line) and `swing_hit` (dmg expression + crit line) — `run.natural == 20` → `run.natural + player.crit >= 20`. `enemy_attack`'s two `run.natural == 20` stay. `enemy_attack` success: `{ "hurt": { "n": "run.harm", "sounded": 1 } }` → `{ "hurt": { "n": "run.harm", "sounded": 1, "blow": 1 } }`.

`events.json` tainted `wade` failure:
```jsonc
// Before
{ "if": { "when": "player.hp > 0", "then": [
  { "status": { "to": "player", "id": "sick" } },
  { "say": { "text": "ne_event_tainted_sick", "tone": "bad" } }
] } }
// After
{ "if": { "when": "player.hp > 0", "then": [ { "cond": [
  { "when": "player.immune", "do": [ { "say": { "text": "ne_immune_no_sick", "tone": "good" } } ] },
  { "do": [
    { "status": { "to": "player", "id": "sick" } },
    { "say": { "text": "ne_event_tainted_sick", "tone": "bad" } }
  ] }
] } ] } }
```

`en.csv`: append the block header `# Combat consumables` and the Step-2 keys from the text table (Step 3): the 11 `ne_status_*` names, `ne_numb_soak`, `ne_alert_save`, `ne_clean_no_bleed`, `ne_immune_no_sick`, `ne_dose_mending_tick`, `ne_dose_mending_done`.

**Rationale:** each edit reduces to the old expression/effect when `hit_mod`, `crit`, `numb`, `alert`, `clean`, `immune` read 0, and none draws dice, so a byte-identical run proves neutrality. `run.natural + player.crit >= 20` avoids relying on `-`/`>=` precedence. Numb dulls enemy blows only (`blow`), never bleeding or traps. Statuses join the existing ones in `rules.json` (README: it owns statuses) and are unreferenced by any action until Step 3.
**Verification:** V1 (byte-identical run), V1b (lint 0 errors), V14, V15.
**If this fails:** a V1 diff → the first differing `digest runs[i]` names a row; re-read the edit it exercises, `git -C <wt> checkout -- <file>`, redo.

---

### Step 3: `consumables.json`, wiring, English text

**Objective:** the nine actions, crash scheduling, HUD lines, debug kit; still inert in every existing sim row (no row carries the items).
**Confidence:** Medium (new content; numbers tuned in Step 6)
**Depends on:** Step 2
**Verify-Projex:** Encouraged

**Files:** `ExpeditionFramework/consumables.json` (new), `ExpeditionFramework/main.json`, `ExpeditionFramework/areas.json`, `Localization/en.csv`

**Changes:**

`main.json`: `"include": [..., "areas.json", "consumables.json"]`; append to `debug_kit`: `"caffeine_pill", "smelling_salt", "fanta_pill", "dream_dust", "nightmare_dust", "pure_white_injector", "black_injector", "large_purple_injector", "pink_injector"`.

`areas.json` template `night_area`: `"kits": ["night", "fighting", "consumables"]`. In `hud.rows` status row (the one ending `player.steady`) append:
```jsonc
{ "when": "player.wired", "text": "ne_status_wired", "tone": "good" },
{ "when": "player.surge", "text": "ne_status_surge", "tone": "good" },
{ "when": "player.crash", "text": "ne_status_crash", "tone": "bad" },
{ "when": "player.numb", "text": "ne_status_numb", "tone": "good" },
{ "when": "player.high", "text": "ne_status_high", "tone": "good" },
{ "when": "player.bad_trip", "text": "ne_status_bad_trip", "tone": "bad" },
{ "when": "player.alert", "text": "ne_status_alert", "tone": "good" },
{ "when": "player.clean", "text": "ne_status_clean", "tone": "good" },
{ "when": "player.immune", "text": "ne_status_immune", "tone": "good" },
{ "when": "player.mending", "text": "ne_status_mending", "tone": "good" }
```

`consumables.json` (new; header comment in the house style: "Drugs and injectors brought from the shop: what each does on a night. Their statuses are in rules.json."). Comments must follow Source Hygiene (no projex ids; rationale names the rejected alternative):
```jsonc
{
  // One tag per kind of dose, so another pack can opt its own item in. All are #tool so the HUD's kit line lists them;
  // none is #medicine, which would put them on the heal button.
  "item_tags": {
    "stimulant": ["caffeine_pill"],
    "smelling_salts": ["smelling_salt"],
    "painkiller": ["fanta_pill"],
    "dream_dust": ["dream_dust"],
    "nightmare_dust": ["nightmare_dust"],
    "adrenal": ["pure_white_injector"],
    "cleanser": ["black_injector"],
    "immune_booster": ["large_purple_injector"],
    "regen_injector": ["pink_injector"],
    "tool": ["caffeine_pill", "smelling_salt", "fanta_pill", "dream_dust", "nightmare_dust", "pure_white_injector",
             "black_injector", "large_purple_injector", "pink_injector"]
  },

  "effects": {
    // The white stim's crash is due once its surge is gone. A status has no hook for running out, so the kit checks at
    // every point a surge can end: the player's new turn (turns ran out), a fight's end, and a new room (rooms ran out).
    "crash_check": [ { "if": { "when": "run.crash_due && !player.surge", "then": [
      { "set": { "var": "run.crash_due", "value": 0 } },
      { "cond": [
        { "when": "player.clean", "do": [ { "say": { "text": "ne_dose_crash_clean", "tone": "good" } } ] },
        { "do": [
          { "status": { "to": "player", "id": "crash" } },
          { "add": { "var": "run.crashes", "value": 1 } },
          { "say": { "text": "ne_dose_crash", "tone": "bad" } }
        ] }
      ] }
    ] } } ],
    "dose_bad_trip": [ { "cond": [
      { "when": "player.clean", "do": [ { "say": { "text": "ne_dose_bad_trip_clean", "tone": "good" } } ] },
      { "do": [ { "status": { "to": "player", "id": "bad_trip" } }, { "say": { "text": "ne_dose_bad_trip", "tone": "bad" } } ] }
    ] } ]
  },

  "kits": {
    "consumables": {
      "interactions": [ /* the nine actions, table below */ ],
      "on": {
        "turn_start": [ { "if": { "when": "self.#player", "then": [ { "crash_check": {} } ] } } ],
        "room_enter": [ { "crash_check": {} } ],
        "combat_end": [ { "crash_check": {} } ]
      }
    }
  }
}
```
(`run.crashes` is read only by ef-sim's tally; comment it.)

**The nine actions.** Every one: `"group": "supplies"` (nightmare: `"tactics"`), `"uses": { "select": "#TAG", "each": false, "consume": 1 }`, `"label": "ne_action_ID"`, `"info": [ { "icon": "item" }, { "text": "ne_action_ID_info", "args": [...] } ]`. `ROOMS` = `"in": ["room", "standoff", "combat"]`.

| id | tag | in / turn | when | do (in order) | info args |
|---|---|---|---|---|---|
| `take_stimulant` | stimulant | ROOMS, `"turn": false` | `!player.wired` | status `wired`; say `ne_dose_stimulant` [item.name] good | item.name, item.count |
| `take_painkiller` | painkiller | ROOMS, `turn: false` | `!player.numb` | status `numb`; say `ne_dose_painkiller` [item.name] good | item.name, item.count |
| `snort_dream` | dream_dust | ROOMS, `turn: false`, `"once": true` | `!player.high && !player.bad_trip` | `roll` d6 → `cond`: nat 1 `dose_bad_trip` · nat 2 say `ne_dose_dream_nothing` · nat ≤ 4 `heal 1d4` + say `ne_dose_dream_calm` [run.healed] good · else status `high` + say `ne_dose_dream_high` good | item.name, item.count |
| `inject_adrenal` | adrenal | ROOMS, `turn: false` | `!player.surge && !player.crash && !run.crash_due` | clear_status `numb`, `high`, `bad_trip`; status `surge`; set `run.crash_due` 1; add `run.surges` 1 (tally only); say `ne_dose_adrenal` [item.name] good | item.name |
| `crack_salts` | smelling_salts | `"in": "combat"`, `turn: false` | `!run.salts_used` | set `run.salts_used` 1; status `alert`; clear_status `shaky`, `crash`, `bad_trip`; say `ne_dose_salts` [item.name] good | item.name |
| `throw_nightmare` | nightmare_dust | `"in": "combat"`, `"targets": "focus"`, `"where": "target.#human \|\| target.#animal"` (machines don't breathe), takes the turn | — | `check` `die 20, dc "target.#boss ? 11 : 6", fail_at 3` · success: status `choking` to target; `{ "intent": { "id": "staggered" } }`; say `ne_dose_nightmare_hit` [target.name] good · failure: `cond` nat ≤ 3 → say `ne_dose_nightmare_blowback` bad + `dose_bad_trip`; else `fail_cue` + say `ne_dose_nightmare_miss` [target.name] | item.name, target.name |
| `inject_cleanser` | cleanser | ROOMS, takes the turn | `player.bleeding \|\| player.sick \|\| player.shaky \|\| player.crash \|\| player.numb \|\| player.bad_trip \|\| player.hp < player.max_hp` | clear_status `bleeding`, `sick`, `shaky`, `crash`, `numb`, `bad_trip`; `heal 2d6`; status `clean`; say `ne_dose_cleanser` [item.name, run.healed] good | item.name |
| `inject_immune` | immune_booster | ROOMS, takes the turn | `!player.immune` | clear_status `sick`; `heal 1d4`; status `immune`; say `ne_dose_immune` [item.name, run.healed] good | item.name |
| `inject_regen` | regen_injector | ROOMS, takes the turn | `!player.mending` | `heal 1d4`; set `run.mend_left` 6; status `mending`; say `ne_dose_regen` [item.name, run.healed] good | item.name |

Design notes to carry into comments where non-obvious: self-buffs are free (a +1 to +3 for 3 turns is worth far less than a turn plus an enemy round), heals/cleanses cost the turn like `heal`; re-dose guards stop stacking; salts are once a night (a cheap guaranteed 1-hp save each fight would make knockouts trivial); the white stim clears other drugs (in the game it is an antidote) and pays for its free surge with the crash; every Immunivax counts as genuine (the framework cannot read a counterfeit or expired copy).

**Text (en).** Append under `# Combat consumables` (Step-2 keys already there). No quotes around any entry. Wording may be polished but must keep the meaning, the placeholders and the plain-words rule.

| Key | en |
|---|---|
| `ne_status_wired` / `_numb` / `_high` / `_bad_trip` / `_surge` / `_crash` / `_alert` / `_clean` / `_immune` / `_mending` / `_choking` (Step 2) | WIRED / NUMB / HIGH / BAD TRIP / SURGING / CRASHING / ALERT / CLEAN / IMMUNE / MENDING / CHOKING |
| `ne_numb_soak` (Step 2) | The pills swallow most of it. Only {0} gets through. |
| `ne_alert_save` (Step 2) | Your knees go, and the sting of the salts drags you back up. |
| `ne_clean_no_bleed` (Step 2) | The wound closes before it can start to bleed. |
| `ne_immune_no_sick` (Step 2) | Your stomach turns once and settles. Whatever was in the water, your blood wants none of it. |
| `ne_dose_mending_tick` (Step 2) | The mender works at you. You recover 1 health. |
| `ne_dose_mending_done` (Step 2) | The mender's warmth fades. |
| `ne_action_take_stimulant` / `_info` | Pop a pill to stay sharp / {0} (x{1}): a steadier hand and sharper eyes for a while. Takes no time |
| `ne_action_take_painkiller` / `_info` | Dull the pain / {0} (x{1}): blows land softer for a while, but your aim drifts. Takes no time |
| `ne_action_snort_dream` / `_info` | Take a bump / {0} (x{1}): it might lift you, settle you, or turn on you. Takes no time |
| `ne_action_inject_adrenal` / `_info` | Jab the white stim / {0}: a hard rush now and a crash after. Washes out other drugs. Takes no time |
| `ne_action_crack_salts` / `_info` | Crack the smelling salts / {0}: the next blow that would drop you leaves you standing. Once a night |
| `ne_action_throw_nightmare` / `_info` | Throw the dust / {0} in {1}'s face: they choke and fight badly. A bad throw blows back |
| `ne_action_inject_cleanser` / `_info` | Flush it all out / {0}: stops bleeding, clears sickness and drugs, heals, and keeps you clean for a few rooms |
| `ne_action_inject_immune` / `_info` | Boost your blood / {0}: cures sickness; for the rest of the night you can't get sick and bleed slower |
| `ne_action_inject_regen` / `_info` | Inject the mender / {0}: heals a little now and a little more as you go |
| `ne_dose_stimulant` | You dry-swallow {0}. The room sharpens at the edges. |
| `ne_dose_painkiller` | You swallow {0}. Everything goes soft and far away. |
| `ne_dose_dream_nothing` | A sting behind the eyes, then nothing. |
| `ne_dose_dream_calm` | A slow warmth spreads out from your chest. You recover {0} health. |
| `ne_dose_dream_high` | The fear lifts clean off you. Everything moves a little slower than you do. |
| `ne_dose_bad_trip` | The dust turns on you. The floor tilts and keeps tilting. |
| `ne_dose_bad_trip_clean` | Your blood is too clean for it to take hold. |
| `ne_dose_adrenal` | You jab {0} into your neck. Your heart kicks like a door coming in. |
| `ne_dose_crash` | The rush drains out all at once and leaves you hollow. |
| `ne_dose_crash_clean` | The rush fades, and whatever cleaned you out catches you on the way down. |
| `ne_dose_salts` | You crack {0} under your nose. Ammonia slaps the fog out of your head. |
| `ne_dose_nightmare_hit` | The black cloud takes {0} full in the face. They double over, choking. |
| `ne_dose_nightmare_miss` | The cloud drifts wide of {0}. |
| `ne_dose_nightmare_blowback` | The draft turns. You get a lungful of your own dust. |
| `ne_dose_cleanser` | You push {0} in slow. Everything in your blood that shouldn't be there goes quiet. You recover {1} health. |
| `ne_dose_immune` | You empty {0} into your arm. A chill, then a deep steady heat. You recover {1} health. |
| `ne_dose_regen` | You inject {0}. A pins-and-needles warmth starts knitting you back together. You recover {1} health. |

**Rationale:** one file owns the actions (NE: "each file owns one concern"); a separate kit keeps the night kit untouched and is one entry in the template. No row carries these items yet, so no new button is ever offered and the run stays byte-identical.
**Verification:** V1, V1b, V16.
**If this fails:** lint ERROR → fix the named path; a V1 diff → something offered or logged without the items (check `when`/`uses` on the named row's scene).

---

### Step 4: Japanese and Chinese text

**Objective:** every new key in `jp.csv` and `zh.csv`, at the same position as in `en.csv` (the three files are line-aligned; keep them so).
**Confidence:** High
**Depends on:** Step 3
**Do-Projex:** Encouraged

**Files:** `Localization/jp.csv`, `Localization/zh.csv`

**Changes:** append the same `# Combat consumables` block, same keys, same order, same `{n}` placeholders, translated in each file's existing register (see neighbouring lines such as `ne_action_antitoxin_info`, `ne_status_steady`). HUD names short (≤ 6 CJK chars). No quotes around entries.
**Rationale:** lint warns for any key missing from a locale or with placeholders differing from en; parity with the baseline lint proves completeness.
**Verification:** V2, V17.
**If this fails:** the lint diff names each key.

---

### Step 5: Sim kits, bots and rows

**Objective:** exercise every action and the crash/save paths in ef-sim, appended after row 56 so baseline rows stay put.
**Confidence:** Medium (bot rules may need tuning to fire)
**Depends on:** Step 4

**Files:** `sim.json`

**Changes:**
- `kits`: `hm-dose` = `handmade`'s four items + DOSES; `smg-dose` = `smg-5med`'s four items + DOSES, where DOSES = `{ "id": "caffeine_pill", "count": 2 }, { "id": "smelling_salt" }, { "id": "fanta_pill" }, { "id": "dream_dust", "count": 2 }, { "id": "nightmare_dust" }, { "id": "pure_white_injector" }, { "id": "black_injector" }, { "id": "large_purple_injector" }, { "id": "pink_injector", "count": 2 }` (no tags/props: `item_tags` supply them).
- `bots`: `doser` = DRUG rules 0–6 followed by a copy of `careful`; `doser_p` = DRUG rules 0–6 followed by a copy of `greedy`. DRUG:
```jsonc
{ "when": "val.scene.combat && player.hp * 100 <= player.max_hp * 40", "pick": ["crack_salts"] },
{ "when": "player.bleeding > 0 && player.hp * 10 <= player.max_hp * 6", "pick": ["inject_cleanser"] },
{ "when": "player.bleeding > 0", "pick": ["inject_immune"] },
{ "when": "player.hp * 100 <= player.max_hp * 60", "pick": ["inject_regen"] },
{ "when": "val.scene.combat && (run.boss_fight > 0 || player.hp * 2 <= player.max_hp)", "pick": ["inject_adrenal"] },
{ "when": "val.scene.combat && count_enemies() >= 2", "pick": ["throw_nightmare"] },
{ "when": "val.scene.combat", "pick": ["take_stimulant", "take_painkiller", "snort_dream"] }
```
- `runs` append (index: twin): `{ "area": "ne_sump", "kit": "hm-dose", "bot": "doser", "runs": 2000, "seed": 999 }` (57: twin 3) | `{ "area": "ne_foundry", "kit": "smg-dose", "bot": "doser", "runs": 2000, "seed": 1092 }` (58: twin 8) | `{ "area": "ne_foundry", "kit": "smg-dose", "bot": "doser_p", "runs": 2000, "seed": 1091 }` (59: twin 18). Same seed as the twin for paired comparison. No Annex row (`matched.py` would need a pair).
- `expect.offered` append: `"take_stimulant", "take_painkiller", "snort_dream", "inject_adrenal", "crack_salts", "throw_nightmare", "inject_cleanser", "inject_immune", "inject_regen"`.
- `tally` append: `"surges", "crashes", "ko_saves"`.

**Rationale:** paired seeds isolate the drugs' effect; DRUG rules first so each fires; bots copy the existing ones so the only difference from the twin is the drugs.
**Verification:** V3, V4, V5, V6, V13.
**If this fails:** a `bots.doser[i] never picked` WARN → loosen that rule's `when` (bot only, not pack data); tally invariant fails → crash or save wiring bug, back to Step 3.

---

### Step 6: Balance at 4000 runs and tuning

**Objective:** the drugs help without trivialising knockouts; record numbers.
**Confidence:** Medium
**Depends on:** Step 5

**Files:** `ExpeditionFramework/rules.json` / `consumables.json` (only if tuning), `docs/balance.md`

**Changes:** run V7. If a band fails, tune pack numbers only, within: Surge hit 2–3 | High hit 1–2 | Numb 1–2 | Mending heals 4–6 | cleanser heal 1d6–2d6 | Wired hit 1, search 0–1 | Choking attack −2…−3. Too strong → lower first the effect the bot uses most (Surge, then Numb, then Mending); too weak → raise Wired/High. Re-run V1-equivalent (V4) after any tuning. Max three tuning rounds; still failing → record in the log and escalate with the numbers (do not loosen the band). Then add to `docs/balance.md` a "Combat consumables" section: the three doser rows vs twins (careful/pushing KO and clear at 4000), the kit (DOSES), and one line that baseline rows do not carry drugs.
**Verification:** V7, V8.
**If this fails:** see escalation above.

---

### Step 7: Docs and player text

**Objective:** document the shipped behaviour for modders and players.
**Confidence:** High
**Depends on:** Step 6 (final numbers)
**Do-Projex:** Encouraged

**Files:** `docs/consumables.md` (new), `docs/README.md`, `docs/testing.md`, `docs/extending.md`, `README.md`, `workshop/description.bbcode`

**Changes:**
- `docs/consumables.md` (spoiler mechanics page, house style of `docs/melee.md`; `[All docs](README.md)` link): per item — game id, tag, where usable, time cost, exact effect and duration (turns/rooms), guards (re-dose, once a room, once a night), interactions (Clean blocks bleeding/crash/bad trip; white stim clears painkiller/dust; salts clear shaky/crash/bad trip; Immune halves bleeding ticks and blocks sickness), the hit/crit/knockout-save rules, "every Immunivax counts as genuine", bandages/salve are medicine (heal button), and that NE adds no new place to find these items.
- `docs/README.md` mechanics table + `README.md` "Documentation" table: row `[Drugs and injectors](docs/consumables.md)` — "What each drug and injector does on a night, and how long it lasts".
- `README.md` Files table: row `ExpeditionFramework/consumables.json` — "Drugs and injectors: what each does when used on a night" (the rules.json row already says it holds statuses; leave it). "What makes a night" gets one bullet, e.g. **Drugs help, at a price.** Pills, dust and injectors from your shop work down there: a sharper eye, a dulled blow, a gamble, a second wind, a flush. Most wear off, the white stim crashes hard, and smelling salts only pull you up once a night.
- `workshop/description.bbcode`: one `[*]` bullet in "What makes a night" with the same plain content (no version change).
- `docs/testing.md`: row `57–59` (seeds 999, 1092, 1091; doser bots; twins 3/8/18; what they check); tally list "five" → eight names with the three new ones explained (read only by tally).
- `docs/extending.md`: section "Making another pack's drug work" listing the nine tags and what each does; "Where the numbers live" rows: drug statuses `statuses.NAME` (`rules.json`), the drug actions `kits.consumables` (`consumables.json`); a note that patching `values.shot_mod`, `values.melee_mod` or `effects.hurt` must keep `player.hit_mod` / `blow` / Numb / Alert.
**Verification:** V9, V10, V11, V12, J1, J2.
**If this fails:** text only; fix in place.

---
## Verification Plan

> Per-step checks above; this suite proves the whole. Commands are bash (Git Bash), run with cwd `<wt>` unless shown. ef-sim runs take ~2.5 min (2000/row) and ~5 min (4000/row): give them a long timeout.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|---|---|---|---|---|
| V0 | Step 1 | `tail -1 <s>/base-lint.txt; grep -c '^digest runs\[' <s>/base-2000.txt; test -s <s>/base-mods.txt; echo $?` | `lint night_expeditions: 0 error(s), 31 warning(s)`; `57`; `0` | wrong pin/capture; baseline already broken |
| V1 | SC2, Steps 2–3 | `<sim> run <wt> --digest --tally > <s>/step.txt; echo $?; diff <s>/base-2000.txt <s>/step.txt` | `0`; diff exit 0 (no output) | a non-neutral edit; a button offered or line logged without the items |
| V1b | Steps 2–3 | `<sim> lint <wt> \| grep -c '^ERROR'` | `0` | bad ref, missing en key, schema error |
| V2 | SC3, Step 4+ | `<sim> lint <wt> > <s>/lint-after.txt; diff <s>/base-lint.txt <s>/lint-after.txt` | diff exit 0 | missing jp/zh key, placeholder mismatch, quoted entry |
| V3 | SC1, Step 5 | `<sim> run <wt> --digest --tally > <s>/s5.txt; echo $?; grep -c '^ef-sim night_expeditions: all checks passed$' <s>/s5.txt` | `0`; `1` | an action never offered; text missing in play; stuck run; bot with no pick |
| V4 | SC2, Step 5+ | `python tools/matched.py sim.json <s>/s5.txt <s>/base-2000.txt <s>/base-2000.txt; echo $?` | prints `existing table rows identical: 57/57` and `existing digest lines identical: 57/57`, gate `PASS`; exit `0` | baseline rows moved; Annex/Foundry gate broken |
| V5 | SC4 | `grep -cE 'bots\.doser(_p)?\[[0-6]\] never picked' <s>/s5.txt` | `0` | an action never actually used by its bot |
| V6 | SC4 | `python -c "import sys;o=open(sys.argv[1],encoding='utf-8').read().splitlines();h=o.index('tally: mean of run.NAME at run end');n=o[h+1].split()[5:];T={int(l.split()[0][5:-1]):dict(zip(n,map(float,l.split()[-len(n):]))) for l in o[h+2:] if l.startswith('runs[')};R=(57,58,59);print({r:T[r] for r in R});ok=all(T[r]['surges']>0 and 0<T[r]['crashes']<=T[r]['surges'] and T[r]['ko_saves']<=1 for r in R) and all(T[r]['ko_saves']>0 for r in (58,59));sys.exit(0 if ok else 1)" <s>/s5.txt` | exit `0` | crash never fires or fires twice; knockout save dead or repeatable |
| V7 | SC5, Step 6 | `<sim> run <wt> --runs 4000 --digest --tally > <s>/r4000.txt; python -c "import sys;L=[l.split() for l in open(sys.argv[1],encoding='utf-8') if l.startswith('ne_')];ko=lambda i:float(L[i][-2].rstrip('%'));P=((57,3),(58,8),(59,18));print([(n,ko(n),t,ko(t)) for n,t in P]);sys.exit(0 if all(0.40*ko(t)<=ko(n)<=0.95*ko(t) for n,t in P) else 1)" <s>/r4000.txt; python tools/matched.py sim.json <s>/r4000.txt` | band exit `0`; matched exit `0` (gate PASS) | drugs useless or trivialising; Foundry/Annex gap broken |
| V8 | SC2–4 final | V2, V3, V4, V5, V6 re-run on the final tree (after any tuning and docs) | as above | tuning or late edit regressed |
| V9 | SC6 | `python tools/rumour_keys.py > <s>/rk.txt; diff <s>/base-rk.txt <s>/rk.txt; python tools/zoh_members.py <zf> > <s>/zm.txt; diff <s>/base-zm.txt <s>/zm.txt` | both diffs exit 0 | CSV edit broke rumour lines; accidental src change |
| V10 | SC7 | `git diff feat/combat-consumables <br> -- Localization/en.csv README.md workshop/description.bbcode \| grep -E '^\+[^+]' \| sed 's/^+ne_[a-z0-9_]*,/+/' \| grep -nEi '#[a-z]\|[a-z]_[a-z]\|\bstat(us\|s\|uses)?\b\|\btags?\b\|\bbuff\|\bDC\b\|hit_mod'` | no output (grep exit 1) | modder jargon in player text |
| V11 | SC8 | `git diff --name-only feat/combat-consumables <br> -- . ':(exclude).projex' \| sort` | exactly the 17 Key Files (`ExpeditionFramework/{consumables,main,rules,combat,events,areas}.json`, `Localization/{en,jp,zh}.csv`, `sim.json`, `docs/{consumables,README,testing,balance,extending}.md`, `README.md`, `workshop/description.bbcode`) | stray or missing file |
| V12 | SC8 | `git -C <ef> status --porcelain; test ! -e <wt>/../../Mods; echo $?; ls -la --time-style=full-iso "<game>/Mods/NightExpeditions" > <s>/mods.txt; diff <s>/base-mods.txt <s>/mods.txt` | empty; `0`; diff exit 0 | EF touched; a build installed somewhere |
| V13 | SC1 | `python -c "import json;o=json.load(open('sim.json',encoding='utf-8'))['expect']['offered'];ids='take_stimulant take_painkiller snort_dream inject_adrenal crack_salts throw_nightmare inject_cleanser inject_immune inject_regen'.split();print(sum(i in o for i in ids))"` | `9` | an id left out of offered |
| V14 | Step 2 | `grep -c 'run.natural + player.crit >= 20' ExpeditionFramework/combat.json; grep -c 'run.natural == 20' ExpeditionFramework/combat.json; grep -c '"blow": 1' ExpeditionFramework/combat.json; grep -c 'player.hit_mod' ExpeditionFramework/rules.json` | `4`; `2`; `1`; `2` | a crit site missed; enemy crit changed; blow not passed; hit_mod not wired |
| V15 | Step 2, A5 | `grep -n '"damage"' ExpeditionFramework/*.json \| grep -c '"to": "player"'` | `1` (the `hurt` line) | a player-damage path bypassing Numb/Alert |
| V16 | Step 3 | `grep -c '"consumables.json"' ExpeditionFramework/main.json; grep -c '"kits": \["night", "fighting", "consumables"\]' ExpeditionFramework/areas.json; grep -c 'ne_status_mending' ExpeditionFramework/areas.json` | `1`; `1`; `1` | file not loaded; kit not on areas; HUD missing |
| V17 | Step 4 | `for f in en jp zh; do grep -n '^ne_dose_regen,' Localization/$f.csv \| cut -d: -f1; done \| sort -u \| wc -l; wc -l Localization/*.csv` | `1`; three equal counts | locale files out of line alignment |

### Judgment Checks

| Check | Covers | Why not deterministic |
|---|---|---|
| J1: Player text reads as current behaviour, plain, in the house hardboiled tone; README/Workshop bullets accurate to shipped numbers | SC7 | prose quality |
| J2: jp/zh lines are faithful, natural and short enough for the HUD | SC7 | needs a reader of each language |
| J3 (optional, for the user): in game with the debug kit, press each drug button once in a fight and watch HUD/log | SC1 | needs the installed game; agents must not install |
| J4: Comments in `consumables.json` and edited rules follow Source Hygiene (no projex refs; rationale names the rejected alternative) | Steps 2–3 | judgment of comment content |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|---|---|---|
| SC1 | V3, V13, J3 | 9 ids offered; all checks passed |
| SC2 | V1, V4, V8 | 57/57 table + digest identical |
| SC3 | V1b, V2 | lint identical to baseline |
| SC4 | V5, V6 | no doser drug rule unused; tally invariants hold |
| SC5 | V7 | bands met; gate PASS |
| SC6 | V9 | identical |
| SC7 | V10, J1, J2, J4 | no jargon; docs present and accurate |
| SC8 | V11, V12 | exact file set; EF clean; no install |

---

## Rollback Plan

Per-step rollback is in each step. To abandon the whole execution: run the projex abandon script with `<repo-root>` = the checkout holding `feat/combat-consumables` (this plan's worktree), base `feat/combat-consumables`, ephemeral `<br>`, `--worktree`. Delete `<s>/ef-pin` and scratch outputs. Nothing outside the NE execution branch and the scratch dir is ever written.

---

## Notes

### Risks
- Balance band misses (bot over/under-uses drugs): tune within Step 6 ranges, three rounds, then escalate with numbers.
- Free-action stacking (stimulant + painkiller + dust + white in one turn, up to about +5 to hit): accepted; each has its own re-dose guard, and the doser rows press them all together, so the bands measure the stack.
- Salts trivialising knockouts: once a night, 1 hp left, combat only; V6 bounds saves at ≤ 1 per night.
- HUD row length with many drugs active: plain short names; usually 1–3 show.
- The other orchestrator moves EF `main` mid-execution: irrelevant to results (pinned export); NE ships against EF as installed — re-run V3/V4 against a newer pin before close if EF `main` moved.
- Packs that `replace` NE's `shot_mod`, `melee_mod` or `hurt` drop the drug wiring; documented in `docs/extending.md`.
- `hurt` now reads `arg.n` several times; every caller passes a variable or constant (`run.harm`, `1`), never dice. Keep it so (say it in the `hurt` comment): an argument with dice would roll per read.

### EF gaps (record for the separate EF plan; nothing here blocks shipping)
- **G1 — item condition reads:** EF cannot tell a genuine Immunivax from expired/unusable/counterfeit copies (same id `large_purple_injector`; game `PreBuiltItemHelper` `CreateRandomInjector` / `CreateCounterfeit` etc.) or a free pure white. NE: every copy acts genuine; text describes the genuine effect only. Priority Medium.
- **G2 — status expiry hook:** no `on.expired`; NE schedules the crash with `run.crash_due` checked at player `turn_start`, `combat_end`, `room_enter`. Priority Low.
- **G3 — knockout floor in data:** no data way to stop a knockout; NE clamps inside its own `hurt` (its only player-damage path, V15). Other packs' damage bypasses it. Priority Low.
- Side finding (eval F3): `green_injector` (NE `#antitoxin`) appears only in the crew/station layer; the antitoxin button may never show in normal play. Out of scope here.

### Decisions applied (orchestrator, on the eval's Open Questions)
No new loot/store sources | pure white = strong stim + crash, also clears other drugs | salts once a night | Immunivax does not take the antitoxin role | no confirm prompts | all Immunivax genuine | G2/G3 handled in NE data. Deviations from the eval's § A3 table, for simplicity: Choking drops its per-turn damage tick (would add kills to non-lethal nights and a second damage path); Mending is a 6-heal budget over room changes instead of 6 fight turns (bounded total); dream dust gains `once` per room (a free 1d4 heal could otherwise be spammed).

### Split decision
No split — heuristic tripped (7 steps) but steps are tightly coupled: one vertical feature in one projex scope, each step's proof (byte-identical run) depends on the previous step's state.

### Open Questions
- [x] None.
