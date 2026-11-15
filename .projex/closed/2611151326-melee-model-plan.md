# Melee Model: melee die and hit bonus from the game's weapon facts

> **Status:** Complete
> **Completed:** 2026-11-15
> **Walkthrough:** 2611151326-melee-model-walkthrough.md
> **Log:** 2611151326-melee-model-log.md
> **Author:** Claude Opus 5.5 (plan)
> **Source:** Direct request — human goal 2026-11-15 ("a unified model combining these, with optional curated overrides or modification": size, shape/reach, price minor, category purity) + human decisions relayed by the orchestrator ("Plan with these" defaults)
> **Parent:** Orchestrator
> **Related Projex:** 2611131903-non-lethal-takedowns-plan.md (`stuns` / `non_lethal` reads kept) | 2611150100-foundry-matched-rows-plan.md (`tools/matched.py` gate, plan shape) | 2611150158-night-set-pieces-signoff-eval.md (sign-off sheet format, bands) | EF `2611150108-melee-weapon-facts` plan (EF repo; facts reported at EF `492d5cc`)
> **Worktree:** Yes — main checkout has 5 untracked `.projex` idea docs (leave them) and a stale `projex/sprint/2611122249-night-ledger` branch exists
> **Executor:** execute-projex (Sonnet), worktree mode, from NER `master` @ `09b1600` (or a later `.projex`-only commit)

---

## Summary

NER's melee numbers stop coming from EF's per-id table (`main.json` `sides`/`bonus`) and come from a model over the facts EF now reports on every weapon (`cells`, `reach`, `price`, `purposes`) plus one NER tag (`makeshift`). Four `values` in `rules.json`; `combat.json` melee action and `kit.json` auto-equip read them; two curated items in `item_stats`; sim kits carry measured facts; README gains a "Melee weapons" design section. No NER C#, no EF change.

```text
melee_price = item.price >= 256 ? 1 : item.price >= 32 ? 0 : -1
melee_sides = max(1, (item.ne_sides > 0 ? item.ne_sides : clamp((item.cells + 2 * item.reach + 2) / 3, 3, 12)) + item.ne_sides_adj)
melee_bonus = (item.ne_sides > 0 ? item.ne_bonus : clamp(1 - item.purposes - item.#makeshift + val.melee_price, -2, 2)) + item.ne_bonus_adj
melee_reach = run.rushing && item.reach >= 6 ? 1 : 0          (added to the melee check's mod)
```

**Dry run (planner, exact final files, EF `main` @ `492d5cc`, EfSim rebuilt once, `--no-build` after): all gates met.** `lint --strict` 0/0; 2000- and 4000-run sims exit 0 `all checks passed`; matched Foundry KO − Annex KO **+3.65** (2000) / **+3.69** (4000), bar +3.0 (reference +3.98 / +3.88). Rows byte-identical (table + digest + tally): the 2 rows that never swing a knife and all 6 `pack_baton` rows. Only knife-only Sump rows move > 3 pp (Sump knife careful clear +5.6/+5.9; Sump knife greedy clear +14.3/+13.2, KO −9.9/−7.0 at 2000/4000). Probe: model numbers == curated numbers for all 13 game weapons (digest-equal), reach refund and both orderings live.

**Scope:** `ExpeditionFramework/rules.json`, `ExpeditionFramework/combat.json`, `ExpeditionFramework/kit.json`, `sim.json`, `README.md`.
**Estimated Changes:** 5 files; +103/−32 lines (`git diff --stat` of the dry run: rules 15, combat 6, kit 2, sim 18, README 94).

---

## Objective

### Problem / Gap / Need

Melee damage is a hand-kept id table in EF (`main.json` `item_stats`: `sides`, `bonus`, `stuns`); a weapon from another mod gets EF's flat `#melee` `sides: 4`, bonus 0. The human wants one model: bigger is better, longer reach is better, price a minor term, a pure weapon better than a multi-use one, with optional curated overrides/adjusts. EF `492d5cc` now reports the facts (`docs/items.md` § What the game reports); NER turns them into combat numbers in data, as `gun_damage`/`shot_mod` already do for guns.

Second gap: the sim kits' `combat_knife` carries `props: { "sides": 4 }`, so ef-sim plays a d4 +1 knife while the game plays EF's d6 +1. With measured facts as kit props, both play the model's d5 +1.

### Success Criteria

1. The 5 files at the code commit equal the planned files in `<dryrun>/new/NightExpeditionsReborn/` byte-for-byte (sha256 table in § Expected Results; CRLF worktree form).
2. `git -C <work-root> diff --name-only 09b1600..HEAD -- . ':(exclude).projex'` lists exactly those 5 files.
3. `lint --strict` → `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`, exit 0.
4. `run --runs 2000 --digest --tally` and `run --runs 4000 --digest --tally` exit 0, last check line `ef-sim night_expeditions_reborn: all checks passed`, output sha256 = dry run.
5. `tools/matched.py` exit 0 with `gate: … PASS` at both run counts; expected +3.65 / +3.69.
6. Against the reference (`09b1600`), rows 4, 12, 28, 29, 30, 49, 50, 51 are byte-identical (table, digest, tally) at 2000 and 4000 runs.
7. Probe on the committed data: every game weapon's model digest equals its curated-twin digest; reach-5 crowbar digest differs from reach-6; weak-kitchen order digest equals model, strong-kitchen differs; equip probe weak == weak2 ≠ strong.
8. README has `## Melee weapons` (formulas, curated-number rules, per-weapon table) and the updated testing, balance and differences text.
9. Main checkout untouched: `git -C <repo-root> status --porcelain` shows the same 5 `??` idea docs, nothing else.
10. Execution log carries the sign-off sheet (§ Sign-off Sheet) with the measured numbers, for the human.

### Out of Scope

