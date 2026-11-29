# Per-enemy distance: each enemy close or at range, `run.close` retired

> **Status:** Complete
> **Completed:** 2026-11-29
> **Walkthrough:** 2611291649-per-enemy-distance-walkthrough.md
> **Log:** 2611291649-per-enemy-distance-log.md
> **Author:** Claude Opus 5.5 (plan-projex subagent)
> **Parent:** 2611290350-melee-purpose-proposal.md
> **Source:** Direct request (orchestrator piece 4 of 4). User: "Also patch for per-enemy distance". Implements Option C of `2611290350-melee-purpose-proposal.md`, core only.
> **Related Projex:** 2611291649-enemy-distance-plan.md (ExpeditionFramework, upstream partner: names `close`, `run.close` alias) | 2611291536-load-aware-evasion-plan.md (piece 3, closed: `+ val.load` stays last in `flee_dc`) | 2611291403-tight-rooms-plan.md (binds A1: "make all close" = `close_all`; "openers" = `fall_back` only; newcomers arrive far, so its 3b uses the `appeared` hook) | 2611290350-melee-purpose-proposal.md (M2/M6/M10 can now key on `target.close`)
> **Worktree:** Yes

---

## Summary

NE stops keeping one range flag for the fight. Each enemy carries EF's `close` stat: a swing at an enemy at range
rushes **that** enemy; a melee-style enemy closes on its own (its `charge`, or an attack turn spent closing); an
ambush or swarm puts everyone present close (`close_all`); *Break back to range* backs off from everyone close, harder
for each melee-style enemy on you. Every read of `run.close` becomes per target (heavy-gun shot terms, melee rush
term, labels, behaviors) or "any enemy close" (`flee_dc` +2, keeping `+ val.load` last; `fall_back` offered). Each
enemy's HUD line ends in its distance. No `run.close` left in NE.

Probe (planning, scratch copy, `--runs 4000`): every digest changes (every row has some fight where enemies differ in
distance, and a divergent fight re-rolls the rest of the run); at `--runs 1`, 79/82 digests are identical, so a run
whose fights never split is untouched. No row moves more than 2.0 pp cleared or knocked out (within the ~±1.5 pp
re-roll noise of 4000 runs); `matched.py` gate +3.56 → **+3.72 pp, PASS**; lint 31 warnings, identical.

**Scope:** NE repo: `ExpeditionFramework/{combat,rules,areas}.json`, `Localization/{en,ja,zh}.csv`, `docs/{rules,melee,extending,balance}.md`.
**Estimated Changes:** 10 files; 17 expression/effect edits, 1 shared effect, 2 HUD rows out, 1 HUD arg in, 3 text keys × 3, 4 docs.

### Settled decisions

| Decision | Choice | Why |
|---|---|---|
| Closing in (player) | A swing at the focused enemy at range rushes that enemy only (`start_swing`: `target.close`) | The player steps to one person; the rest keep their distance. Melee then only ever lands on a close enemy |
| Closing in (enemies) | Melee-style closes itself: `charge` (`self.close`), and an attack turn while far is spent closing (`enemy_attack`). Ranged-style never moves | Already NE's rule, now per enemy: a second brute must charge on its own instead of riding the first one's charge |
| Everyone close | `close_all` (new shared effect, `rules.json`): `fight_now` with `close: 1` (sneak/bait failures, being jumped, blunders) and the Sump warren | They jumped you together; same as the old fight-wide flag at fight start |
| Falling back | `fall_back` acts on **everyone**; offered while any enemy is close; DC `9 + count_enemies(target.#melee_style && target.close)` | One step back leaves the whole scrum. Per target would cost a turn per brute while each charges straight back, so falling back would never be worth pressing. Far melee-style enemies aren't on you, so they no longer add to the DC |
| Newcomers | Arrive at range (EF default) | Reinforcements come from the doorway; under the old flag they arrived already on top of you |
| `flee_dc` | `+2` while **any** enemy is close: `(any_enemy(target.close) ? 2 : 0)`; `+ val.flee_hurt + val.load` stay last | Someone on you makes running hard whoever it is; per-close-enemy steps would stack on `count_enemies()` already in the DC. Other get-away checks (`sneak_dc`, `home_dc`, patrol `wait`) never read `run.close`, unchanged |
| Heavy gun | +2 damage / −1 to hit by the **shot enemy's** distance (`target.close` in `shot_hit`, `shot_mod`) | A shotgun blast at the brute on you hits hard; at the shooter across the room it doesn't |
| Melee rush term | `melee_mod`: −2 when `!target.close || run.rushing` | Same as before for the focused target |
| Resets | `combat_end` and boss-room `set run.close 0` removed | Every enemy is made fresh, far |
| HUD | `ne_status_enemy` gains `{5}`: `ne_status_close` / `ne_status_far` reworded as a line suffix; the fight-wide Range row removed | The user's check: each enemy's line shows its distance |
| EF requirement | None new for NE: stat reads, `any_enemy`, `count_enemies`, `for_each` all exist on EF ≥ 77d84fd. Add-ons that read the old `run.close` need EF ≥ the enemy-distance merge (its alias) | Release order Zoh → EF → NE stays |

