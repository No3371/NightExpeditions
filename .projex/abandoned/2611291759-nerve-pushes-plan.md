# Nerve: three points a night to cover a roll that fell short

> **Status:** Abandoned (Superseded)
> **Author:** Claude Fable 5.2 (plan-projex subagent)
> **Parent:** Orchestrator
> **Source:** Direct request (orchestrator brief, user: "The dice roll feels like a description, not a mechanic"). NE adoption of direction 2 (push after the roll).
> **Related Projex:** 2611291759-check-push-plan.md (ExpeditionFramework, upstream: `pushes`, held checks, `push.ID` bot picks, `--checks`) | 2611291759-check-tiers-advantage-plan.md (ExpeditionFramework, upstream of that) | 2611291759-margin-tiers-plan.md (NE, sibling: tiers and advantage; lands after this) | 2611291403-tight-rooms-plan.md, 2611291649-per-enemy-distance-plan.md (NE, land first: same pack files and balance tables)
> **Worktree:** Yes

---

## Superseded (2026-11-29)

Never executed. Superseded by 2611291818-steady-nerve-plan.md. The user dropped spending after the roll: "Not sure about smoking after the move instead of smoking ahead of time. Maybe it's a board game convention? I am not sure, gain nerve first to reduce worse outcome seems more reasonable to me." Kept from this plan: the Nerve pool (3 a night), the list of 21 checks, the identity strategy (named sim players do not use the feature; twin rows measure it). Replaced: the price (Nerve is spent before the roll for two dice, keep the better, instead of covering a shortfall after it), smokes (+1 Nerve ahead of time instead of a refill), and the EF dependency (2611291759-check-push-plan.md is abandoned too). The text below is kept as written for the record; do not execute it.

---

## Summary

The player starts each night with **3 Nerve**. When one of 21 get-away, entry and search checks fails by 3 or less, the run stops on the die: "Short by 2. Grit your teeth (2 Nerve), or take it." Nerve covers the shortfall point for point and does not come back, except one point from a pack of smokes once a night. A point spent on a locker is a point missing when the run for the door falls short. Attack rolls, social checks, gambling and near-certain tactics stay as they are.

The named sim players never push, and a held check that is taken logs nothing new, so **every existing row keeps its digest** and the Foundry-over-Annex gate (+3.56 pp against +3.0, or its value after the plans that land first) cannot move. New `pusher` rows, each on its twin's seed, measure what Nerve is worth.

**Scope:** NE repo: `ExpeditionFramework/{rules,combat,events,kit,areas}.json`, `Localization/{en,ja,zh}.csv`, `sim.json`, `tools/matched.py`, `docs/{rules,balance,testing,extending}.md`, `README.md`.
**Estimated Changes:** 5 pack files (1 `pushes` entry, 21 one-key edits, 1 action, 1 HUD part, 1 var), 7 text keys × 3 locales, `sim.json` (2 bots, 6 rows, 2 tally names, 2 expected ids), `matched.py` (information block), 4 docs + README.

### Which checks (41 die checks today; "47" in the brief counts 6 `roll` effects, which have no DC)

| Group | Checks | Push | Why |
|---|---|---|---|
| Getting away | `flee`, `fall_back`, `sneak`, `commissary_hide`, `commissary_bolt`, patrol `wait`, `head_home` | **Yes** | Where a near miss hurts most and the die is watched hardest; the decision the mechanic exists for |
| Getting in, getting through | locker `pry` `cut` `pick` `force`; barricade `pry` `shove`; door `wire`; vent `dash` `valve`; dark `feel`; sunken `dive`; tainted `wade` | **Yes** | The temptation: Nerve spent on loot is Nerve not there for the way out |
| Looking | `search`, `read_boss` | **Yes** | Frequent and cheap to fail: the standing offer to waste a point |
| Attacks | `shoot`, `melee`, `gun_butt` | No | Dozens a night: a prompt on each miss would stall every fight, and three points a night would vanish into noise. Crits and jams are already their bands. Leaving them alone leaves combat maths, and so the gate rows, untouched |
| Near-certain tactics | `aim` (DC 4), `cover` (DC 6) | No | 85% / 75%: a prompt on the rare failure is a click, not a choice |
| Talk and trade | `bribe`, `smokes`, `talk_down`, `bait` | No | Paid for before the roll (credits, smokes, bait); a second price after it reads as paying twice. Kept binary so not every check asks |
| The stranger | `give`, `food`, `rob` | No | Failing `give` / `food` still pays; `rob` is a gamble by design |
| Gambling | slots `pull10` `pull25` `pull50` `ticket` | No | A push on a slot machine is a money pump |
| Inline | enemy attack on the player, flashbang resist, nightmare dust, `hazard` | No | Not a button's own check: EF v1 cannot hold them |