- EF changes (its `main.json` table stays as the base layer; NER simply doesn't read `sides`/`bonus`). NER C#.
- Enemy melee, fists/gun butt (`gun_butt` keeps `swing_hit` sides 3 and `val.melee_mod - 1`; it has no `item`).
- `stuns` values (EF's, read unchanged) and `non_lethal` tags (unchanged).
- Re-tuning any `expect` block or other balance; new sim rows; in-game play-testing (judgment, human's call).
- Reseed sweeps of the matched gate (the README keeps the pre-model reseed claim, labelled as such).

---

## Context

### Placeholders: the executor fills each before running anything

| Placeholder | Value |
|---|---|
| `<repo-root>` | NER main checkout (`NightExpeditionsReborn`), on `master` |
| `<work-root>` | Worktree `projex-worktree` creates for `projex/2611151326-melee-model` (`<repo-root>/.projexwt/2611151326-melee-model`) |
| `<ef>` | EF repo (`ExpeditionFramework`), `main` @ `492d5cc`, EfSim built (Release) at that commit |
| `<scratch>` | Orchestration scratchpad root from the handoff (holds `melee/`) |
| `<dryrun>` | `<scratch>/melee/plan-dryrun` — planner's dry run. **Read only.** `ref/` = `09b1600` copy, `new/` = planned files, `probe/` + `probe2/` = probe sim.json files, `*.txt` = outputs, `compare.py`, `apply.py`, `readme.py`, `planned.diff` |
| `<out>` | `<scratch>/melee/exec` — executor evidence (create it) |
| `{projex-scripts}` | Folder holding the projex `SKILL.md` |

### Current State (verified at `09b1600`)

- `rules.json` `item_stats`: only `tazer`, `stun_baton`, `stun_gun` → `tags: ["non_lethal"]` (lines 27–31). `values.melee_mod` = `"val.sick - (!run.close || run.rushing ? 2 : 0)"` (line 53, last value, no trailing comma).
- `combat.json` melee interaction (lines 196–214): `uses.order` `"-item.sides - item.bonus"` (204), check `mod` `"item.bonus + val.melee_mod"` (208), success `swing_hit` `sides: "item.sides"` (210). `start_swing` (47–54) sets `run.rushing = !run.close` then `run.close = 1` in `do`, before the check, so at check time the −2 applies exactly when rushing. `gun_butt` (215–238) reads no item.
- `kit.json` line 180: auto-equip `order` `"item.#firearm ? (item.#has_rounds ? 0 : 1000) - item.firepower : 10000 - item.sides - item.bonus"`.
- Nothing else in NER reads `item.sides`/`item.bonus` (grep `item\.sides|item\.bonus` over `ExpeditionFramework/ sim.json src/`).
- `sim.json`: 8 kits carry `combat_knife` with `props: { "sides": 4 }` (handmade, smg, smg-5med, smg-nomed, shotgun, knife, random1, random2; random0 has none); `pack_baton` (fictional, `non_lethal`) `props: { "sides": 6, "bonus": 2 }`. 57 rows. ef-sim layers kit props over `item_stats` (EF `main.json` included), kit winning (EF `docs/testing.md` § Kits), so today's sim knife is d4 +1, the game's d6 +1.
- EF facts (`src/Game/ItemReader.cs` `ReadFacts`): set after `item_stats`, so they win in the game. Game item types become no tags (only `weapon`, `melee`/`firearm`, `in_hand`, `has_rounds`), so `#makeshift`/`#junk` don't exist → NER marks them per id. `kinds` counts MAKESHIFT, JUNK, CONTRABAND, MIDLINE alike, so it can't isolate makeshift; `purposes` counts major types only (TOOL, HOUSEHOLD_GOOD, …).
- EF `docs/expressions.md` § Functions: `min`, `max`, `clamp`, `dice`, no `round`, no `log2`. Whole numbers; `/` truncates. `val.NAME` is evaluated where read, with that place's `item` (§ Named values) — the probe confirms it in `uses.order` and `equip.order`.
- Files: LF in the index, CRLF in checkouts (`core.autocrlf=true`); the planned files in `<dryrun>/new/` are CRLF (made from `git archive` + EOL-preserving edits) and match the worktree form, so a plain `cp` is byte-exact.

### Measured facts (game, EF `492d5cc` debug "log melee weapon facts")

| id | cells | reach | breadth | price | kinds | purposes | types | EF table today |
|---|---|---|---|---|---|---|---|---|
| glass_shard_shiv | 3 | 3 | 1 | 8 | 2 | 0 | MAKESHIFT, JUNK | d3 +0 |
| box_cutter | 4 | 4 | 1 | 28 | 2 | 2 | TOOL, HOUSEHOLD_GOOD | d3 +0 |
| skinning_knife | 4 | 4 | 1 | 100 | 0 | 0 | | d4 +1 |
| kitchen_knife | 5 | 5 | 1 | 45 | 1 | 1 | HOUSEHOLD_GOOD | d4 +0 |
| combat_knife | 5 | 5 | 1 | 75 | 0 | 0 | | d6 +1 |
| pipe_weapon | 6 | 5 | 2 | 15 | 2 | 0 | MAKESHIFT, JUNK | d6 −1 |
| crowbar | 6 | 6 | 1 | 75 | 1 | 1 | TOOL | d6 +0 |
| hatchet | 6 | 4 | 2 | 55 | 1 | 1 | TOOL | d8 +0 |
| tazer | 6 | 3 | 2 | 100 | 0 | 0 | | d3 +0 stuns |
| stun_baton | 6 | 6 | 1 | 165 | 1 | 0 | CONTRABAND | d4 +1 stuns |
| kitchen_cleaver | 8 | 5 | 2 | 65 | 1 | 1 | HOUSEHOLD_GOOD | d6 +0 |
| combat_machete | 9 | 9 | 1 | 185 | 0 | 0 | | d8 +1 |
| stun_gun | 10 | 4 | 3 | 250 | 1 | 0 | WEAPON, MIDLINE (melee via EF `item_stats` tag) | d3 +1 stuns |

No sprite is diagonal (every breadth ≤ 3, shapes in the raw log), so `reach` is the long side as the human assumed.

### The model (design decisions)

**Die (`sides`) ← size + reach.** `(cells + 2 * reach + 2) / 3` = rounded weighted mean, reach counted twice ("longer in any direction is better reach"), clamped 3–12 (3 = fists; a facts-less item reads 0 facts → d3). Chosen by exhaustive fit of `(a*cells + b*reach + k) / d` (a, b 0–3, k −4–6, d 1–4) against today's die for the 10 non-stun weapons: best total error was 6 (`(3 * cells + 6) / 4`, cells only — ignores reach, rejected); best using both facts was 7: `(2c + r + 2)/3` and `(c + 2r + 2)/3`. The reach-weighted one wins on the human's "shape" criterion and keeps the cleaver at d6 (the other gives d7). `(c + r)/2` scored 8.

**Bonus ← purity + price.** `1 − purposes − makeshift + melee_price`, clamped −2…2. Base 1 = a pure weapon at an ordinary price hits +1 (skinning knife, combat knife, machete today). −1 per real other use (`purposes`: tool, household). −1 for the makeshift/junk grade (`makeshift` tag). Contraband/midline: nothing (`kinds` not read). Price: log-scaled brackets (no `log2`): −1 under 32, +1 from 256, else 0 — one step per factor of 8 around ~90 credits; minor by construction (±1, and no vanilla weapon reaches +1).

**Reach softens the rush.** Rushing costs 2 to hit (`melee_mod`); `melee_reach` gives 1 back with reach ≥ 6 (crowbar, stun baton, machete; knives ≤ 5 must close fully). Melee action only: `gun_butt` has no item and keeps −2. Threshold 6 = the shortest non-knife length; the effect is one point, never more than the penalty. Probe: crowbar reach 6 vs the same crowbar forced to reach 5 → digests differ (24.6% vs 23.0% clear at 500 runs). No committed row carries a reach-6 weapon, so the balance table can't show it (sign-off item).

**Overrides — NER-only prop names.** EF's `main.json` gives every `#melee` `sides` (4 by default), so "has `sides`" can't signal curation; the model never reads `sides`/`bonus`. `ne_sides > 0` = curated: the weapon uses `ne_sides` and `ne_bonus` (unset → 0) verbatim. `ne_bonus` can't switch itself on: an unset prop reads 0, which is also a legal bonus, and a third flag prop is more surface than needed; `ne_sides` (never legally 0) switches both. `ne_sides_adj` / `ne_bonus_adj` add after either path (unset → 0, harmless). Props live in any pack's `item_stats` (they merge; later pack wins), so another mod can curate its own weapon. Another mod's weapon without them gets model numbers from its facts.

**Curated items (2).** `hatchet` `ne_sides_adj: 3` (model d5 → d8: heavy head is mass the outline doesn't show; adjust rather than override so it still tracks the model). `stun_gun` `ne_sides: 3, ne_bonus: 1` (model d6 +1 → d3 +1: a 10-cell device whose bulk is battery and grip, not a striking edge; it is not a MELEE_WEAPON in the game at all). Every other weapon takes the model.

### Fit per weapon: model vs today

| id | model die | model bonus | curated | final | today (EF table) | Δ die | Δ bonus | mean hit today → final | rush refund |
|---|---|---|---|---|---|---|---|---|---|
| glass_shard_shiv | d3 | −1 | – | d3 −1 | d3 +0 | 0 | −1 | 2.0 → 2.0 | – |
| box_cutter | d4 | −2 | – | d4 −2 | d3 +0 | +1 | −2 | 2.0 → 2.5 | – |
| skinning_knife | d4 | +1 | – | d4 +1 | d4 +1 | 0 | 0 | 2.5 → 2.5 | – |
| kitchen_knife | d5 | 0 | – | d5 +0 | d4 +0 | +1 | 0 | 2.5 → 3.0 | – |
| combat_knife | d5 | +1 | – | d5 +1 | d6 +1 | −1 | 0 | 3.5 → 3.0 | – |
| pipe_weapon | d6 | −1 | – | d6 −1 | d6 −1 | 0 | 0 | 3.5 → 3.5 | – |
| crowbar | d6 | 0 | – | d6 +0 | d6 +0 | 0 | 0 | 3.5 → 3.5 | +1 |
| hatchet | d5 | 0 | `ne_sides_adj` 3 | d8 +0 | d8 +0 | 0 | 0 | 4.5 → 4.5 | – |
| tazer | d4 | +1 | – | d4 +1 | d3 +0 | +1 | +1 | 2.0 → 2.5 | – |
| stun_baton | d6 | +1 | – | d6 +1 | d4 +1 | +2 | 0 | 2.5 → 3.5 | +1 |
| kitchen_cleaver | d6 | 0 | – | d6 +0 | d6 +0 | 0 | 0 | 3.5 → 3.5 | – |
| combat_machete | d9 | +1 | – | d9 +1 | d8 +1 | +1 | 0 | 4.5 → 5.0 | +1 |
| stun_gun | d6 | +1 | `ne_sides` 3, `ne_bonus` 1 | d3 +1 | d3 +1 | 0 | 0 | 2.0 → 2.0 | – |
| pack_baton (sim only: 6, 5, price 300) | d6 | +2 | – | d6 +2 | d6 +2 (old kit props) | 0 | 0 | 3.5 → 3.5 | – |

Exact: 6 of 13 game weapons (skinning knife, pipe, crowbar, cleaver; hatchet and stun gun via curation). One number off by one: kitchen knife (die +1), combat knife (die −1), machete (die +1), shiv (bonus −1: junk and 8 credits). Both off by one: tazer (+1/+1). Larger: box cutter (die +1, bonus −2: two other uses, by design), stun baton (die +2: a 6-long club; sign-off item). Kitchen vs combat knife share a shape, so they share a die; purity and price separate them on bonus (+0 vs +1).

### Key Files

| File | Role | Change Summary |
|---|---|---|
| `ExpeditionFramework/rules.json` | Item stats, values | +3 `item_stats` entries, stun_gun curated; +4 model values + 2 comments |
| `ExpeditionFramework/combat.json` | Melee action | order, mod, `swing_hit` sides → model values |
| `ExpeditionFramework/kit.json` | Run-start auto-equip | melee half of `order` → model values |
| `sim.json` | ef-sim kits | 8 `combat_knife` props → measured facts; `pack_baton` props → facts |
| `README.md` | Pack docs | `## Melee weapons` section; files table, non-lethal, testing, balance, Foundry/Annex, differences text |

### Dependencies

- **Requires:** EF `492d5cc` (facts) deployed; EfSim built at `492d5cc` (`<ef>/tools/EfSim/bin/Release/`); `<dryrun>` present; Python 3 (`python`, 3.11 in the dry run).
- **Blocks:** human balance sign-off of the melee move.

### Constraints

- **Never build any csproj except EfSim.** Building NER or EF installs into the live game. Sims via `dotnet run -c Release --no-build --project tools/EfSim -- …` from `<ef>`, strictly one at a time (2000 runs ≈ 2.5 min, 4000 ≈ 5 min, 57 rows).
- Commits via `{projex-scripts}/stage-n-commit.sh` from Git Bash, explicit paths. Hook blocks `--amend`, branch deletion, `stash drop`, bulk staging. Commit messages need a body, no bare labels ("C1", "V6"), end with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- Do not touch `<repo-root>`'s untracked idea docs or the stale `projex/sprint/2611122249-night-ledger` branch.
- Source hygiene: the two new `rules.json` comments are planned verbatim; no projex ids/labels in data.

### Assumptions

- EfSim output never prints the pack path (checked: no `plan-dryrun`/`Temp` string in any dry-run output), so worktree runs are byte-comparable to scratch runs. V4/V5 confirm.
- The EfSim binary is built at EF `492d5cc` (rebuilt by the planner; `git -C <ef> status --porcelain` empty). If `<ef>` HEAD differs, stop.
- Rebuilt EfSim reproduces the committed balance: reference 4000-run matched means 39.07 / 42.95 / 23.42 / 20.33 equal README's 39.1 / 43.0 / 23.4 / 20.3. (README's main balance table was already partly stale before this plan, e.g. Annex SMG pushing 30 vs 31.2 measured; Step 3 rewrites it from the new 4000 run.)
- In the game EF sets facts after `item_stats`, so `ne_*` props (not facts) are never masked; `ne_*` are new names nothing else uses (grep over EF and NER: none).

### Impact Analysis

- **Direct:** the 5 files.
- **Adjacent:** every NER fight with a melee weapon; which melee weapon swings when two are in hand; which weapon auto-equips at run start (model order replaces `sides`/`bonus` order). Stun weapons' soft hits keep `item.#non_lethal || item.stuns`.
- **Downstream:** other packs: their melee weapons now get model numbers (their `sides`/`bonus` in `item_stats` stop mattering to NER); they curate through `ne_*`. README's "melee items also need `melee` and `sides`" advice changes accordingly. EF's own `main.json` melee action (`1d6 + item.bonus`) is not NER's and is untouched.

---

## Implementation

### Overview

Copy the planned files from the dry run (hash-checked), commit the model and wiring, the sim kits and the README separately, then run the gates and compare with the dry run byte-for-byte. Fallback if `<dryrun>` is missing: apply the before/after blocks below by hand (they are the whole change, except README text, given in full in Step 3); hashes must still match.

### Step 0: Worktree and preflight

**Objective:** `<work-root>` on `projex/2611151326-melee-model` from `master`; tools verified. (execute-projex creates the worktree itself; skip that line if it already has.)
**Confidence:** High
**Depends on:** None

```bash
git -C <repo-root> rev-parse --abbrev-ref HEAD           # master
git -C <repo-root> log -1 --format=%h                    # 09b1600 or a later .projex-only commit
git -C <repo-root> diff --quiet 09b1600 -- ExpeditionFramework sim.json README.md tools && echo base-ok
{projex-scripts}/projex-worktree.sh <repo-root> projex/2611151326-melee-model master   # record path as <work-root>
git -C <ef> rev-parse --short HEAD                        # 492d5cc
git -C <ef> status --porcelain                            # empty
mkdir -p <out>
git -C <repo-root> status --porcelain > <out>/main-status-before.txt   # 5 '??' .projex idea docs
```

**Verification:** `base-ok`; EF `492d5cc` clean. If EfSim was rebuilt since the dry run at another EF commit, stop.
**If this fails:** stop and report; nothing changed.

---

### Step 1: Model values, curated items, melee and equip wiring

**Objective:** `rules.json`, `combat.json`, `kit.json` = planned.
**Confidence:** High
**Depends on:** Step 0
**Do-Projex:** Encouraged

**Files:** `ExpeditionFramework/rules.json`, `ExpeditionFramework/combat.json`, `ExpeditionFramework/kit.json`

```bash
for f in ExpeditionFramework/rules.json ExpeditionFramework/combat.json ExpeditionFramework/kit.json; do cp "<dryrun>/new/NightExpeditionsReborn/$f" "<work-root>/$f"; done
git -C <work-root> diff --stat
```

Expected stat: `combat.json | 6`, `kit.json | 2`, `rules.json | 15`; `3 files changed, 17 insertions(+), 6 deletions(-)` (counts lines; check against V1 hashes, not the stat, if they disagree).

**Changes** — `rules.json` `item_stats`, before:

```json
  "item_stats": {
    "tazer": { "tags": ["non_lethal"] },
    "stun_baton": { "tags": ["non_lethal"] },
    "stun_gun": { "tags": ["non_lethal"] }
  },
```

After (the two `//` lines go directly above `"item_stats"`, after the existing non-lethal comment):

```json
  // makeshift marks the game's MAKESHIFT/JUNK grade, which the game reports to no tag or fact. ne_sides (with ne_bonus)
  // replaces the melee model's numbers; ne_sides_adj and ne_bonus_adj add to them. See README "Melee weapons".
  "item_stats": {
    "tazer": { "tags": ["non_lethal"] },
    "stun_baton": { "tags": ["non_lethal"] },
    "stun_gun": { "tags": ["non_lethal"], "ne_sides": 3, "ne_bonus": 1 },
    "glass_shard_shiv": { "tags": ["makeshift"] },
    "pipe_weapon": { "tags": ["makeshift"] },
    "hatchet": { "ne_sides_adj": 3 }
  },
```

`rules.json` `values`, before (last entry):

```json
    "melee_mod": "val.sick - (!run.close || run.rushing ? 2 : 0)"
```

After:

```json
    "melee_mod": "val.sick - (!run.close || run.rushing ? 2 : 0)",
    // The melee model reads the game's facts, never item.sides or item.bonus: the framework gives every melee weapon
    // sides, so a curated number has to be NER's own ne_sides. Size and reach set the die, purity and price the bonus.
    "melee_price": "item.price >= 256 ? 1 : item.price >= 32 ? 0 : -1",
    "melee_sides": "max(1, (item.ne_sides > 0 ? item.ne_sides : clamp((item.cells + 2 * item.reach + 2) / 3, 3, 12)) + item.ne_sides_adj)",
    "melee_bonus": "(item.ne_sides > 0 ? item.ne_bonus : clamp(1 - item.purposes - item.#makeshift + val.melee_price, -2, 2)) + item.ne_bonus_adj",
    "melee_reach": "run.rushing && item.reach >= 6 ? 1 : 0"
```

`combat.json` melee interaction, three lines, before → after:

```json
-          "uses": { "select": { "all": ["#melee", "#in_hand"] }, "order": "-item.sides - item.bonus", "limit": 1 },
+          "uses": { "select": { "all": ["#melee", "#in_hand"] }, "order": "-val.melee_sides - val.melee_bonus", "limit": 1 },
-            "die": 20, "mod": "item.bonus + val.melee_mod", "dc": "val.defense", "fail_at": 1,
+            "die": 20, "mod": "val.melee_bonus + val.melee_mod + val.melee_reach", "dc": "val.defense", "fail_at": 1,
-            "success": [ { "swing_hit": { "sides": "item.sides", "stuns": "item.stuns", "soft": "item.#non_lethal || item.stuns" } } ],
+            "success": [ { "swing_hit": { "sides": "val.melee_sides", "stuns": "item.stuns", "soft": "item.#non_lethal || item.stuns" } } ],
```

`kit.json` auto-equip, before → after:

```json
-              "order": "item.#firearm ? (item.#has_rounds ? 0 : 1000) - item.firepower : 10000 - item.sides - item.bonus",
+              "order": "item.#firearm ? (item.#has_rounds ? 0 : 1000) - item.firepower : 10000 - val.melee_sides - val.melee_bonus",
```

**Rationale:** model as named values (gun pattern: `gun_damage`, `shot_mod`), read in all three places that rank or roll a melee weapon, so ranking and damage agree. `stuns` and the soft rule are untouched (human decision). `melee_reach` is separate from `melee_mod` because `gun_butt` shares `melee_mod` and has no item.

**Verification:** V1 (3 of 5 hashes), V3.
**If this fails:** `git -C <work-root> checkout -- ExpeditionFramework/` and re-copy.

Commit:

```bash
{projex-scripts}/stage-n-commit.sh <work-root> - "--message-file <out>/msg-model.txt" ExpeditionFramework/rules.json ExpeditionFramework/combat.json ExpeditionFramework/kit.json
```

`<out>/msg-model.txt`:

```text
feat(combat): melee die and to-hit from the game's weapon facts

- melee_sides: (cells + 2 * reach + 2) / 3, kept 3 to 12
- melee_bonus: 1 - purposes - makeshift + price step, kept -2 to 2;
  price step -1 under 32 credits, +1 from 256
- melee_reach: a reach of 6 or more gives back 1 of the rush penalty
- ne_sides/ne_bonus replace the model, ne_sides_adj/ne_bonus_adj add;
  hatchet +3 sides, stun gun kept at d3 +1
- glass shiv and lead pipe tagged makeshift
- melee action and run-start equip rank and roll by the model

Projex: 2611151326-melee-model-plan.md
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
```

---

### Step 2: Sim kits carry measured facts

**Objective:** `sim.json` = planned.
**Confidence:** High
**Depends on:** Step 1
**Do-Projex:** Encouraged

**Files:** `sim.json`

```bash
cp "<dryrun>/new/NightExpeditionsReborn/sim.json" "<work-root>/sim.json"
git -C <work-root> diff --stat -- sim.json      # sim.json | 18, 9 insertions(+), 9 deletions(-)
```

**Changes:** 8 lines (kits handmade, smg, smg-5med, smg-nomed, shotgun, knife, random1, random2), before → after:

```json
-        { "id": "combat_knife", "tags": ["melee", "weapon", "in_hand"], "props": { "sides": 4 } }
+        { "id": "combat_knife", "tags": ["melee", "weapon", "in_hand"], "props": { "cells": 5, "reach": 5, "breadth": 1, "price": 75, "kinds": 0, "purposes": 0 } }
```

(`random2`'s line keeps its trailing comma.) `pack_baton`:

```json
-        { "id": "pack_baton", "tags": ["melee", "weapon", "in_hand", "non_lethal"], "props": { "sides": 6, "bonus": 2 } }
+        { "id": "pack_baton", "tags": ["melee", "weapon", "in_hand", "non_lethal"], "props": { "cells": 6, "reach": 5, "breadth": 2, "price": 300, "kinds": 0, "purposes": 0 } }
```

**Rationale:** a kit item has no shape or price (EF `docs/testing.md` § Kits), so facts must be props for the sim to play the game's numbers. `sides: 4` removed: the model ignores it, and leaving it would mislead. `pack_baton` stands in for another pack's weapon; facts chosen so the model reads exactly its old d6 +2, which makes its 6 rows a byte-identical regression check of the model path (dry run: identical).

**Verification:** V1, V4, V6.
**If this fails:** `git -C <work-root> checkout -- sim.json`.

Commit: `{projex-scripts}/stage-n-commit.sh <work-root> - "--message-file <out>/msg-sim.txt" sim.json`, message:

```text
test(sim): kits carry the combat knife's measured weapon facts

The combat knife in every kit carries the facts the game reports for
it (5 cells, reach 5, breadth 1, price 75), so ef-sim swings the same
d5 +1 as the game instead of the old d4 +1 kit prop. pack_baton
carries facts the model reads as its old d6 +2.

Projex: 2611151326-melee-model-plan.md
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
```

---

### Step 3: README design section and measured numbers

**Objective:** `README.md` = planned.
**Confidence:** High
**Depends on:** Step 2 (numbers come from the dry run of the Step 1–2 files)
**Do-Projex:** Encouraged

**Files:** `README.md`

```bash
cp "<dryrun>/new/NightExpeditionsReborn/README.md" "<work-root>/README.md"
git -C <work-root> diff --stat -- README.md     # README.md | 94
```

**Changes** (full text in `<dryrun>/readme.py`, which applied them; unified diff in `<dryrun>/planned.diff`):

1. Files table: `rules.json` → "Item groups, item stats, shared values (the melee model among them) and effects, statuses".
2. New `## Melee weapons` before `## Non-lethal takedowns`: the four values as a table (formula, meaning); `purposes` / `makeshift` / contraband / midline / stun rules; curated numbers (`ne_sides` + `ne_bonus` replace, `*_adj` add) and why `sides`/`bonus` aren't read and why `ne_sides` switches both; tie rule (higher die + bonus swings); the 13-weapon table (cells/reach, price, other uses, NER, framework's table); hatchet and stun gun reasons; facts measured with the debug panel's "Expeditions: log melee weapon facts".
3. "Making an item non-lethal from another pack": "(melee items also need `melee` and `sides`)" → "(an item the game doesn't type as a melee weapon also needs `melee`; its die and bonus come from its facts, see Melee weapons)".
4. Testing: kits' combat knife carries its facts as props and swings d5 +1 as in the game; `pack_baton`'s facts (6 cells, reach 5, price 300) read as d6 +2.
5. Balance table rewritten from the new 4000-run output, rounded to the nearest 0.5 (rows 4/14, 3/13, 6/16, 7/17, 5/15, 8/18, 9/19); "43 and 64 against 36 and 58"; new paragraph: knife was d4 +1 in the sim vs d6 +1 in the game, now d5 +1 both; Sump knife careful clears 18% (12%), pushing 38% / 36% KO (25% / 43%); at 4000 runs gun rows move < 3 pp; the two never-swing rows unchanged.
6. Foundry against the Annex: weak kits "12 to 51%"; table 39.2 / 42.9 / 23.4 / 20.4 and 32.3 / 37.0 / 25.8 / 22.2; "3.7 points more and clears 3.0 points less … by 0.3 (the carried random row) to 8.2 (handmade, careful) … about 0.3 to 1 point"; gate "+3.65 at 2000 runs and +3.69 at 4000 with the melee model; before it, +3.9 to +4.1 …".
7. Differences from the original: new bullet on facts-based melee numbers and the long-weapon rush.

**Rationale:** the model's rationale (rejected `sides` signal, the bonus flag problem, the two curated reasons) must live in a shipped doc; `rules.json` comments point there.

**Verification:** V1, judgment J1.
**If this fails:** `git -C <work-root> checkout -- README.md`.

Commit: `{projex-scripts}/stage-n-commit.sh <work-root> - "--message-file <out>/msg-readme.txt" README.md`, message:

```text
docs(readme): melee weapons section and re-measured balance

New Melee weapons section: the four model values, curated numbers
(ne_sides/ne_bonus replace, ne_sides_adj/ne_bonus_adj add) and why
sides and bonus aren't read, and every game weapon's numbers. The
balance and Foundry tables are re-measured at 4000 runs with the
model; the knife rows moved, gun rows by under 3 points.

Projex: 2611151326-melee-model-plan.md
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
```

---

### Step 4: Gates, comparison with the dry run, sign-off sheet

**Objective:** run the Deterministic Suite on the committed tree; write evidence and the sign-off sheet into the execution log.
**Confidence:** High
**Depends on:** Steps 1–3
**Verify-Projex:** Encouraged

Run V1–V11 in order (sims one at a time). Copy the § Sign-off Sheet into the execution log with the measured numbers (they must equal § Expected Results; if any differs, stop and report instead of editing numbers).

**If this fails:** a hash mismatch on V1 → re-copy the file; on V4/V5 with V1 passing → environment drift (EfSim binary or EF commit): stop and report. Gate failure (V6/V7 FAIL) with matching hashes is impossible; with differing hashes, stop — remedy is the human's.

---

## Verification Plan

`E="cd <ef> && dotnet run -c Release --no-build --project tools/EfSim --"`; `W=<work-root>`; `P=<dryrun>`.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | SC1 / Steps 1–3 | `cd $W && sha256sum README.md sim.json ExpeditionFramework/rules.json ExpeditionFramework/combat.json ExpeditionFramework/kit.json` | the 5 hashes in § Expected Results | wrong copy, EOL conversion |
| V2 | SC2 | `git -C $W diff --name-only 09b1600..HEAD -- . ':(exclude).projex'` | exactly `ExpeditionFramework/combat.json`, `ExpeditionFramework/kit.json`, `ExpeditionFramework/rules.json`, `README.md`, `sim.json` | stray edits |
| V3 | SC3 | `$E lint $W --strict` | `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`, exit 0 | bad expression, unknown tag |
| V4 | SC4, SC6 | `$E run $W --runs 2000 --digest --tally > <out>/run-2000.txt; echo $?` then `sha256sum <out>/run-2000.txt` | exit 0; `ef-sim night_expeditions_reborn: all checks passed`; sha256 `8c9959f8…49f8` (= `$P/new-2000.txt`) | behaviour drift, failed expect |
| V5 | SC4, SC6 | same with `--runs 4000` → `<out>/run-4000.txt` | exit 0; all checks passed; sha256 `a23b3e97…40cf` (= `$P/new-4000.txt`) | as V4 |
| V6 | SC5 | `python $W/tools/matched.py $W/sim.json <out>/run-2000.txt > <out>/matched-2000.txt; echo $?` | exit 0; `gate: matched Foundry KO - Annex KO = +3.65 pp, bar +3.0: PASS`; file = `$P/new-matched.txt` (sha256 `922e47ff…195b`) | gate regression |
| V7 | SC5 | same on `run-4000.txt` → `matched-4000.txt` | exit 0; `+3.69 pp … PASS`; = `$P/new-4000-matched.txt` (`bd622254…2316`) | as V6 |
| V8 | SC6 | `python $P/compare.py $P/ref-2000.txt <out>/run-2000.txt 3` and `… $P/ref-4000.txt <out>/run-4000.txt 3` | last two lines: `identical rows (table+digest+tally): [4, 12, 28, 29, 30, 49, 50, 51]`; `rows moving > 3.0 pp: [10, 13, 20]` (2000) / `[10, 20]` (4000) | a never-swing row moving; pack_baton not reproducing |
| V9 | SC7 | `mkdir -p <out>/probe && cp -r $W <out>/probe/NightExpeditionsReborn && cp $P/probe/NightExpeditionsReborn/sim.json <out>/probe/NightExpeditionsReborn/sim.json && $E run <out>/probe/NightExpeditionsReborn --digest > <out>/probe.txt` | exit 0; sha256 `a29488d7…0b20` (= `$P/probe.txt`): digest pairs 0/1 … 24/25 equal; 12 ≠ 26; 27 = 28; 27 ≠ 29 | model ≠ hand-computed table; refund or order dead |
| V10 | SC7 | as V9 with `$P/probe2/…/sim.json` → `<out>/probe2/…`, `<out>/probe2.txt` | exit 0; sha256 `3bb016f6…f0e5`; digest 0 = 1 ≠ 2 | equip order not reading the model |
| V11 | SC9 | `git -C <repo-root> status --porcelain \| diff - <out>/main-status-before.txt` | no output | main checkout touched |

V9/V10: `cp -r` of the worktree also copies its `.git` pointer file and `.projex/`; ef-sim ignores both. The probe copies live under `<out>`, outside the worktree; delete them after.

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1: README Melee weapons section reads correctly and matches the formulas in `rules.json` | SC8 | prose quality |
| J2 (human, optional): in game, debug kit → a fight with crowbar and combat knife; hits land and the log names the weapon | SC4 (game side) | needs the game; ef-sim models no real inventory |
| J3 (human): sign-off of the balance move | SC10 | design judgment |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| SC1 | V1 | 5 hashes match |
| SC2 | V2 | 5 paths |
| SC3 | V3 | 0/0 |
| SC4 | V4, V5 | exit 0, all checks passed, hashes match |
| SC5 | V6, V7 | PASS +3.65 / +3.69 |
| SC6 | V8 | 8 identical rows |
| SC7 | V9, V10 | probe hashes match |
| SC8 | V1, J1 | section present |
| SC9 | V11 | empty diff |
| SC10 | Step 4 | sheet in execution log |

---

## Expected Results (planner dry run)

Reference = `09b1600` copy at `<dryrun>/ref/` (files byte-identical to the main checkout, checked), EfSim rebuilt at EF `492d5cc`. Rebuilt EfSim reproduces README's committed matched table (39.07/42.95/23.42/20.33 → 39.1/43.0/23.4/20.3).

**Planned file hashes (sha256, CRLF):**

| File | sha256 |
|---|---|
| `README.md` | `47004337b81cf85d92a3f9e20f601de9aa590998951ff14e27d5c8b8e83421e6` |
| `sim.json` | `b45bbb9bd6a19eb9172375f9dd48eca1312eb03450cc39bdd9d5ee562e6a1ccb` |
| `ExpeditionFramework/rules.json` | `19986206d62031cf976422365f427e9d70306b849bf17031c10588d38456e5c6` |
| `ExpeditionFramework/combat.json` | `2fe67f17e7ecb0ab7865ff0286cc827907c6060b181f7079b27f1d3420d591d5` |
| `ExpeditionFramework/kit.json` | `52c8a76be82171deea12d73c9b463acc9eb0cf63d994f56b9a0230b7bec6c738` |

**Output hashes:** `new-2000.txt` `8c9959f80e012da12eb1a45836fe6f32ea426562914b60b6159af2f4320c49f8` | `new-4000.txt` `a23b3e974683ef4819a1ec15ffab926c2225fc7c1dd7f49ed978ebaabfe840cf` | `new-matched.txt` `922e47ffec3ef408e7abb1a0c19b5bc84bd70fb24d85513d8e4e55bb7b59973e` | `new-4000-matched.txt` `bd622254020fe97cc61c1baf2149d698f610eb6cc08a714e7422a73bffe82316` | `probe.txt` `a29488d708948bf6382ace1398ce5e58c86a6d556c798133815f0cacc6900b20` | `probe2.txt` `3bb016f65579650df065359719f34289742c2aecb882fe5ca3fcf4a56ee6f0e5`. Reference: `ref-2000.txt` `1e5e8ba9f3f3dc882fc85e28a47139629e571ac41b727a51e5450e0d5179539d`, `ref-4000.txt` `23f32e43b6649b7f3cc7ed74c33d5364d431f567a2ee5d0fe9065749f47c187d`.

Lint 0/0. Both sims exit 0, `all checks passed`, WARN lines identical to reference (the same `never picked an option` set).

**Matched gate:** reference +3.98 (2000) / +3.88 (4000) → model **+3.65 / +3.69**, PASS. Per pair at 4000 all 20 positive, +0.3 (`runs[27]/[48]`) to +8.2 (`runs[5]/[42]`).

**Row groups, Δ = model − reference (pp), max |Δ| in group:**

| Group | Rows | 2000: clear / KO | 4000: clear / KO |
|---|---|---|---|
| Never swing the knife | 4, 12 | byte-identical | byte-identical |
| `pack_baton` (facts → d6 +2) | 28–30, 49–51 | byte-identical | byte-identical |
| Gun kits (handmade, smg*, shotgun) | 32 rows | 3.1 / 2.0 (`runs[13]` Sump handmade greedy: +3.1 / −2.0) | 2.1 / 2.3 (`runs[13]`: +2.1 / −2.3) |
| Random kits | 13 rows | 2.6 / 3.0 (`runs[33]`) | 2.1 / 1.7 |
| Knife, Annex / Foundry | 11, 21, 43, 45 | ≤ 1.5 / ≤ 1.9 | ≤ 1.3 / ≤ 1.4 |
| Knife, Sump careful | 10 | 12.4 → 18.0 (+5.6) / 11.7 → 11.0 (−0.7) | 12.3 → 18.2 (+5.9) / 11.8 → 11.2 (−0.6) |
| Knife, Sump greedy | 20 | 24.7 → 39.0 (+14.3) / 44.9 → 35.0 (−9.9) | 25.1 → 38.3 (+13.2) / 43.1 → 36.1 (−7.0) |

Rows 14 and 22 (Sump smg greedy, smg-nomed greedy): table identical, digest changed — inferred: they swing the knife on rare runs (row 4, same smg kit, careful, is digest-identical, so the kit-prop change alone doesn't move a digest; the only other changed reads are melee and equip). Tally over all 57 rows (2000): fights +0.3%, kills +0.8%, found items +0.8%, credits +0.7%; Sump knife greedy credits 37.8 → 69.4 per run.

**Context — the game's knife today (information):** a scratch variant of the reference with kit `sides: 6` (the game's d6 +1 knife) against the model's d5 +1: Sump knife careful clear 24.7 → 18.0, greedy 51.3 → 39.0 / KO 28.2 → 35.0. So in the game the combat knife gets weaker (d6 → d5) while the sim's gets stronger (d4 → d5). That variant also fails `runs[26]` `memory.rival_won` ≥ 25 (got 22): the committed `expect` thresholds were set under the d4 sim knife; the model's d5 passes them.

**Probe (500 runs/row, Sump, careful, knife-only kits):** each of the 13 weapons with facts vs the same id with `ne_sides`/`ne_bonus` set to the table's numbers → digest-equal (13/13). Clear rates by weapon: shiv 8.0, box cutter 10.6, pipe 14.6, skinning 15.6, kitchen knife 16.4, stun gun 16.6, combat knife 21.8, cleaver 22.8, tazer 23.2, crowbar 24.6 (23.0 forced to reach 5), stun baton 37.4, hatchet 38.8, machete 45.0. Two knives in hand (combat + kitchen): model = kitchen made weak (combat swings) ≠ kitchen made d12 +2. Equip probe (both not in hand): weak = weak2 ≠ strong.

---

## Sign-off Sheet (for the human; executor copies it into the execution log)

Bands as in the last sign-off: up to 3 pp noise; 3–5 pp flagged and explained; over 5 pp needs your sign-off. Sim numbers, 2000 runs unless stated; nothing run in the game.

| # | What changes | Result | Band | You |
|---|---|---|---|---|
| 1 | Melee die from size + reach, bonus from purity + price (§ Fit per weapon) | 6/13 exact (2 curated), 4 off by one number, tazer, box cutter, stun baton more | design | [ ] sign off the formulas |
| 2 | Curated: hatchet +3 sides (d8), stun gun d3 +1 | as today | design | [ ] keep both |
| 3 | Stun baton d4 +1 → d6 +1 (stuns, contraband, 165 credits); tazer d3 +0 → d4 +1 | no sim row carries them | design | [ ] accept  [ ] curate baton back to d4 (`ne_sides 4, ne_bonus 1`) |
| 4 | Reach ≥ 6 gives back 1 of the 2-point rush penalty (crowbar, stun baton, machete) | no committed row carries one; probe crowbar 24.6 vs 23.0 clear | design | [ ] accept  [ ] drop it |
| 5 | Combat knife: game d6 +1 → d5 +1 (weaker); sim d4 +1 → d5 +1 (sim now matches game) | see Context | design | [ ] accept |
| 6 | Sump knife-only rows | careful clear +5.6 (4000: +5.9); greedy clear +14.3 / KO −9.9 (4000: +13.2 / −7.0) | > 5, needs you | [ ] accept as measured |
| 7 | `runs[13]` Sump handmade greedy | clear +3.1 at 2000, +2.1 at 4000; KO −2.0 / −2.3 | flagged (3–5) at 2000 only | [ ] accept |
| 8 | Every other row | ≤ 3.0 pp; 8 rows byte-identical | inside | [ ] sign off |
| 9 | Foundry vs Annex matched KO gap | +3.98 → +3.65 (4000: +3.88 → +3.69), bar +3.0 | passes | [ ] accept |

Proposed bands for these rows going forward (re-measure on any later melee change): Sump knife careful clear 15–21, KO 9–13; Sump knife greedy clear 35–42, KO 32–40; all other rows ±3 of this table; never-swing and `pack_baton` rows byte-identical; matched gap ≥ +3.0.

Adjust instead: ______________________________

---

## Rollback Plan

1. Before close: `{projex-scripts}/projex-abandon.sh <repo-root> master projex/2611151326-melee-model --worktree` (master untouched; plan commit stays).
2. After merge: `git -C <repo-root> revert <code-commit>` for each of the three commits (newest first); README and data revert together.

---

## Notes

### Risks

- **Stun weapons stronger with no sim coverage** (baton d6 +1 + reach refund; tazer d4 +1): the non-lethal economy (security gain, `rival_soft`) is only tested with `pack_baton`. Mitigation: sign-off item 3; one-line curation if declined.
- **Other mods' melee weapons change** (their `sides`/`bonus` no longer matter to NER). By design; README tells them how to curate.
- **Sump knife-only player gains a lot** (+13 to +14 clear). It was playing a weaker knife than the game; relative to the game's knife the change is a loss (Context). Sign-off item 6.
- **Price brackets are coarse** (no `log2`): only < 32 and ≥ 256 move the bonus; deliberate (minor term).
- **Matched margin shrinks** to ~0.65 pp over the bar. Mitigation: gate is checked at both counts; a later melee change must re-run it.

### Uncertain

- In-game behaviour is inferred from ef-sim plus EF's documented fact order; not play-tested (J2).
- The README's main balance table was already partly off the committed measurement before this plan (e.g. Annex SMG pushing 30 vs 31.2); Step 3 replaces it wholesale from the new 4000 run, so its "before" values aren't a clean comparison — use § Expected Results.
- Whether the stun baton and tazer should keep their old dice is a design call, not a fit question (sign-off 3).

### Split Decision

No split — single scope (NER data + docs); ~590 lines but 5 steps incl. preflight (the size heuristic needs both > 500 lines and > 5 steps); steps tightly coupled (README numbers depend on Steps 1–2).

### Open Questions

- [x] None blocking. Design choices for the human are sign-off items 1–9.

## Appendix: `compare.py` (verbatim copy of `<dryrun>/compare.py`, for V8 if `<dryrun>` is lost)

```python
import sys
def load(p):
    out=open(p,encoding="utf-8").read().splitlines()
    cut=out.index("tally: mean of run.NAME at run end")
    t=[l for l in out[:cut] if l.startswith("ne_")]
    d=[l for l in out[:cut] if l.startswith("digest runs[")]
    names=out[cut+1].split()[5:]
    ta={}
    for l in out[cut+2:]:
        if l.startswith("runs["):
            f=l.split(); ta[int(f[0][5:-1])]=f[-len(names):]
    return t,d,ta,names
a=load(sys.argv[1]); b=load(sys.argv[2])
thr=float(sys.argv[3]) if len(sys.argv)>3 else 3.0
ident=[]; moved=[]
print(f"{'row':5}{'area':11}{'kit':24}{'bot':9}{'clr':>7}{'d':>6}{'KO':>7}{'d':>6}  tbl dig tally")
for i,(x,y) in enumerate(zip(a[0],b[0])):
    fx=x.split(); fy=y.split()
    c0=float(fx[-3].rstrip('%')); k0=float(fx[-2].rstrip('%')); c1=float(fy[-3].rstrip('%')); k1=float(fy[-2].rstrip('%'))
    same=(x==y, a[1][i]==b[1][i], a[2].get(i)==b[2].get(i))
    if all(same): ident.append(i)
    if abs(c1-c0)>thr or abs(k1-k0)>thr: moved.append(i)
    print(f"{i:<5}{fx[0][3:]:11}{fx[1][:23]:24}{fx[2]:9}{c1:7.1f}{c1-c0:+6.1f}{k1:7.1f}{k1-k0:+6.1f}  {'=' if same[0] else 'x'}   {'=' if same[1] else 'x'}   {'=' if same[2] else 'x'}")
print("identical rows (table+digest+tally):", ident)
print(f"rows moving > {thr} pp:", moved)
```