---

## Objective

### Problem / Gap / Need

`run.close` is one flag for the whole fight: one brute charging puts every shooter "close", a rush at one enemy closes
on all, and the HUD can't say who is on you. The user asked for per-enemy distance.

### Success Criteria

- [ ] C1 `git grep -n "run\.close" -- ExpeditionFramework` is empty.
- [ ] C2 The edits of Steps 2–4 are present exactly (V2).
- [ ] C3 HUD: enemy line arg 5 = distance; Range row gone; `ne_status_enemy` `{0}`–`{5}` and the two reworded keys in en/ja/zh, same line numbers, native text.
- [ ] C4 `ef-sim run --runs 4000 --digest --tally`: `all checks passed`; table and digest lines hash to the probe's (V4); `matched.py` (no refs) exit 0, gate `+3.72 pp ... PASS`.
- [ ] C5 Lint: `0 error(s)`, the same 31 warnings as base.
- [ ] C6 Docs: rules.md (distance bullet, running away, rushing), melee.md (rush per enemy), extending.md (distance for add-ons, `close_all`, `run.close` retired, `fall_back_dc` in the values list), balance.md (`## Per-enemy distance` + every sim figure refreshed to the new run).
- [ ] C7 `rumour_keys.py`, `zoh_members.py` pass; builds pass plain and `-p:SelfTests=true`.

### Out of Scope

- Reach, flanking, guard; M2 "press the shooter", M6 tight rooms, M10 riposte (they can now read `target.close`).
- New sim rows or bot rules for distance (no bot uses rush/fall back by choice; noted as a risk).
- EF changes: partner plan.

---

## Context

### Current State (NE `master` b4de421)

`run.close` (0 far, 1 close) is read or written at:

| File:line | What |
|---|---|
| `combat.json:29` | `shot_hit`: heavy gun +2 close |
| `combat.json:50-53` | `start_swing`: `run.rushing = !run.close`; rush sets `run.close = 1` |
| `combat.json:108-109` | `enemy_attack`: far melee-style spends the attack closing |
| `combat.json:257`, `:276` | `melee` / `gun_butt` label: Strike vs Close and strike |
| `combat.json:331`, `:335` | `fall_back` when / success |
| `combat.json:463` | `combat_end` reset |
| `combat.json:542` | `charge` intent |
| `combat.json:584-591` | behaviors `melee`, `melee_boss` |
| `rules.json:89` | `flee_dc` +2 |
| `rules.json:100`, `:102` | `shot_mod` heavy −1 far; `melee_mod` −2 |
| `rules.json:232` | `fight_now` `arg.close` |
| `rules.json:750` | boss heard: reset before `engage` |
| `areas.json:77` | Sump warren: close after `muster` |
| `areas.json:251-252` | HUD Range row |

`fall_back_dc` (`rules.json:90`) counts every melee-style enemy. Kit actions with no `targets` (`flee`, `fall_back`)
run with the player as `target`; `any_enemy`/`count_enemies` rebind `target` to each enemy. `shoot`, `melee`,
`gun_butt` target the focused enemy. Every enemy is made fresh on arrival (EF), so `close` starts 0.

### Probe (planning, scratch only)

Scratch copies of NE `master` (`ne-base`, `ne-mod` with exactly the edits of Steps 2–4) and an ef-sim built from EF
`main` 77d84fd. Results:

- `--runs 4000`: table sha256[:16] base `ad1da216af7df6b7` → mod `4ca3c0d143fcea0d`; digest base `20d9216fdefeabe0` → mod `73967d575b3ce83d` (V4 recipe). 82/82 digests differ; table lines differ on 79 rows (71, 73, 80 keep their numbers).
- `--runs 1`: 79/82 digests identical (rows 5, 33, 38 differ): with no split fight the RNG stream is untouched.
- Largest moves: row 15 (Annex handmade greedy) KO 54.2 → 52.2; row 52 cleared 39.0 → 37.2; row 13 KO 21.1 → 22.6. Knife rows (10, 11, 20, 21, 43, 45, 67, 70): KO −1.4 to +0.7. Tallies: `fights`, `kills` within ±0.07; Commissary spotted/fought within ±0.01.
- `matched.py`: gate +3.56 → +3.72 PASS; plain configs gap KO +4.69 → +5.16.
- Lint: 31 warnings, identical. ef-sim's "never picked an option" notes: 56 → 54 (`doser[27]`, `doser_p[27]` now fire).
- Full per-row numbers: Appendix A.

Why so little moves: the sim's bots shoot first and swing only when dry, never fall back, and most fights are one
enemy or open with everyone close (`fight_now close: 1`). Distance splits only in fights where a melee-style enemy
charges while another stays back, or someone joins mid-fight.

### Key Files

| File | Role | Change Summary |
|---|---|---|
| `ExpeditionFramework/combat.json` | Fight actions, intents, behaviors | 11 `run.close` uses → `target.close` / `self.close` / `any_enemy`; `fall_back` for_each; `combat_end` reset out |
| `ExpeditionFramework/rules.json` | Values, shared effects | `flee_dc`, `fall_back_dc`, `shot_mod`, `melee_mod`; `close_all`; `fight_now`; boss reset out |
| `ExpeditionFramework/areas.json` | Warren, HUD | warren `close_all`; Range row out; enemy line `{5}` |
| `Localization/{en,ja,zh}.csv` | Text | `ne_status_enemy` `{5}`; `ne_status_close`, `ne_status_far` as suffix |
| `docs/rules.md`, `docs/melee.md`, `docs/extending.md`, `docs/balance.md` | Docs | Distance rules; balance refresh |

### Dependencies

- **Requires:** EF partner `2611291649-enemy-distance-plan.md` executed (its worktree `<ef-work>` or its merge on EF `main`) for the ef-sim used here; NE runs the same on the older ef-sim (probe), so the dependency is release order, not code.
- **Blocks:** NE `2611291403-tight-rooms-plan.md` (binds to `close_all`, `target.close`, `fall_back` as the one opener).

### Constraints

- No `run.close` left; `+ val.load` stays the last term of `flee_dc`.
- Text natively in en, ja, zh; identical placeholders; same line numbers.
- JSON comments name the rejected alternative (pack convention).
- matched.py gate ≥ +3.0 pp.

### Assumptions

- A1 The ef-sim built from `<ef-work>` gives the same NE numbers as one from EF 77d84fd, because this NE never writes `run.close` (the alias and its carry stay idle). Probe: the edited copy on an alias build of EF gave 82/82 identical table and digest lines. V4 confirms on the real build.
- A2 `{ "if": "COND", "then": {...}, "else": {...} }` works as a text arg (already used at `areas.json:286-288`).
- A3 `for_each` with no `in` walks active enemies (EF `Builtins` `for_each`, default `"enemies"`).

### Impact Analysis

- **Direct:** fight range rules, HUD enemy line.
- **Adjacent:** `fight_now` callers (`events.json`, `kit.json`, `rules.json`) unchanged — they pass `close: 1` as before. Add-on packs patching `values.flee_dc`/`shot_mod`/`melee_mod` that wrote `run.close`: still load (EF alias), now read "any enemy close".
- **Downstream:** tight-rooms plan; proposal M2/M6/M10.

---

## Implementation

### Overview

Combat file, rules file, areas file + text; prove against the probe; docs; build, tools, commit.

### Step 1: Worktree, ef-sim, base outputs

**Objective:** Isolate; base with the partner's ef-sim.
**Confidence:** High
**Depends on:** EF partner Step 6 done (`<ef-work>`), or its merge on EF `main`

**Files:** none (scratch `<S>`)

**Changes:** `projex-worktree.ps1 <repo-root> projex/2611291649-per-enemy-distance master` → `<work-root>`. Then:

```powershell
dotnet build -c Release "<ef-work>/tools/EfSim"
$sim = "<ef-work>/tools/EfSim/bin/Release/net8.0/ef-sim.dll"
dotnet $sim run "<repo-root>" --runs 4000 --digest --tally *> "<S>/base.txt"     # NE master, untouched
dotnet $sim lint "<repo-root>" *> "<S>/base-lint.txt"
```

**Verification:** `base.txt` contains `all checks passed`; base lint `0 error(s), 31 warning(s)`.
**If this fails:** EF step not done → finish it first.

---

### Step 2: `combat.json`

**Objective:** C1, C2 (combat part).
**Confidence:** High
**Depends on:** Step 1
**Verify-Projex:** Encouraged

**Files:** `ExpeditionFramework/combat.json`

**Changes** (before → after; indentation as in the file):

1. `shot_hit` (`:29`): `"val.gun_damage + (val.heavy_gun && run.close ? 2 : 0)"` → `"val.gun_damage + (val.heavy_gun && target.close ? 2 : 0)"`.
2. `start_swing` (`:49-56`):

```jsonc
// Before:
    "start_swing": [
      { "set": { "var": "run.rushing", "value": "!run.close" } },
      { "if": { "when": "run.rushing", "then": [
        { "set": { "var": "run.close", "value": 1 } },
// After:
    // A swing at an enemy at range is a rush at that one: the others keep their distance. Closing on everyone, as one
    // fight-wide flag did, let a single rush strip every shooter of their range.
    "start_swing": [
      { "set": { "var": "run.rushing", "value": "!target.close" } },
      { "if": { "when": "run.rushing", "then": [
        { "set": { "var": "target.close", "value": 1 } },
```

3. `enemy_attack` (`:108-109`): `{ "when": "self.#melee_style && !run.close", "do": [` / `{ "set": { "var": "run.close", "value": 1 } },` → `!self.close` / `"var": "self.close"`.
4. `melee` and `gun_butt` labels (`:257`, `:276`): `{ "when": "run.close", "text": "ne_action_melee" }` → `{ "when": "target.close", "text": "ne_action_melee" }` (2×).
5. `fall_back` (`:328-340`):

```jsonc
// Before:
          "group": "tactics", "in": "combat",
          "when": "run.close",
          "check": {
            "die": 20, "mod": "val.ergo", "dc": "val.fall_back_dc", "fail_at": 1, "pass_at": 21,
            "success": [ { "win_cue": {} },
              { "set": { "var": "run.close", "value": 0 } },
// After:
          "group": "tactics", "in": "combat",
          // Backs off from everyone close, not the focused enemy alone: one step back leaves the whole scrum. Per
          // enemy, each brute would charge straight back and falling back would cost a turn per brute, never worth it.
          // fall_back_dc counts the melee-style enemies on you.
          "when": "any_enemy(target.close)",
          "check": {
            "die": 20, "mod": "val.ergo", "dc": "val.fall_back_dc", "fail_at": 1, "pass_at": 21,
            "success": [ { "win_cue": {} },
              { "for_each": { "do": [ { "set": { "var": "target.close", "value": 0 } } ] } },
```

6. `combat_end` (`:461-463`): delete the line `{ "set": { "var": "run.close", "value": 0 } },` (enemies are cleared; the next ones arrive far).
7. `charge` intent (`:539-545`): `{ "set": { "var": "run.close", "value": 1 } },` → `{ "set": { "var": "self.close", "value": 1 } },`.
8. Behaviors `melee`, `melee_boss` (`:583-592`): `"when": "!run.close" }` → `"when": "!self.close" }` (2×); `"when": "run.close" }` → `"when": "self.close" }` (4×).

**Verification:** V1, V2.
**If this fails:** `git -C <work-root> checkout -- ExpeditionFramework/combat.json`.

---

### Step 3: `rules.json`

**Objective:** C1, C2 (rules part).
**Confidence:** High
**Depends on:** Step 2

**Files:** `ExpeditionFramework/rules.json`

**Changes:**