21 pushed, 20 not.

### Currency and price

| Candidate (brief) | Verdict | Why |
|---|---|---|
| Game luck (`game.luck`) | Not spendable | A read-only percent stat (0 to 15 in the game, pinned to 50 in the sim); EF cannot and should not write the player's stat. It already bends d20s through the area's hidden luck rule. Left alone; see Decisions |
| Alarm | Rejected as the price | It does not bite where pushes matter: a pushed `flee` or `head_home` ends the fight or the night, so the alarm paid is never felt |
| A wound | Rejected | Outlives the night; too heavy for covering 1 to 3 points |
| Health | Rejected | The player pushing a `flee` is the one with no health to pay |
| Smokes | Used as the refill | An item price fits a calm room, not mid-sprint. One pack steadies you for 1 Nerve, once a night: the standoff's bribe-with-smokes now competes with it |
| **Nerve** (new, finite) | **Chosen** | Scarcity is the only price that bites at the moment of need; one pool across loot and escape checks is what makes each spend a decision. One number on the HUD |

Price: 1 Nerve per point short, up to what is left (pool 3). On a d20 that is the three naturals just under the target: 15% of rolls can be covered, each point worth 5 pp once, after the fact.

---

## Objective

### Problem / Gap / Need

The button shows exact odds, the die decides, the log explains. Nothing the player does comes after the die. EF's held checks (upstream) make that possible; NE needs a currency, a price, and a choice of which checks ask.

### Success Criteria

- [ ] C1: `run.nerve` starts at the area's `nerve` var (3 in `night_base`'s areas); HUD shows it (`ne_status_nerve`).
- [ ] C2: Shared push `nerve` in `rules.json`: `when run.nerve > 0`, `add run.nerve`, price `run.nerve -= run.pushed`; counts `run.pushes`, `run.nerve_spent`.
- [ ] C3: The 21 checks above carry `"push": "nerve"`; the other 20 do not.
- [ ] C4: `steady` (night kit, room scene): uses one `#smokes` item, +1 Nerve (not above the start), once a night, offered only below the start.
- [ ] C5: Text in en, ja, zh (7 keys), same line numbers in the three files, lint parity clean.
- [ ] C6: Every pre-existing row: table line and digest byte-identical to the base run (`matched.py` with refs: all identical); gate unchanged.
- [ ] C7: New bots `pusher` / `pusher_p` and 6 appended rows on twin seeds; `push.nerve` and `steady` offered; tally `pushes`, `nerve_spent` non-zero in pusher rows and 0 elsewhere.
- [ ] C8: `docs/balance.md` § Nerve: twin table, `--checks` excerpt, band verdict; `matched.py` prints the pusher Annex/Foundry gaps as information.
- [ ] C9: ButcherHunt (`run . --with ../NightExpeditions --digest`) digests identical to base.
- [ ] C10: Docs: rules.md, testing.md, extending.md, README.

### Out of Scope

- Tiers and advantage (2611291759-margin-tiers-plan.md).
- Pushes on attacks, enemy attacks, hazards (EF v1 limits or the table above).
- Tying Nerve to `game.luck`, perks (Zoh `/ps.perk`), wounds or kit; a second currency.
- Turning the area's hidden luck rule into something visible.
- The Butcher Hunt add-on adopting Nerve (it inherits the 21 checks it shares through NE's kits; its own checks are its repo's call).

---

## Context

### Current State (NE `master` e94c02a; re-read at Step 0)

- Die checks: 41 `"check"` nodes with `"die"` (37 on buttons, 4 inline), listed per file by the survey in the brief; ids and files in the table above (`combat.json`: `flee` `:388-401`, `fall_back`, `read_boss`; `events.json`: standoff `sneak`, `commissary_watch` choices, `patrol` `wait`, `locker`, `barricade`, `door`, `vent`, `dark`, `sunken`, `tainted`; `kit.json`: `search` `:171`, `head_home`).
- Area template `night_base` (`areas.json:124+`): `player`, `groups`, `luck`, `texts` (framework keys mapped to `night_expeditions:ne_*`, e.g. `ef_roll_vs` `:137`, `ef_group_*` `:140-144`), HUD rows (`:230+`; alarm row `:245-248`). Area `vars` at `:322`, `:355`, `:392`, `:415`.
- Night kit `run_start` hook: `kit.json:266`.
- `#smokes` = `packet_red_cigarette` (`rules.json:10`); used by standoff `smokes` (`events.json:201`) and the peddler (`:1087`). One sim kit carries 2 (`sim.json:95`).
- Sim: 82 rows (0-81), 9 bots, `bridge.game.luck` 50; `careful` / `greedy` use `pick` rules (`sim.json` `bots`); `tools/matched.py`: `PAIRS`, `FIRST_NEW = 42`, `GATE_PP = 3.0`, optional ref files (first `len(ref)` rows must be byte-identical).
- Gate: +3.56 pp (`docs/balance.md:57`); +3.72 expected after per-enemy-distance; unknown after tight-rooms.

### Key Files

| File | Role | Change Summary |
|---|---|---|
| `ExpeditionFramework/rules.json` | shared pieces | `pushes.nerve` |
| `ExpeditionFramework/combat.json`, `events.json`, `kit.json` | checks | `"push": "nerve"` on 21 checks; `steady`; nerve reset at `run_start` |
| `ExpeditionFramework/areas.json` | template | `vars.nerve`, HUD part, `ef_group_push` text override |
| `Localization/{en,ja,zh}.csv` | text | 7 keys |
| `sim.json` | sim | bots, rows, tally, expect |
| `tools/matched.py` | gate tool | information block for pusher pairs |
| `docs/*.md`, `README.md` | docs | Nerve rules, balance, testing, add-ons |

### Dependencies