```jsonc
// Before (:88-90):
    // A heavy load slows the run, a light one speeds it (val.load).
    "flee_dc": "8 + count_enemies() + (run.boss_fight ? 3 : 0) + (run.close ? 2 : 0) + val.flee_hurt + val.load",
    "fall_back_dc": "9 + count_enemies(target.#melee_style)",
// After:
    // A heavy load slows the run, a light one speeds it (val.load). +2 while anyone is close: whoever is on you makes
    // running hard, and a step per close enemy would stack on count_enemies() already above.
    "flee_dc": "8 + count_enemies() + (run.boss_fight ? 3 : 0) + (any_enemy(target.close) ? 2 : 0) + val.flee_hurt + val.load",
    // Only the melee-style enemies on you hold you there; one still across the room does not.
    "fall_back_dc": "9 + count_enemies(target.#melee_style && target.close)",
```

- `shot_mod` (`:100`): `- (val.heavy_gun && !run.close ? 1 : 0)` → `- (val.heavy_gun && !target.close ? 1 : 0)`.
- `melee_mod` (`:102`): `(!run.close || run.rushing ? 2 : 0)` → `(!target.close || run.rushing ? 2 : 0)`.
- `fight_now` (`:229-236`) and a new shared effect before `describe_foes` (`:238`):

```jsonc
// Before:
        { "set": { "var": "run.close", "value": "arg.close" } },
        { "engage": { "surprised": "arg.surprised" } },
...
    "describe_foes": [ ...
// After:
        { "if": { "when": "arg.close", "then": [ { "close_all": {} } ] } },
        { "engage": { "surprised": "arg.surprised" } },
...
    // Everyone present is close: an ambush, a swarm. Only who is here now; someone who joins later (call_help, a
    // spawn) arrives at range and has to close in. Setting each enemy rather than one fight-wide flag is what lets a
    // newcomer be far while the first ones are on you.
    "close_all": [ { "for_each": { "do": [ { "set": { "var": "target.close", "value": 1 } } ] } } ],
    "describe_foes": [ ...
```

- Boss heard (`:750`): delete `{ "set": { "var": "run.close", "value": 0 } },` before its `engage`.

**Verification:** V1, V2.
**If this fails:** checkout the file.

---

### Step 4: `areas.json` and text

**Objective:** C1, C3.
**Confidence:** High
**Depends on:** Step 3

**Files:** `ExpeditionFramework/areas.json`, `Localization/en.csv`, `Localization/ja.csv`, `Localization/zh.csv`

**Changes:**

- Warren (`:77`): `{ "set": { "var": "run.close", "value": 1 } },` → `{ "close_all": {} },`.
- HUD status row (`:251-252`): delete both `run.close` parts (`ne_status_close` / `ne_status_far`).
- HUD enemy line (`:285-289`):

```jsonc
// Before:
              "else": { "if": "target.plating > 0 && !target.armor_broken", "then": { "text": "ne_status_plating" } } }
          ] },
// After:
              "else": { "if": "target.plating > 0 && !target.armor_broken", "then": { "text": "ne_status_plating" } } },
            { "if": "target.close", "then": { "text": "ne_status_close" }, "else": { "text": "ne_status_far" } }
          ] },
```

- CSV (same line numbers 10, 11, 23 in all three; two leading spaces as `ne_status_armor`):

| Key | en | ja | zh |
|---|---|---|---|
| `ne_status_far` (`:10`) | `  at range` | `  遠距離` | `  远距离` |
| `ne_status_close` (`:11`) | `  close` | `  近距離` | `  近距离` |
| `ne_status_enemy` (`:23`) | `{0} {1} {2}/{3}{4}{5}` | same | same |

**Verification:** V1, V5, V6.
**If this fails:** checkout the files.

---

### Step 5: Prove against the probe

**Objective:** C4, C5.
**Confidence:** High
**Depends on:** Steps 2–4

**Changes:** `dotnet $sim run <work-root> --runs 4000 --digest --tally *> <S>/run.txt`; `dotnet $sim lint <work-root> *> <S>/lint.txt`; V3, V4, V7.

**Verification:** V3, V4, V7.
**If this fails:** hashes differ → diff `<work-root>` against the edits listed (a missed or extra semantic edit); if the edits match and only the ef-sim differs (A1), log both hashes and use the new numbers in Step 6.

---

### Step 6: Docs

**Objective:** C6.
**Confidence:** Medium (balance refresh is many small numbers)
**Depends on:** Step 5

**Files:** `docs/rules.md`, `docs/melee.md`, `docs/extending.md`, `docs/balance.md`

**Changes:**

- rules.md § Fighting, new first bullet: "**Distance:** each enemy is close or at range on its own, shown at the end of its line. Brawlers close in by themselves, spending a turn; shooters stay where they are; someone who joins mid-fight arrives at range. When you're jumped or a swarm boils out, everyone starts close. A swing at an enemy at range rushes that one (see **Melee rushing**). *Break back to range* backs you off from everyone close, a d20 check against 9 plus each brawler on you. A gun with firepower above 70 hits a close enemy for 2 more and one at range at 1 less to hit."
- rules.md **Running away**: add "It is 2 harder while anyone is close."
- rules.md **Melee rushing**: "Rushing in costs 2 to hit, or 1 with a long weapon; it closes on that enemy only (see [Melee weapons](melee.md))."
- melee.md § The rush refund, first sentence: "Swinging at an enemy at range rushes it: you close on that enemy only, at **-2** to hit (`melee_mod`)." Rest unchanged.
- extending.md § Adding an enemy or a fight, after the `plating` paragraph: "Distance is per enemy (Expedition Framework's `close`): `target.close` / `self.close` are 1 when that enemy is on the player. A `melee_style` enemy using Night Expeditions' `melee` behaviors charges while `!self.close`; a `ranged_style` one never moves. Give an enemy `"close": 1` in `stats` to start close; after a `muster`, `{ "night_expeditions:close_all": {} }` puts everyone present close. Night Expeditions no longer has `run.close`; Expedition Framework from its per-enemy distance release on answers it as 1 while any enemy is close, so an add-on that read it keeps working."
- extending.md § Changing what is there, values row: add `fall_back_dc` to the list; the "patch that replaces `values.shot_mod`, `values.melee_mod`" paragraph: add "and their `target.close` terms (the heavy gun's range and the rush)".
- balance.md: new `## Per-enemy distance` section before `## Carried load`: the rule in two sentences; the probe summary (largest moves, knife rows, matched gate +3.56 → +3.72, why little moves — bots shoot first, never fall back, most fights one enemy or opened close); a before/after table of the headline rows (3–9, 13–19). Then refresh every sim-derived figure in balance.md (intro table rounded to 0.5 as today; side passages; combat consumables; plated; Commissary; carried load tables and bullets) from `<S>/run.txt` (= Appendix A + tally block). The "Neutrality" bullet of Carried load becomes: rows' numbers are this run's; distance moved them ≤ 2.0 pp ([Per-enemy distance](#per-enemy-distance)).

**Verification:** V8, judgment J1.
**If this fails:** wording only.

---

### Step 7: Tools, builds, commit

**Objective:** C7.
**Confidence:** High
**Depends on:** Steps 2–6

**Changes:** V9, V10. Commit:

`stage-n-commit.ps1 <work-root> "feat(combat): distance per enemy instead of one range flag" ExpeditionFramework/combat.json ExpeditionFramework/rules.json ExpeditionFramework/areas.json Localization/en.csv Localization/ja.csv Localization/zh.csv docs/rules.md docs/melee.md docs/extending.md docs/balance.md "--trailer Projex: 2611291649-per-enemy-distance-plan.md"` with the `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>` line.

**Verification:** V1–V10.
**If this fails:** per row.

---

## Verification Plan

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C1 | `git -C <work-root> grep -n "run\.close" -- ExpeditionFramework` | no output | a leftover flag |
| V2 | C2 | `git -C <work-root> grep -c -e "target\.close" -e "self\.close" -e "close_all" -- ExpeditionFramework/combat.json ExpeditionFramework/rules.json ExpeditionFramework/areas.json` | combat.json **16**, rules.json **6**, areas.json **2** (matching lines, measured on the probe copy; comments added by Steps 2–3 contain none of the three tokens) | missed or doubled edit |
| V3 | C4 | `dotnet $sim run <work-root> --runs 4000 --digest --tally`; then `python tools/matched.py sim.json <S>/run.txt` | run has `ef-sim night_expeditions: all checks passed`; matched exit 0, `gate: matched Foundry KO - Annex KO = +3.72 pp, bar +3.0: PASS` | broken pack, gate fail |
| V4 | C4 | `python -c "import hashlib,sys;o=open(sys.argv[1],encoding='utf-8').read().splitlines();t=[l for l in o if l.startswith('ne_')];d=[l for l in o if l.startswith('digest runs[')];print(hashlib.sha256('\n'.join(t).encode()).hexdigest()[:16],hashlib.sha256('\n'.join(d).encode()).hexdigest()[:16])" <S>/run.txt` | `4ca3c0d143fcea0d 73967d575b3ce83d` | semantic drift from the probed edits |
| V5 | C3 | python over the 3 CSVs: same line count as base; lines 10, 11, 23 have keys `ne_status_far`, `ne_status_close`, `ne_status_enemy`; line 23 has `{0}`–`{5}` in each; lines 10/11 start `key,  ` | all true | parity, placeholders |
| V6 | C3 | `git -C <work-root> grep -n -e '"if": "target.close", "then": { "text": "ne_status_close" }' -- ExpeditionFramework/areas.json`; `git -C <work-root> grep -c "ne_status_close\|ne_status_far" -- ExpeditionFramework/areas.json` | 1 line; count 1 | HUD row left or arg missing |
| V7 | C5 | sorted `WARN` lines of `<S>/lint.txt` vs `<S>/base-lint.txt`; last line of `<S>/lint.txt` | identical; `0 error(s), 31 warning(s)` | bad ref, missing key |
| V8 | C6 | `git -C <work-root> grep -n "## Per-enemy distance" -- docs/balance.md`; `git -C <work-root> grep -c -e "close_all" -e "target.close" -- docs/extending.md`; `git -C <work-root> grep -c -i "at range" -- docs/rules.md docs/melee.md`; `git -C <work-root> grep -n "+3.72" -- docs/balance.md` | heading; ≥2; each ≥1; ≥1 | docs missing |
| V9 | C7 | `python tools/rumour_keys.py`; `python tools/zoh_members.py <Zoh master checkout>` | exit 0 both | text/story drift |
| V10 | C7 | `dotnet build NightExpeditions.csproj -c Release -p:GameManaged=<G>/Probably Stolen_Data/Managed/ -p:ZohApi=<G>/Mods/ZohFramework/ZohFramework.Api.dll -p:ZohApi2=<G>/Mods/ZohFramework/ZohFramework.Api2.dll -p:InstallDir=<S>/ne-install/`; same with `-p:SelfTests=true -p:InstallDir=<S>/ne-install-st/` | both exit 0 | build break |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 In game: two-enemy fight (a brawler + a shooter): HUD shows "close"/"at range" per enemy; brawler's charge marks only it; Strike vs Close and strike follows the focused enemy; Break back to range clears both; running away shows +2 only while someone is close | C3, Settled | needs the game UI |
| J2 ja/zh suffixes read natively next to `装甲`/`护甲` | C3 | language quality |
| J3 balance.md figures match `<S>/run.txt` | C6 | many prose numbers; reviewer reads them against Appendix A |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V1 | no `run.close` |
| C2 | V2 | edit counts |
| C3 | V5, V6, J1, J2 | per-enemy HUD |
| C4 | V3, V4 | probe numbers, gate PASS |
| C5 | V7 | lint unchanged |
| C6 | V8, J3 | docs |
| C7 | V9, V10 | tools and builds green |

---

## Rollback Plan

1. `projex-abandon.ps1 <repo-root> master projex/2611291649-per-enemy-distance --worktree`.
2. The EF partner can still close alone: its alias keeps old NE working.

---

## Appendix A: probe numbers (`--runs 4000`, cleared / KO / extracted %)

Base → new for each row is in the probe log; the new values the run must reproduce:

0 21.6/64.1/36.0 | 1 7.9/77.6/22.4 | 2 7.0/79.3/20.7 | 3 47.4/8.1/91.9 | 4 90.3/2.0/98.1 | 5 5.4/24.6/75.5 | 6 40.3/16.6/83.4 | 7 45.5/14.1/85.9 | 8 35.2/21.0/79.0 | 9 39.8/18.0/82.0 | 10 16.4/15.7/84.3 | 11 5.3/16.5/83.6 | 12 88.5/2.9/97.1 | 13 66.1/22.6/77.4 | 14 96.7/2.7/97.3 | 15 7.6/52.2/47.8 | 16 56.9/31.2/68.8 | 17 61.7/27.7/72.3 | 18 45.8/40.1/59.9 | 19 54.8/33.5/66.5 | 20 38.1/40.8/59.2 | 21 9.3/57.8/42.3 | 22 93.5/3.5/96.5 | 23 20.8/65.7/34.3 | 24 55.3/31.7/68.3 | 25 36.7/19.1/80.9 | 26 44.4/41.2/58.8 | 27 8.4/77.2/22.9 | 28 6.2/18.9/81.1 | 29 10.6/60.8/39.3 | 30 10.1/60.7/39.4 | 31 43.9/16.1/84.0 | 32 45.3/17.0/83.0 | 33 22.6/63.4/36.6 | 34 52.9/9.8/90.2 | 35 7.7/77.7/22.3 | 36 44.2/41.0/59.1 | 37 7.1/78.3/21.7 | 38 7.6/78.5/21.5 | 39 58.7/8.8/91.2 | 40 57.1/9.8/90.2 | 41 28.5/6.9/93.1 | 42 4.1/31.6/68.4 | 43 4.5/23.1/76.9 | 44 6.9/55.5/44.5 | 45 6.0/62.6/37.4 | 46 48.3/38.3/61.8 | 47 29.7/23.6/76.5 | 48 8.3/79.4/20.6 | 49 6.2/23.7/76.3 | 50 9.4/61.5/38.5 | 51 9.1/61.4/38.6 | 52 37.2/20.5/79.5 | 53 41.5/19.8/80.3 | 54 7.0/78.9/21.1 | 55 7.7/78.5/21.5 | 56 8.1/78.3/21.7 | 57 90.6/1.9/98.2 | 58 89.9/8.6/91.4 | 59 29.1/61.6/38.4 | 60 18.6/73.8/26.2 | 61 63.8/0.3/99.7 | 62 62.4/4.5/95.5 | 63 80.2/11.8/88.2 | 64 39.7/19.9/80.1 | 65 57.8/2.3/97.8 | 66 82.6/1.3/98.7 | 67 20.1/16.3/83.7 | 68 16.0/9.5/90.5 | 69 40.0/9.5/90.6 | 70 8.0/20.5/79.6 | 71 0.0/0.0/100.0 | 72 99.1/0.6/99.4 | 73 0.0/0.1/100.0 | 74 47.5/7.8/92.2 | 75 4.2/30.6/69.5 | 76 6.2/52.4/47.6 | 77 39.7/19.3/80.7 | 78 54.5/35.4/64.6 | 79 56.6/36.3/63.7 | 80 0.0/0.0/100.0 | 81 99.0/0.7/99.3

Base (b4de421) headline rows for the balance.md before/after table: 3 47.7/7.6 | 4 90.1/1.9 | 5 5.5/24.7 | 6 41.4/16.3 | 7 46.2/14.4 | 8 34.0/20.6 | 9 39.5/19.1 | 13 67.1/21.1 | 14 96.8/2.7 | 15 7.1/54.2 | 16 56.4/31.3 | 17 62.3/28.0 | 18 46.9/38.9 | 19 55.6/32.4 (cleared/KO).

Tallies that balance.md quotes, new: rows 58/59/60 `branch_trap` 0.50/0.50/0.50, `branch_new_boss` 0.80, `branch_paid` 0.02/0.12/0.10; row 72 `commissary_spotted`/`fought` 0.45/0.45; row 71 0.25/0.11; row 80 0.32/0.14; row 81 0.52/0.52; plated rows 65/68 `plated_shots` 6.43/10.68. Everything else: `<S>/run.txt` tally block.

---

## Notes

### Risks

- The sim barely exercises distance (bots never rush or fall back by choice), so balance numbers can't show the per-enemy rules' real effect on a player who uses them. Mitigation: J1 in game; a melee-aware bot is the proposal's Wave 2 prerequisite, out of scope.
- A third-party pack that patched NE values with `run.close`: loads, reads EF's alias (any enemy close). Mitigation: extending.md note.
- Shotgun (heavy) kits lose the +2 against a far shooter while a brute is on them: intended; rows 7/9/17/19 moved −0.3 to +1.1 KO.

### Open Questions

- [ ] none

### Split verdict

`Split required — cross-repo`: EF `2611291649-enemy-distance-plan.md` + this NE plan. This one: no split — single scope, 7 steps, 10 files, tightly coupled (one semantic change, one sim proof).