- **Requires:** 2611291759-check-push-plan.md closed and `ef-sim` rebuilt from it. NE: 2611291649-per-enemy-distance-plan.md closed; 2611291403-tight-rooms-plan.md closed or explicitly deferred by the user (it edits the same files and re-baselines `docs/balance.md`; this plan must not interleave with it).
- **Blocks:** 2611291759-margin-tiers-plan.md (ordering only: it re-baselines every row, so this plan's identity proof must be taken first).

### Constraints

- Pack data only; no C#.
- Identity (C6) is the balance protection: nothing in this plan may draw a die, log a line or offer a button in a run where no push is taken.
- JSON comments carry the rationale and the rejected alternative (pack convention).
- Every key in en, ja, zh; ja and zh written natively, not transliterated.

### Assumptions (re-check in Step 0)

- A1: EF has `pushes`, `check.push`, `run.pushed`, `push.ID` picks, `--checks` (`rg -n "pushes|percent_push" ../ExpeditionFramework/docs`).
- A2: The 21 ids still exist with a button-level `die` check (`rg -n '"id": "(flee|fall_back|sneak|…)"'`); per-enemy-distance or tight-rooms may have reshaped `fall_back`. A check that became inline or was removed is dropped from the list and recorded.
- A3: Row count and bot names (82, `careful`, `greedy`); twin rows' indexes: 3 (Sump handmade careful), 6 / 8 (Annex / Foundry `smg-5med` careful), 16 / 18 (same, greedy). Rebind if tight-rooms appended rows.
- A4: No existing bot rule uses `first_except` in a way that matters (EF ignores such rules in a held check anyway).
- A5: The areas that build on `night_base` (Sump, Annex, Foundry, Commissary, and ButcherHunt's) read `vars` from the template unless they override; if `vars` does not inherit key by key, set `nerve` in the night kit's `run_start` from a constant instead and record it.
- A6: `no_escape` fights (add-on) hide `flee`; no interaction with pushes.

### Impact Analysis

- **Direct:** files above.
- **Adjacent:** every pushed check's button gains an info line ("N% with a push") while Nerve is left; add-on areas on `night_base` get Nerve.
- **Downstream:** ButcherHunt (digests must stay identical: C9); docs tables gain a section, existing numbers unchanged.

---

## Implementation

### Overview

Step 0 binds and takes the reference run. Step 1 adds Nerve and the push. Step 2 hangs it on the 21 checks. Step 3 adds `steady` and text. Step 4 adds sim players and rows. Step 5 proves identity and measures. Step 6 documents. One commit per step.

### Step 0: Bind and reference run

**Objective:** A1-A6 as facts; the reference outputs for C6 and C9.
**Confidence:** High
**Depends on:** None
**Files:** none in the repo.
**Changes:** From the EF repo, with `ef-sim` built from the merged upstream: `run ../NightExpeditions --runs 4000 --digest --tally` → `<scratch>/base-run.txt`; split its table lines and digest lines into `<scratch>/ref-table.txt` and `<scratch>/ref-digest.txt`; `matched.py sim.json base-run.txt` → record the gate value G0. ButcherHunt: `run ../ButcherHunt --with ../NightExpeditions --digest` → `<scratch>/base-bh.txt`. `lint ../NightExpeditions` → `<scratch>/base-lint.txt` (warning count W0).
**Rationale:** The reference must come from the same `ef-sim` build that will measure the change.
**Verification:** V0.
**If this fails:** The pack does not load on the new EF: stop and report (an EF identity failure, not this plan's).

### Step 1: Nerve and its push

Do-Projex: Encouraged

**Objective:** C1, C2.
**Confidence:** High
**Depends on:** Step 0

**Files:** `ExpeditionFramework/rules.json`, `ExpeditionFramework/kit.json`, `ExpeditionFramework/areas.json`

**Changes:**

```json
// rules.json, new top-level section beside "values" / "effects"
// Nerve covers a roll that fell short, point for point. One pool for every pushed check: a point spent on a locker is
// a point missing on the way out, which is the whole decision. Not alarm (a pushed flee or head_home ends the fight or
// the night, so alarm paid there is never felt), not health (the player pushing a flee has none to spare).
"pushes": {
  "nerve": [
    { "id": "nerve",
      "label": { "text": "ne_push_nerve", "args": ["-run.margin"] },
      "when": "run.nerve > 0",
      "add": "run.nerve",
      "do": [
        { "add": { "var": "run.nerve", "value": "-run.pushed" } },
        { "add": { "var": "run.nerve_spent", "value": "run.pushed" } },
        { "add": { "var": "run.pushes", "value": 1 } }
      ],
      "info": [ { "text": "ne_push_nerve_info", "args": ["run.nerve"] } ] }
  ]
}
```

```json
// areas.json, night_base: the pool (an add-on area can set its own)
"vars": { …, "nerve": 3 }
// kit.json, night kit "run_start", first effect
{ "set": { "var": "run.nerve_max", "value": "run.nerve" } }
// areas.json, night_base HUD, alarm row (after ne_status_alarm)
{ "text": "ne_status_nerve", "args": ["run.nerve", "run.nerve_max"] }
// areas.json, night_base "texts"
"ef_group_push": "night_expeditions:ne_group_push"
```

If A5 fails (`vars` not inherited), `run_start` sets `run.nerve` to 3 and `run.nerve_max` to 3 instead.

**Rationale:** A named shared push keeps the 21 call sites one key long and lets add-ons use `night_expeditions:nerve`. The HUD part is always shown: a resource the player cannot see is not a decision.
**Verification:** V1, V2.
**If this fails:** Revert the step.

### Step 2: The 21 checks

Do-Projex: Encouraged

**Objective:** C3.
**Confidence:** High
**Depends on:** Step 1

**Files:** `ExpeditionFramework/combat.json`, `ExpeditionFramework/events.json`, `ExpeditionFramework/kit.json`

**Changes:** Add `"push": "nerve"` as the last key before `"success"` in the `check` of: `combat.json` `flee`, `fall_back`, `read_boss`; `events.json` `commissary_hide`, `commissary_bolt`, standoff `sneak`, patrol `wait`, locker `pry` `cut` `pick` `force`, barricade `pry` `shove`, door `wire`, vent `dash` `valve`, dark `feel`, sunken `dive`, tainted `wade`; `kit.json` `search`, `head_home`.

```json
// Before (combat.json, flee):
"check": {
  "die": 20, "mod": "val.ergo", "dc": "val.flee_dc", "fail_at": 1, "pass_at": 21,
  "success": [ … ],
// After:
"check": {
  "die": 20, "mod": "val.ergo", "dc": "val.flee_dc", "fail_at": 1, "pass_at": 21, "push": "nerve",
  "success": [ … ],
```

One comment above `flee` and one above the standoff's `bribe` state the rule of the table (which groups ask, which do not, and why attacks do not). Two actions share the id `pry` (locker, barricade): both get the key.

Checks with `do` before the check (`search` spends a search; `smokes`-style prices) are unaffected: `do` runs before the roll as today. `after` blocks, if any of the 21 has one, now run after the answer (EF rule): list them in the log.

**Rationale:** Per-check keys rather than a kit-wide switch: the list is the design.
**Verification:** V2, V3.
**If this fails:** Revert the step.

### Step 3: `steady`, text

**Objective:** C4, C5.
**Confidence:** High
**Depends on:** Step 1

**Files:** `ExpeditionFramework/kit.json`, `Localization/{en,ja,zh}.csv`

**Changes:**

```json
// kit.json, night kit interactions (room scene by default)
// A pack of smokes buys back one point, once a night. Offered only below the starting pool, so a night where nothing
// was pushed never shows the button (and the sim's named players, who never push, play exactly as before).
{ "id": "steady", "label": "ne_action_steady", "group": "supplies",
  "info": [ { "icon": "item" }, { "text": "ne_action_steady_info", "args": ["item.name"] } ],
  "when": "run.nerve < run.nerve_max && !run.steadied",
  "uses": { "select": "#smokes", "each": false, "consume": 1 },
  "do": [ { "set": { "var": "run.steadied", "value": 1 } }, { "add": { "var": "run.nerve", "value": 1 } },
          { "say": { "text": "ne_steady_ok", "args": ["item.name"], "tone": "good" } } ] }
```

Keys appended at the same line numbers in the three files:

| Key | en | ja | zh |
|---|---|---|---|
| `ne_status_nerve` | `Nerve {0}/{1}` | `胆力 {0}/{1}` | `胆气 {0}/{1}` |
| `ne_group_push` | `- THE DIE -` | `- 出目 -` | `- 骰面 -` |
| `ne_push_nerve` | `Grit your teeth ({0} Nerve)` | `歯を食いしばる（胆力 {0}）` | `咬牙硬撑（胆气 {0}）` |
| `ne_push_nerve_info` | `{0} Nerve left tonight` | `今夜の残り胆力 {0}` | `今晚还剩胆气 {0}` |
| `ne_action_steady` | `Steady yourself` | `一服して落ち着く` | `抽一根定定神` |
| `ne_action_steady_info` | `{0}: +1 Nerve, once a night` | `{0}：胆力 +1（一晩に一度）` | `{0}：胆气 +1（每晚一次）` |
| `ne_steady_ok` | `You burn through a {0} in the dark until your hands stop shaking.` | `暗がりで{0}を一本吸い切ると、手の震えが止まった。` | `你在暗处抽完一根{0}，手终于不抖了。` |

"Take it" and the roll lines use the framework's text (already en/ja/zh there).

**Rationale:** The refill gives the game's cigarettes a second use against the standoff bribe; the `when` is what keeps C6 true.
**Verification:** V2, V4.
**If this fails:** Drop `steady` (and its 3 keys) and record it; Nerve works without a refill.

### Step 4: Sim players and rows

**Objective:** C7.
**Confidence:** Medium (bot rules are a model of a player)
**Depends on:** Steps 2, 3

**Files:** `sim.json`

**Changes:**

- Bots `pusher` = these rules, then every rule of `careful`; `pusher_p` = the same rules, then every rule of `greedy`:

```json
{ "when": "val.scene.combat", "pick": ["push.nerve"] },
{ "when": "val.scene.standoff && (player.hp * 2 <= player.max_hp || val.shots_left <= 3)", "pick": ["push.nerve"] },
{ "when": "run.margin >= -1 && run.nerve >= 2", "pick": ["push.nerve"] },
{ "when": "run.nerve < 3 && !val.scene.combat", "pick": ["steady"] }
```

(In a fight: always cover a failed `flee` / `fall_back`. In a standoff: cover a `sneak` when hurt or dry. Elsewhere: only a 1-point miss, and never the last point.) Any rule that never picks is a `WARN` to explain or remove.

- Rows appended after the last row (no `matched.py` pair; `FIRST_NEW` unchanged): twins of rows 3, 6, 8 (bot `pusher`) and 16, 18 (bot `pusher_p`), same area, kit, runs and seed; plus one row for `steady`: Foundry, the kit of `sim.json:95` (the one carrying smokes) or `smg-5med` plus 2 `packet_red_cigarette` as a new kit `smg-smokes`, bot `pusher`, seed 1092.
- `tally`: add `pushes`, `nerve_spent`. `expect.offered`: add `push.nerve`, `steady`.

**Rationale:** Twins on the twin's seed isolate the push, as the `doser` rows isolate the drugs. The named players stay non-pushers so the balance table stays like-for-like.
**Verification:** V3, V5.
**If this fails:** Bot errors are `sim.json` errors (exit 2): fix the rule. If `steady` is never offered at 2000 runs, raise that row's runs or let its bot push more freely; do not weaken the `when`.

### Step 5: Identity and measurement

Verify-Projex: Encouraged

**Objective:** C6, C8 (numbers), C9.
**Confidence:** High for identity, Medium for the band
**Depends on:** Step 4

**Files:** `tools/matched.py`, `docs/balance.md` (numbers written in Step 6)

**Changes:**

1. `run ../NightExpeditions --runs 4000 --digest --tally --checks` → `<scratch>/new-run.txt`. `matched.py sim.json new-run.txt ref-table.txt ref-digest.txt`: all reference rows and digests identical, gate = G0.
2. `matched.py`: add `INFO_PAIRS = [(a, f), (a_p, f_p)]` (the Annex/Foundry pusher rows, careful and greedy) printed as "pusher gap (information)": Foundry KO − Annex KO per pair and mean. Never affects the exit code.
3. Band for the pushers (information first, then a rule): per twin pair, pusher KO / twin KO.

| Measured | Action |
|---|---|
| Annex and Foundry pusher rows keep 60% to 95% of their twins' knockouts | Keep pool 3 |
| Below 60% (Nerve is too strong) | Set `vars.nerve` to 2, rerun this step once |
| Above 95% (Nerve does nothing for these players) | Keep; report it: the bot rules, not the pool, are then the first suspect |
| Pusher gap (Foundry − Annex) below +3.0 pp | Keep; **report to the user**: among players who push, the Foundry is no longer clearly the harder area. The gate itself is defined on the non-pushing rows and is unchanged |

4. ButcherHunt: rerun → `<scratch>/new-bh.txt`, identical to base.

**Rationale:** The gate has 0.56 pp of headroom (or whatever G0 is); identity removes the question instead of spending headroom. The honest cost: real players push, so the real game is easier than the table. The pusher rows say by how much, and the information gap says whether that erodes the area order.
**Verification:** V5, V6, V7.
**If this fails:** Any reference row differs → something offers, logs or rolls without a push: find the first differing digest row, rerun it at `--runs 1` with and without the change, diff the logs. Do not accept "noise".

### Step 6: Docs

Do-Projex: Encouraged

**Objective:** C8 (text), C10.
**Confidence:** High
**Depends on:** Step 5

**Files:** `docs/rules.md` (new § Nerve under "Failed and successful tries": the pool, the price, the 21 checks by group, what never asks and why, smokes), `docs/balance.md` (§ Nerve: twin table at 4000 runs, pushes and Nerve spent per night, the `--checks` lines for `flee`, `sneak`, `head_home`, `search`, the band verdict, the pusher gap, "Neutrality: rows 0-N and their digests unchanged"), `docs/testing.md` (row table: the 6 rows; bots; `--checks`; the EF version needed), `docs/extending.md` (add-ons: `"push": "night_expeditions:nerve"`, `vars.nerve`, `run.nerve`), `README.md` (one feature line; EF requirement).

**Changes:** As listed, numbers from Step 5's run.
**Rationale:** —
**Verification:** V8.
**If this fails:** Fix forward.

---

## Verification Plan

### Deterministic Suite

Run from the EF repo (`ef-sim` there), paths relative to it; `<scratch>` outside both repos; write files as UTF-8 (`| Set-Content -Encoding utf8`).

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V0 | Step 0 | commands of Step 0 | 4 files written; G0 and W0 recorded; `matched.py` exit 0 | no reference |
| V1 | C1, C2 | `python -c "import json,re;t=open('ExpeditionFramework/rules.json',encoding='utf-8-sig').read();print('\"pushes\"' in t)"` (NE root) | `True` | section missing |
| V2 | C3, C4, C5 | `dotnet run -c Release --no-build --project tools/EfSim -- lint ../NightExpeditions` | `0 error(s)`; warnings = W0 (new warnings listed and explained, else fixed) | bad syntax, missing text, locale parity |
| V3 | C3 | `rg -c '"push": "nerve"' ../NightExpeditions/ExpeditionFramework` | sum 21 (`combat.json` 3, `events.json` 16, `kit.json` 2) | a check missed or added |
| V4 | C5 | `python tools/rumour_keys.py` and `python tools/zoh_members.py` (NE root) | both pass as at base | text-key side effects |
| V5 | C6, C7 | `... -- run ../NightExpeditions --runs 4000 --digest --tally --checks` → `new-run.txt`; `python ../NightExpeditions/tools/matched.py ../NightExpeditions/sim.json new-run.txt ref-table.txt ref-digest.txt` | `all checks passed` in the run; `matched.py` exit 0, every reference row and digest identical, gate = G0; tally `pushes` > 0 only in the 6 new rows | any old row moving; pushes unused |
| V6 | C8 | `matched.py` output contains the "pusher gap (information)" block | present, 2 pairs | tool edit missing |
| V7 | C9 | ButcherHunt run → `new-bh.txt`; `git diff --no-index --stat base-bh.txt new-bh.txt` | no differences | add-on rows moved |
| V8 | C10 | `rg -n "Nerve" docs/rules.md docs/balance.md docs/testing.md docs/extending.md README.md` | ≥ 1 hit each | missing docs |
| V9 | builds | `dotnet build -c Release -p:InstallDir="<scratch>\\"` (NE root; plain and `-p:SelfTests=true`) | both succeed | packaging break |

### Judgment Checks

| Check | Covers | Why not deterministic |
|---|---|---|
| ja / zh lines read as native game text | C5 | Phrasing |
| In the game: the held check, the Nerve HUD part and `steady` read clearly | C1, C4 | Needs the running game; this plan must not install or launch. The user checks |
| The band verdict's wording in `balance.md` matches the numbers | C8 | Prose against a table |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|---|---|---|
| C1, C2 | V1, V2 | loads clean |
| C3 | V3 | 21 |
| C4, C5 | V2, V4 | parity clean |
| C6 | V5 | identical, gate = G0 |
| C7 | V5 | offered, tallied |
| C8 | V6, V8 | block and section present |
| C9 | V7 | identical |
| C10 | V8 | present |

---

## Rollback Plan

1. Before close: `projex-abandon`.
2. After merge: revert the squash commit. No save data or memory key is written by this plan, so nothing persists in players' saves.

---

## Notes

### Split verdict

`No split — heuristic tripped but steps tightly coupled (rationale: seven short steps, pack data in one scope; the push, its 21 call sites, its text and its sim rows are one deliverable, verified by one run).` Tiers are already split into the sibling plan because their verification is the opposite kind (every row moves).

### Risks

- **The table understates real players:** by design (Step 5 rationale). Mitigation: pusher rows, band rule, information gap, all in `balance.md`.
- **Prompt fatigue on `search`:** the most frequent pushed check. It asks only on a miss by ≤ current Nerve. If playtest says it nags, drop `search` from the list (one key).
- **`head_home` push makes leaving near-free:** home DC 4 fails on 1 to 3; all three are coverable with a full pool. Intended (a full pool saved for the exit is a choice), measured by `--checks` (`head_home` held / pushed) and the pusher rows' extracted column.
- **Tight-rooms / distance reshaping `fall_back`:** A2.

### Decisions for the user (defaults chosen; say if any should change before execution)

- Currency: a new **Nerve** pool rather than luck, alarm, health or a wound (table above).
- Pool 3, 1 per point short; refill: one pack of smokes, +1, once a night.
- Not tied to `game.luck`. Option: `3 + (game.luck >= 10 ? 1 : 0)`, with the sim's luck pinned to 0 in the pusher rows.
- The hidden luck rule (`night_base.luck`) stays. It is the one remaining invisible reroll; removing it or showing it is a separate balance change.
- Social checks stay binary.

### Open Questions

- None blocking.
