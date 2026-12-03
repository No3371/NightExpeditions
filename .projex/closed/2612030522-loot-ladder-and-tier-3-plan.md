# Loot Ladder and Tier 3 (dormant)

> **Status:** Complete
> **Completed:** 2026-12-03
> **Walkthrough:** 2612030522-loot-ladder-and-tier-3-walkthrough.md
> **Log:** 2612030522-loot-ladder-and-tier-3-log.md
> **Author:** Claude Opus 5.5 (planner, subagent depth 1)
> **Parent:** 2611291903-loot-tier-3-deep-stock-proposal.md
> **Source:** 2611291903-loot-tier-3-deep-stock-proposal.md (Part L as ruled; Part T without fitted guns) + 2611302101-decisions-to-review-memo.md § Rulings ("Bigger loot"; Sump deeper food water 22 / food 14)
> **Related Projex:** 2612021749-deeper-finds-squared-curve-patch.md (shipped curve; measured on it) | 2611300216-deeper-finds-curve-patch.md | 2612022026-substation-mvp-content-plan.md (claims `area_no` 5, adds a `find_loot` branch) | 2612021922-night-desk-first-news-plan.md (In Progress, same files) | 2611291852-trades-after-dark-imagine.md (slice hooks)
> **Worktree:** Yes

---

## Summary

Lands the proposal's ruled loot ladder (L1b) and a dormant tier 3, measured step by step against the matched gate, with a committed worth tool so the proposal's analytic figures are re-taken, not trusted.

- **Ladder (Part L, live):** every tier split into a generic core `ne_coreN` (nesting the core below) plus area-gated slices in `ne_tierN`; Foundry slice repriced to salvage; `ne_arms` pistols thinned (SMG kept); Sump food added to the Sump's deeper/boss finds (water 22 / food 14); jackpots Annex 600 → **450**, Foundry 1000 → **950**.
- **Tier 3 (Part T, dormant):** `ne_core3` / `ne_tier3` (deep goods, deep kit, plain Glock/SMG/shotgun, nested `ne_core2`), reached only by an area var `top_tier: 3`. No area sets it → every existing row digest-identical.
- **Measurement:** `tools/loot_worth.py` (worth a find, in-night shares, slice check, cleared-night model) + two tally counters (`finds_rolled`, `deeper_found`) replacing the squared-curve patch's scratch instrumentation.

**Scope:** NE repo only: `ExpeditionFramework/{loot,rules,areas}.json`, `sim.json`, `tools/loot_worth.py` (new), docs (`balance.md`, `rules.md`, `side-passages.md`, `extending.md`, `testing.md`).
**Estimated Changes:** 10 files (1 new); ~10 loot tables (7 new, 3 rebuilt) + `ne_arms` weights; 1 effect (`find_loot`); 2 area vars + 1 HUD condition; 2 tally names; 3 `expect.loot` cases (1 rewritten).

---

## Objective

### Problem / Gap / Need

- Find worth bends: ×1.84 Sump→Annex, ×1.29 Annex→Foundry; Annex deeper finds (74.7) outvalue Foundry finds (54.9) because 35% of Foundry finds are scrap/junk.
- Higher tiers cut lower generic stock off (tier 2 has no tools, materials, supplies), against the user's rule "higher level loots should not straight exclude plain guns or lower tier items".
- No table above tier 2; a future area above the Foundry has nothing to point at.
- The proposal's night figures are analytic and predate the shipped (rounded-down) squared curve and the whole combat queue. Re-measure.

### Success Criteria

- [ ] C1 Worth tool reproduces the proposal's pre-change worth per find on master (±0.3): `ne_tier0` Sump 23.0, `ne_tier1` Sump 40.3 / Annex 42.4, `ne_tier2` Annex 74.7 / Foundry 54.9, `ne_arms` 96.4.
- [ ] C2 Tally counters added; every digest and table line identical to baseline.
- [ ] C3 Jackpots 200 / 450 / 950; Sump and Commissary rows unchanged; a moved Annex/Foundry table line only where credits reach a decision (random, delver, multi-night rows).
- [ ] C4 Ladder landed: after-worth (±0.3) Sump 21.9, Annex 38.6, Annex deeper 66.0, Foundry 65.2, `ne_arms` 84.7; tier-0/1 in-night shares within ±0.002 of before; tier-2 supplies new (Annex 0.039, Foundry 0.025, ±0.002); Sump tier-1 water+food 0.065 ±0.002 with food > 0.
- [ ] C5 No area's slice reaches another area (`loot_worth.py --check` exit 0).
- [ ] C6 Matched gate ≥ +3.0 at 4000 runs after every sim step (baseline +4.22 at `acdb340`).
- [ ] C7 Cleared-night model re-measured, within band of the ruling's analytic deltas (Sump −4% ±2, Annex −16% ±3, Foundry +4% ±2.5 against the same-tool baseline); else stop and escalate.
- [ ] C8 Tier 3 present, unreachable by existing areas: all 175 table and digest lines identical to the ladder step; `expect.loot` rolls every tier-3 id.
- [ ] C9 `ef-sim lint --strict` 0 errors, warnings = baseline count; `ef-sim run` "all checks passed"; ButcherHunt output byte-identical to its baseline.
- [ ] C10 Docs state the ladder, the core-and-slice rule, `top_tier`, the new jackpots and tolls, and the re-measured figures.

### Out of Scope

- **Part F, fitted guns** (`ne_fitted_guns`, `ne_fitted_guns_boss`, `ne_fit_*`) and the tier-3 boss's well-fitted gun (`combat.json` count/`if`): need EF `with.fit` (EF repo, own plan) and the user's B-vs-C and band answers. Follow-up NE plan after both.
- Annex-only item theme (user: its own proposal later).
- Any tier-3 area (its plan sets `top_tier`, `area_no`, its slice, jackpot ~1100, tally `deep_found`).
- Option E (Foundry depth/boss reaching tier 3); peddler, slots, black lamp reaching tier 3; `with.stolen` on deep goods (proposal default: no).
- `ne_deep_salvage` as a shipped table (docs example only; the first machine-themed area ships it).
- EF: `expect.loot` applying area vars (see Notes).

---

## Context

### Current State (master `acdb340`, read 2026-12-03)

- `loot.json`: `ne_supplies` :12; `ne_arms` :69 (printed_gun 60, handmade_pistol 60, heavy_handmade_pistol 40, combat_knife 40, glock_receiver 20, smg 10, heavy_pistol_ammo_p 60; gsx crates 20/10 gated); `ne_sump_water` :619; `ne_sump_food` :654; `ne_tier0` :680 (ungated water 30 / food 20); `ne_tier1` :719 (cards 20 `!= 1` / 10 `== 1`, water 30 `== 1`); `ne_tier2` :766 (Foundry slice 120, `== 3`); `ne_lamp_goods0..2` :802-804 wrap `ne_tierN`.
- `ne_arms` is also rolled by enemy drops (`ne_drop_enforcer`, `_riot`, `_lockdown`, `_foreman`, `_crane`): its reweight reaches them.
- `rules.json` `find_loot` :312-328: Commissary branch, then `give_loot { from: [ne_tier0..2], index: min(2, arg.tier + (arg.deeper && dice(1, 100) <= val.deeper ? 1 : 0)) }`, then the 1-in-300 bay roll. `val.deeper` :100 = `50 × min(d,R)² / R²` (integer, rounded down); `val.branch_toll` :149 = `run.jackpot * 3 / 10`.
- `combat.json` :719 boss: `find_loot { count: run.branched ? 4 : 3, tier: run.loot_tier + 1, deeper: 0 }`; :724 jackpot 50–100% (75–150% branched).
- `events.json`: peddler cart :29-30 (`min(2, …)`), lamp :54, slots :117 (`min(run.loot_tier + arg.index, 2)`), Annex door :1093/1109/1124 (`run.loot_tier + 1`). Unchanged here.
- `areas.json` vars: Sump :413 `"jackpot": 200`, Annex :450 `600`, Foundry :493 `1000`; HUD :275 shows the deeper % `when val.deeper > 0 && run.loot_tier < 2 && !run.commissary`.
- `sim.json`: 175 rows; Commissary rows 71, 72, 73, 80, 81, 116, 155; careful SMG rows 4 (Sump `smg`), 6 (Annex `smg-5med`), 8 (Foundry `smg-5med`); tally 38 names; `expect.loot` 5 cases, the last rolls `ne_tier0` in `ne_sump` and must_roll the 11 water/food ids.
- Gate: `tools/matched.py` +4.22 pp at 4000 runs (bar +3.0).

**ef-sim facts that shape the measurement** (EF source):
- Found items go to the ground pile only (`tools/EfSim/KitBridge.cs` `GiveItem`); bots never carry finds. Loot edits move KO only through the dice stream (nested picks, liquid volume rolls). In-night shares matter in game, not in ef-sim.
- `expect.loot` builds an `ExpeditionRun` without `Begin()` (`PackRun.cs` `CheckLoot`): area `vars` never apply, `run.area_no` reads 0, so `== N` entries never roll and `!= 1` always does. Gated slices are checked by `loot_worth.py --check` instead.
- `expect.loot` keys: `area, tables, rolls, seed, mods, never_prefix, must_roll` only (no `never_roll`).
- Digest hashes log lines, credits, carried items, ground ids; not run vars. Tally counters never move digests; a jackpot change moves every Annex/Foundry digest.
- A tally counter 0 in every run prints a WARN, so no `deep_found` tally until a tier-3 area exists.

### Key Files

| File | Role | Change Summary |
|---|---|---|
| `tools/loot_worth.py` (new) | Measurement | Worth a find, shares, slice check, night model |
| `ExpeditionFramework/rules.json` | `find_loot` | Tier into `run.find_tier`; 2 counters; `top_tier` cap; `ne_tier3` in `from` |
| `ExpeditionFramework/areas.json` | Area vars, HUD | Jackpots 450 / 950; HUD cap reads `top_tier` |
| `ExpeditionFramework/loot.json` | Tables | Cores 0–3, tiers rebuilt, Foundry slice, `ne_arms`, deep goods/kit, `ne_tier3` |
| `sim.json` | Sim | Tally +2; Sump loot case rewritten; core-2 and tier-3 cases |
| `docs/*.md` (5) | Docs | Step 6 |

### Dependencies

- **Requires:** master at or after `acdb340` (combat queue complete). Run after 2612021922-night-desk-first-news-plan.md merges (same files: `rules.json`, `sim.json`, docs) unless the user orders otherwise; take the baseline on whatever master is then.
- **Requires (tooling):** EF `main` buildable (`tools/EfSim`); `ilspycmd` for item values and ids; Python 3.
- **Blocks:** the fitted-guns NE plan (Part F); the first tier-3 area's plan.
- **Interacts:** 2612022026-substation-mvp-content-plan.md adds a `find_loot` `cond` branch and takes `area_no` 5. Whichever lands second rebases on the other (this plan edits only the tier `give_loot` line and adds lines after it).

### Constraints

- Never weaken fights for loot; never drop lower stock again.
- Content and tooling only; no C#; no reflection.
- Keep each file's line endings; read big files in slices; exact-match edits; check file size before/after.
- Source hygiene (projex SKILL.md § Source Hygiene): no projex names or labels in comments; rationale comments name the rejected alternative.
- One EF build for the whole execution. If EF `main` moves (the parallel EF item-stores execution), rebuild and re-take the baseline on the current step's parent commit.

### Assumptions (verify early)

- A1 The proposal's vanilla table means hold (game `LootTable` assets): junkTable 5, materialTable 21, householdTable 25, toolTable 59, medicalTable 35, makeshiftWeaponTable 24, t1moduleTable 70, t2moduleTable 90, allModuleTable 80, accessCardTable 75, packedFoodTable 20. V3 checks it: if the tool can't reproduce the before-figures with these and decompiled item values, stop (Step 1).
- A2 Every new id exists in the game (`Add("<id>"` in the decompile): Foundry slice `system_module_overclock`, `common_electronic`, `furnace_module_blast`; every deep goods and kit id; `shotgun`. Missing id → drop the entry, keep the table's other weights, log it.
- A3 `bottled_water_premium`'s factory comes filled (the game makes `bottled_water` empty). If it is empty, add `"with": { "liquid": <the grade its factory or the game's premium water uses> }`; no grade determinable → drop the entry, log it.
- A4 ButcherHunt rolls no NE loot table (grep: none), so its `--with` output stays byte-identical.
- A5 Commissary rows never roll `ne_tier*` or `ne_arms`, so their digests stay identical in every step.

### Impact Analysis

- **Direct:** search finds, boss finds, Annex door finds, slot wins, peddler cart and black-lamp stock (all roll `ne_tierN`); enemy drops that roll `ne_arms`; Annex/Foundry jackpots and trappers' tolls (Annex 180 → 135, Foundry 300 → 285).
- **Adjacent:** every Sump/Annex/Foundry digest; `balance.md` figures from those rows; the HUD deeper line.
- **Downstream:** add-ons that `add` to `ne_tier*` (their entries stay at that tier; shares dip as totals rise) or patch `find_loot`'s `give_loot` (must add `ne_tier3` and the cap); third-party `loot_tier: 0` areas lose the Sump's water and food (now gated to `area_no == 1`).

---

## Implementation

### Overview

Measured sequence on one worktree branch; each sim step ends with a 4000-run sim and a commit. Order keeps each effect visible: instrument (identical) → jackpots (credits) → ladder (reshuffle + nesting) → tier 3 (identical) → docs.

Placeholders: `<work-root>` the worktree; `<EF>` the ExpeditionFramework repo root (NE's sibling); `<S>` an executor scratch folder outside both repos; `efsim` = `dotnet run -c Release --no-build --project <EF>/tools/EfSim --` (run from `<EF>`). Redirect ef-sim output with bash `>` (UTF-8); in PowerShell use `| Set-Content -Encoding utf8` (5.1's `>` writes UTF-16, which `matched.py` rejects). `sN.txt` = `efsim run <work-root> --runs 4000 --digest --tally > <S>/sN.txt` after Step N.

### Step 0: Worktree, build, baseline

**Objective:** pinned tooling and reference outputs.
**Confidence:** High
**Depends on:** None

**Files:** none in repo; `<S>/base.txt`, `<S>/bh_base.txt`, `<S>/ef0/`, `<S>/rowdiff.py`

**Changes:**
1. `projex-worktree.sh <repo-root> projex/2612030522-loot-ladder-and-tier-3 master` → `<work-root>`.
2. Record `git -C <EF> rev-parse HEAD` (on `main`); `dotnet build -c Release <EF>/tools/EfSim/EfSim.csproj`.
3. `efsim run <work-root> --runs 4000 --digest --tally > <S>/base.txt`; record gate G0 (V1).
4. `efsim lint <work-root> --strict` → record warning count W0 (expect 4, the ja/zh placeholder warnings).
5. `efsim run <EF>/../ButcherHunt --with <work-root> --runs 4000 > <S>/bh_base.txt`.
6. Copy the Step-0 tables for the worth tool's baseline: `mkdir -p <S>/ef0 && cp <work-root>/ExpeditionFramework/loot.json <work-root>/ExpeditionFramework/areas.json <S>/ef0/`.
7. Save `<S>/rowdiff.py` (scratch, never committed):

```python
# usage: rowdiff.py <sim.json> <ref.txt> <new.txt>  -> changed table rows, then changed digest rows
import json, sys
FLAGS = ("memory", "days", "intel", "game", "traits", "lockdowns")
runs = json.load(open(sys.argv[1], encoding="utf-8"))["runs"]
def pick(path, head):
    return [l for l in open(path, encoding="utf-8").read().splitlines() if l.startswith(head)]
for head, name in (("ne_", "table"), ("digest runs[", "digest")):
    a, b = pick(sys.argv[2], head), pick(sys.argv[3], head)
    for i, (r, x, y) in enumerate(zip(runs, a, b)):
        if x != y:
            print(name, i, r["area"], r["kit"], r["bot"], ",".join(k for k in FLAGS if k in r))
```

**Rationale:** one build and one baseline make every later comparison byte-exact.
**Verification:** V1, V2.
**If this fails:** gate < +3.0 on master → stop, report (red master). EF won't build → stop, report.

---

### Step 1: Worth tool

**Objective:** deterministic worth, share and night numbers; reproduce the proposal's before-figures.
**Confidence:** Medium (the value table is hand-built)
**Depends on:** Step 0
**Do-Projex:** Encouraged
**Verify-Projex:** Encouraged

**Files:** `tools/loot_worth.py` (new)

**Changes:** a stdlib-only script; usage `python tools/loot_worth.py <ExpeditionFramework dir> [--run <run.txt> --sim <sim.json>] [--check]`.
- Load `loot.json` and `areas.json` with full-line `//` comments stripped, as `tools/rumour_keys.py` does (`re.sub(r"^\s*//.*$", "", text, flags=re.M)`).
- `VALUES`: id → game base unit value, for every item id the tier tables reach, read from each item factory's `SetValue` (`ilspycmd -p -o <S>/decomp "<game>/Probably Stolen_Data/Managed/Assembly-CSharp.dll"`; the factory is the method `Add("<id>", () => …)` names). `TABLE_MEANS`: A1's list. A comment names both sources (the game's item factories; its `LootTable` assets).
- Expand a table recursively into leaf probabilities (`item:<id>`, `table:<name>`); `with` ignored (base value). The `when` evaluator accepts only `run.area_no == N`, `run.area_no != N` and `mod(gunsmith_expansion)` (false). Anything else, or an id with no value, exits 2 naming it.
- Output, one line each, in this order and format:
  - `worth <table> area=<n> <x.x>` for `ne_tier0`@1, `ne_tier1`@1, `ne_tier1`@2, `ne_tier2`@2, `ne_tier2`@3, `ne_arms`@0, then each of `ne_core0..3`@0 and `ne_tier3`@6 that exists.
  - `share <table> area=<n> supplies=… arms=… cards=… sump_water=… sump_food=… core_below=…` (3 decimals: mass through `ne_supplies`, `ne_arms`, `table:accessCardTable`, `ne_sump_water`, `ne_sump_food`, and the nested `ne_core<N-1>` entry where one exists) for the five tier combos above.
  - `night <area> deeper_avg=<x.x> items=<n> jackpot_mean=<n>` for `ne_sump`, `ne_annex`, `ne_foundry`: F = `floors`, R = F + 1, deeper_avg = mean over d = 1..F of `50*d*d // (R*R)`; home = `ne_tier<loot_tier>` and up = `ne_tier<min(2, loot_tier+1)>`, both at that `area_no`; items = 6 × (w_home + deeper_avg/100 × (w_up − w_home)) + 3 × w_up; jackpot_mean = `jackpot * 75 // 100`.
  - With `--run`/`--sim`: `careful <area> row=<i> credits=<x> clear=<x> other=<x> night=<n>` for each area's first row with bot `careful`, kit `smg` (Sump) or `smg-5med` (Annex, Foundry) and none of the flags `memory, days, intel, game, traits, lockdowns` (rows 4, 6, 8 today); table and tally parsed as `matched.py` does; other = credits_found − clear/100 × jackpot_mean; night = items + jackpot_mean + other.
  - `--check`: (a) no `ne_core*` table, nor anything it reaches, has an entry gated on `run.area_no` or reaches `ne_sump_water`/`ne_sump_food`; (b) `ne_tier1..3` at areas 2, 3, 6 put zero mass through `ne_sump_*`; (c) `ne_tier1..3` at areas 1, 2, 6 put zero mass through an entry gated `run.area_no == 3`. Prints `check slices: ok`, or each violation and exit 1. Absent tables (cores before Step 4) are skipped.

**Rationale:** ef-sim knows no item value, and the proposal's numbers came from uncommitted scratch scripts. A committed tool makes the ladder re-measurable by the next loot change; fixed line formats let the suite read it.
**Verification:** V3 (C1).
**If this fails:** a before-figure off by > 0.3 → check ids and table means; still off → stop, escalate with the tool's figures (C4's after-targets come from the same inputs).

---

### Step 2: Instrument find_loot (digest-identical)

**Objective:** deeper finds a night as a permanent tally.
**Confidence:** High
**Depends on:** Step 0
**Do-Projex:** Encouraged

**Files:** `ExpeditionFramework/rules.json`, `sim.json`

**Changes:**

```jsonc
// rules.json find_loot. Before:
        { "give_loot": { "from": ["ne_tier0", "ne_tier1", "ne_tier2"], "index": "min(2, arg.tier + (arg.deeper && dice(1, 100) <= val.deeper ? 1 : 0))" } },
// After:
        { "set": { "var": "run.find_tier", "value": "min(2, arg.tier + (arg.deeper && dice(1, 100) <= val.deeper ? 1 : 0))" } },
        { "give_loot": { "from": ["ne_tier0", "ne_tier1", "ne_tier2"], "index": "run.find_tier" } },
        // Read only by ef-sim's tally: the finds a deeper roll was made for, and those it took a table up (a roll
        // capped at the top table counts as rolled, not as deeper).
        { "add": { "var": "run.finds_rolled", "value": "arg.deeper ? 1 : 0" } },
        { "add": { "var": "run.deeper_found", "value": "run.find_tier > arg.tier ? 1 : 0" } },
```

`sim.json` `tally`: append `"finds_rolled", "deeper_found"` after `"dual_seconds"`.

**Rationale:** the same expression drawn at the same point, so the dice stream is unchanged; run vars sit outside the digest.
**Verification:** V4, V5 (C2).
**If this fails:** a digest differs → the `set` moved a draw; revert the step, report.

---

### Step 3: Jackpots (L1b)

**Objective:** Annex 450, Foundry 950.
**Confidence:** High
**Depends on:** Step 2

**Files:** `ExpeditionFramework/areas.json`

**Changes:** `ne_annex` vars `"jackpot": 600` → `450`; `ne_foundry` vars `"jackpot": 1000` → `950`. Sump stays 200.

**Rationale:** credits only. The bots' bribe rule (`run.credits >= 200`) stays reachable after any Annex or Foundry boss (minimum roll 225 / 475). Rows move only through `branch_toll = run.jackpot * 3 / 10` (Annex 135, Foundry 285) or credits carried across nights.
**Verification:** V6, V7 (C3, C6).
**If this fails:** a single-night named-player row (careful, greedy, shooter, …; no `days`/`memory`) moved its table line → find the credit read before reverting; report it.

---

### Step 4: The ladder (cores, slices, Foundry slice, ne_arms, Sump food)

**Objective:** Part L's weights and nesting, as ruled.
**Confidence:** Medium (reshuffle noise against a +4.22 gate)
**Depends on:** Steps 1, 3
**Verify-Projex:** Encouraged

**Files:** `ExpeditionFramework/loot.json`, `sim.json`

**Changes:**
1. Verify A2 for `system_module_overclock`, `common_electronic`, `furnace_module_blast`.
2. `ne_arms`: `printed_gun` 60 → 85, `heavy_handmade_pistol` 40 → 25, `glock_receiver` 20 → 10; every other entry unchanged (290 kept).
3. Replace `ne_tier0`, `ne_tier1`, `ne_tier2` and their comments with:

```jsonc
    // Every tier is a generic core plus the area's own slices. A core holds what any area may draw and nests the core
    // below it at a smaller share, so a higher tier never cuts plain stock off. A slice (an entry gated on run.area_no)
    // sits only in a tier table, never in a core, so it stays in its area: nesting whole tier tables instead carried the
    // Sump's water and food into Annex finds. Generic items go in a core (they reach every area and the tiers above), an
    // area's own items in its ne_tierN behind its run.area_no.
    "ne_core0": { "items": [
      { "table": "junkTable", "weight": 10 }, { "table": "materialTable", "weight": 24 }, { "table": "householdTable", "weight": 10 },
      { "table": "toolTable", "weight": 6 }, { "table": "medicalTable", "weight": 10 }, { "loot": "ne_supplies", "weight": 30 } ] },
    // The Sump's water and food stand in for most of the junk, materials and household goods rather than diluting
    // ne_supplies: its 3 in 14 of Sump finds is the ammo and bandage share the balance rows rest on.
    "ne_tier0": { "items": [
      { "loot": "ne_core0", "weight": 90 },
      { "loot": "ne_sump_water", "weight": 30, "when": "run.area_no == 1" },
      { "loot": "ne_sump_food", "weight": 20, "when": "run.area_no == 1" } ] },
    "ne_core1": { "items": [
      { "table": "materialTable", "weight": 71 }, { "table": "toolTable", "weight": 45 }, { "table": "medicalTable", "weight": 60 },
      { "table": "makeshiftWeaponTable", "weight": 60 }, { "table": "t1moduleTable", "weight": 60 }, { "table": "accessCardTable", "weight": 12 },
      { "loot": "ne_supplies", "weight": 76 }, { "loot": "ne_arms", "weight": 37 }, { "loot": "ne_core0", "weight": 100 } ] },
    // Keycards: 12 more outside the Sump, so the Annex draws twice the Sump's share (1 in 22 against 1 in 46). The Sump's
    // deeper and boss finds keep its water and food, 22 to 14 as in its home table.
    "ne_tier1": { "items": [
      { "loot": "ne_core1", "weight": 521 },
      { "table": "accessCardTable", "weight": 12, "when": "run.area_no != 1" },
      { "loot": "ne_sump_water", "weight": 22, "when": "run.area_no == 1" },
      { "loot": "ne_sump_food", "weight": 14, "when": "run.area_no == 1" } ] },
    "ne_core2": { "items": [
      { "table": "t2moduleTable", "weight": 19 }, { "table": "accessCardTable", "weight": 48 }, { "table": "medicalTable", "weight": 46 },
      { "loot": "ne_arms", "weight": 107 }, { "loot": "ne_core1", "weight": 50 } ] },
    // The Foundry's dead machinery at salvage prices: scrap- and junk-priced padding made a Foundry find worth less than
    // an Annex deeper find.
    "ne_tier2": { "items": [
      { "loot": "ne_core2", "weight": 270 },
      { "item": "scrap_metal", "weight": 22, "when": "run.area_no == 3" }, { "item": "metal_ingot", "weight": 50, "when": "run.area_no == 3" },
      { "item": "system_module_overclock", "weight": 45, "when": "run.area_no == 3" },
      { "item": "common_electronic", "weight": 20, "when": "run.area_no == 3" },
      { "item": "furnace_module_blast", "weight": 10, "when": "run.area_no == 3" } ] },
```

   Totals: `ne_tier0` 140; `ne_tier1` Annex 533, Sump 557; `ne_tier2` Annex 270, Foundry 417. `ne_lamp_goods0..2` unchanged (they wrap the tier tables).
4. `sim.json` `expect.loot`: replace the last case (`ne_sump`, `["ne_tier0"]`: its water and food are now gated, and `expect.loot` reads `run.area_no` as 0) with `{ "area": "ne_sump", "tables": ["ne_sump_water", "ne_sump_food"], "rolls": 2000, "seed": 7, "must_roll": [<the same 11 ids>] }`, and append `{ "area": "ne_foundry", "tables": ["ne_core2"], "rolls": 2000, "seed": 7, "never_prefix": "gsx_", "must_roll": ["bandage_item", "materialTable", "junkTable"] }` (core 2 reaches core 1's supplies and core 0's junk). If `junkTable` misses (≈ 8 expected), raise `rolls` to 4000; never change the seed to pass.

**Rationale:** the proposal's tables exactly, with the ruled Sump split. The proposal measured weights and nesting as two steps to see the nesting's KO effect; in ef-sim finds never reach a bot (Context), so both are dice reshuffles and one measured step shows the same.
**Verification:** V8, V9, V10, V11, V12 (C4, C5, C6, C7); J2.
**If this fails:** gate < +3.0 → in `ne_core2` set `loot ne_core1` 50 → 25 and raise `t2moduleTable` until `worth ne_tier2 area=2` is back within ±0.5 of 66.0, re-run; still under → revert the step, escalate. Never touch fights. V12 outside its band → stop before Step 5, escalate with the tool output.

---

### Step 5: Tier 3, dormant

**Objective:** a table above tier 2 for future areas; no existing row changes.
**Confidence:** High
**Depends on:** Step 4
**Do-Projex:** Encouraged

**Files:** `ExpeditionFramework/loot.json`, `ExpeditionFramework/rules.json`, `ExpeditionFramework/areas.json`, `sim.json`

**Changes:**
1. Verify A2 (every id below) and A3.
2. `loot.json`, after `ne_tier2`:

```jsonc
    // Tier 3, for areas above the Foundry (an area reaches it with top_tier: 3). Better than tier 2 through stock the
    // game never puts in a loot table (luxury goods, top kit), not through a bigger draw of tier-2 tables; plain guns and
    // tier 2's core stay inside, so a deep find can still be a bandage. An area adds its own slice to ne_tier3:
    // { "loot": "ne_deep_<area>", "weight": 25, "when": "run.area_no == N" }.
    "ne_deep_goods": { "items": [
      { "item": "skincare_cream", "weight": 5 }, { "item": "pheromone_perfume", "weight": 10 }, { "item": "neuroactive_perfume", "weight": 15 },
      { "item": "bottled_water_premium", "weight": 10 }, { "item": "box_tampon", "weight": 25 }, { "item": "blue_blood_bag", "weight": 5 },
      { "item": "nudka", "weight": 20 }, { "item": "water_filter_adv", "weight": 5 }, { "item": "portable_water_purifier", "weight": 5 } ] },
    "ne_deep_kit": { "items": [
      { "item": "revolver", "weight": 15 }, { "item": "stun_gun", "weight": 10 }, { "item": "stun_baton", "weight": 10 },
      { "item": "combat_machete", "weight": 15 }, { "item": "silencer2", "weight": 10 }, { "item": "laser2", "weight": 10 },
      { "item": "match_barrel", "weight": 10 }, { "item": "mag_10mm_smg_box", "weight": 10 }, { "item": "armor_lining", "weight": 10 },
      { "item": "large_purple_injector", "weight": 5 }, { "item": "black_injector", "weight": 3 },
      { "item": "gsx_crate_parts", "weight": 10, "when": "mod(gunsmith_expansion)" },
      { "item": "gsx_crate_weapon", "weight": 10, "when": "mod(gunsmith_expansion)" },
      { "item": "gsx_crate_collector", "weight": 2, "when": "mod(gunsmith_expansion)" } ] },
    "ne_core3": { "items": [
      { "loot": "ne_deep_goods", "weight": 25 }, { "loot": "ne_deep_kit", "weight": 20 },
      { "item": "glock_receiver", "weight": 3 }, { "item": "smg", "weight": 3 }, { "item": "shotgun", "weight": 3 },
      { "loot": "ne_core2", "weight": 105 } ] },
    "ne_tier3": { "items": [ { "loot": "ne_core3", "weight": 159 } ] },
```

   The proposal's `loot ne_fitted_guns` 8 is left to the fitted-guns plan (it adds the entry to `ne_core3` and raises `ne_tier3`'s core weight 159 → 167).
3. `rules.json` `find_loot` (the Step 2 lines): `"min(2, arg.tier + …)"` → `"min(max(2, run.top_tier), arg.tier + …)"` (bump term unchanged); `"from": ["ne_tier0", "ne_tier1", "ne_tier2"]` → `["ne_tier0", "ne_tier1", "ne_tier2", "ne_tier3"]`; comment above the `set`: `// run.top_tier: the highest table an area's finds reach (an area var; unset reads 0, so tier 2). The peddler, the slots and the black lamp keep their own caps at tier 2: deep stock is found, never bought or won.`
4. `areas.json` HUD row: `run.loot_tier < 2` → `run.loot_tier < max(2, run.top_tier)`; in its comment `(find_loot's min(2, …))` → `(find_loot's min(max(2, run.top_tier), …))`.
5. `sim.json` `expect.loot`, append:
   - `{ "area": "ne_foundry", "tables": ["ne_tier3"], "rolls": 4000, "seed": 7, "never_prefix": "gsx_", "must_roll": [<the 9 goods ids>, <the 11 non-gsx kit ids>, "glock_receiver", "smg", "shotgun", "bandage_item"] }`;
   - `{ "area": "ne_foundry", "tables": ["ne_deep_kit"], "rolls": 2000, "seed": 7, "mods": ["gunsmith_expansion"], "must_roll": ["gsx_crate_parts", "gsx_crate_weapon", "gsx_crate_collector"] }`.
   Ids dropped under A2/A3 leave these lists. A must_roll miss → raise `rolls`, never change the seed.

**Rationale:** no area sets `top_tier`, so `max(2, 0)` = 2 and the draw is unchanged. A tier-3 area (`loot_tier: 3, top_tier: 3`) gets tier 3 on every find; its boss's `loot_tier + 1` caps at 3. Tier 3 ships without the fitted guns because EF has no `with.fit` yet.
**Verification:** V13, V14, V15 (C8).
**If this fails:** a digest differs → revert the `rules.json` part, report.

---

### Step 6: Docs

**Objective:** players and add-on authors read the new ladder.
**Confidence:** High
**Depends on:** Steps 1–5
**Do-Projex:** Encouraged

**Files:** `docs/balance.md`, `docs/rules.md`, `docs/side-passages.md`, `docs/extending.md`, `docs/testing.md`

**Changes:**
- `balance.md`:
  - New `## Loot ladder` after `## Deeper finds and credits by floor`: worth a find before → after (tool on base and final), steps between areas, the night model (items, jackpot mean, other, total; base vs final, formula stated), careful credits a run (rows 4, 6, 8), deeper finds a night from tallies `deeper_found` / `finds_rolled` (Sump and Annex named rows), in-night shares, one line on tier 3 (worth; no area yet; fitted guns to come).
  - Refresh every figure sourced from a row whose table line changed between `base.txt` and the final run (main KO table, side passages, `## Foundry against the Annex` with the new gate and "+4.22 → **+X**", each section's row-derived figures), as 2612021749-deeper-finds-squared-curve-patch.md did. Historical "went from" notes and 2000-run figures stay; Commissary figures stay (identical).
  - :172 "265 credits a night for the careful twin" → the final run's figure; keep "two to three Foundry nights" if it still holds, else restate.
- `rules.md`:
  - :36 "200 credits in the Sump, 600 in the Annex, and 1000 in the Foundry" → "… 450 in the Annex, and 950 in the Foundry".
  - § What searches find: each area's table holds a shared core (nesting the tier below's core, so plain tools, materials and bandages turn up at every tier) and the area's own goods; keycard odds re-stated from the tool's `cards` shares; "The Sump's deeper finds carry the water too" → water and food (tool's Sump tier-1 shares); a tier-3 bullet (no area reaches it yet; an area with `top_tier: 3`; what it holds; that area's boss finds are tier 3).
  - § The peddler: never sells tier 3.
- `side-passages.md` :102: "180 in the Annex, 300 in the Foundry" → "135 in the Annex, 285 in the Foundry".
- `extending.md`:
  - § Adding to loot, table: rows `ne_core0`–`ne_core3` (generic stock, nested), `ne_tier0`–`ne_tier3` (core + area slices), `ne_deep_goods`, `ne_deep_kit`; `ne_sump_*` row: rolled in the Sump only, from `ne_tier0` and `ne_tier1`. A paragraph with the core-and-slice rule: generic items → `ne_coreN` (every area, and the tiers above); an area's own → `ne_tierN` behind `when: run.area_no == N`; an entry added to a tier table acts as an ungated slice (every area at that tier, not the tiers above).
  - § Changing what is there, vars row: add `top_tier`.
  - § A new destination example: `"loot_tier": 3, "top_tier": 3, "jackpot": 1100, "area_no": 6`. Text: `area_no` is a number no area uses (NE uses 1–4, and 5 once the Substation lands; check `areas.json`); the area's slice goes in `ne_tier3` by patch `add` as `ne_deep_<area>`, with the machine-themed example `ne_deep_salvage` (`metal_ingot` 30, `common_electronic` 20, `advanced_flux_agent` 10, `rare_electronic` 8, `system_module_overclock` 10, `furnace_module_blast` 5, `system_capped_neural_core` 2); a patch that replaces `find_loot`'s tier `give_loot` must keep `ne_tier3` and the `top_tier` cap.
- `testing.md`: tally list "thirty-eight" → "forty" with `finds_rolled` and `deeper_found` (read only by the tally; Foundry and Commissary rows 0 deeper); a `tools/loot_worth.py` paragraph (usage, outputs, `--check`, value sources); a note that `expect.loot` can't roll gated entries (area vars don't apply there).

**Rationale:** the proposal's docs list, corrected to the files as they are (README has no Differences section and no jackpot figures, so it stays; `balance.md` already says "two to three Foundry nights").
**Verification:** V16, V17; J1.
**If this fails:** docs only; fix in place.

---

## Verification Plan

Commands run from `<EF>` unless they name `<work-root>` paths only. Every `efsim run` must also end "all checks passed".

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|---|---|---|---|---|
| V1 | Step 0, C6 | `python <work-root>/tools/matched.py <work-root>/sim.json <S>/base.txt` | exit 0; `gate: … PASS` (+4.22 on `acdb340`) | red master |
| V2 | Step 0 | `efsim lint <work-root> --strict` | 0 errors; W0 recorded | — |
| V3 | C1 | `python <work-root>/tools/loot_worth.py <S>/ef0` | exit 0; `worth` within ±0.3 of 23.0 / 40.3 / 42.4 / 74.7 / 54.9 / 96.4; `night` items Sump 274 ±3, Annex 507 ±3, Foundry 494 ±3 | wrong values or expansion |
| V4 | C2 | `python <work-root>/tools/matched.py <work-root>/sim.json <S>/s2.txt <S>/base.txt <S>/base.txt` | exit 0; `existing table rows identical: 175/175`; digest 175/175 | moved draw |
| V5 | C2 | tally block of `<S>/s2.txt` (`grep -A200 "^tally:" <S>/s2.txt`) | header lists `finds_rolled deeper_found`; Foundry and Commissary rows `deeper_found` 0.00; Sump named rows ≈ 0.83, Annex ≈ 0.64 (±0.15) | wrong counter |
| V6 | C3 | `python <S>/rowdiff.py <work-root>/sim.json <S>/s2.txt <S>/s3.txt` | no line with `ne_sump` or `ne_commissary`; every `table` line has bot `random` or `delver`, or flag `days`/`memory` | jackpot reaching fights |
| V7 | C6 | `python <work-root>/tools/matched.py <work-root>/sim.json <S>/s3.txt` | exit 0, gate ≥ +3.0 | — |
| V8 | C4 | `python <work-root>/tools/loot_worth.py <work-root>/ExpeditionFramework` after Step 4 | `worth` ±0.3: `ne_tier0`@1 21.9, `ne_tier1`@2 38.6, `ne_tier2`@2 66.0, @3 65.2, `ne_arms` 84.7; `ne_tier1`@1 36.7 ±1.0 (food split); `share` vs V3's output: tier0@1, tier1@1/@2 supplies, arms, cards each ±0.002; tier1@1 sump_water + sump_food 0.065 ±0.002, sump_food ≥ 0.020; tier1@2, tier2@2/@3 sump_* 0.000; tier2@2 supplies 0.039 ±0.002, @3 0.025 ±0.002 | wrong weights |
| V9 | C5 | `python <work-root>/tools/loot_worth.py <work-root>/ExpeditionFramework --check` | exit 0; `check slices: ok` | slice leak |
| V10 | C6 | `python <work-root>/tools/matched.py <work-root>/sim.json <S>/s4.txt` | exit 0, gate ≥ +3.0 | gate break |
| V11 | A5 | `python <S>/rowdiff.py <work-root>/sim.json <S>/s3.txt <S>/s4.txt` | no line with `ne_commissary` | Commissary leak |
| V12 | C7 | `python <work-root>/tools/loot_worth.py <S>/ef0 --run <S>/base.txt --sim <work-root>/sim.json` vs `python <work-root>/tools/loot_worth.py <work-root>/ExpeditionFramework --run <S>/s4.txt --sim <work-root>/sim.json` | `careful` night change: Sump −4% ±2, Annex −16% ±3, Foundry +4% ±2.5; after-steps Annex÷Sump ×2.04 ±0.12, Foundry÷Annex ×1.59 ±0.12 | ladder off the ruling |
| V13 | C8 | `python <work-root>/tools/matched.py <work-root>/sim.json <S>/s5.txt <S>/s4.txt <S>/s4.txt` | exit 0; 175/175 table and digest | tier 3 leaking |
| V14 | C8 | `efsim run <work-root> --runs 2000` | "all checks passed"; `loot: 8 case(s), 0 failed` | missing id or table |
| V15 | C8, C5 | `python <work-root>/tools/loot_worth.py <work-root>/ExpeditionFramework --check` | exit 0; `worth ne_tier3 area=6` present, 100–115 (no fitted guns) | — |
| V16 | C9 | `efsim lint <work-root> --strict`; `efsim run <EF>/../ButcherHunt --with <work-root> --runs 4000 > <S>/bh_final.txt`; `cmp <S>/bh_base.txt <S>/bh_final.txt` | 0 errors, warnings = W0; `cmp` exit 0 | lint regressions; BH coupling |
| V17 | C10 | in `<work-root>`: `rg -n "450 in the Annex, and 950" docs/rules.md`; `rg -n "135 in the Annex, 285" docs/side-passages.md`; `rg -c "ne_core0\|top_tier" docs/extending.md`; `rg -n "^## Loot ladder" docs/balance.md`; `rg -n "finds_rolled" docs/testing.md`; the final gate (V13's run) appears in `balance.md` § Foundry against the Annex | each ≥ 1 hit | docs missed |
| V18 | hygiene | in `<work-root>`: `rg -n "[0-9]{10}-[a-z0-9-]+-(plan\|proposal\|patch\|memo\|imagine)" tools/loot_worth.py ExpeditionFramework/loot.json ExpeditionFramework/rules.json ExpeditionFramework/areas.json` | no hits | projex refs in source |

`\|` inside a table cell is the markdown escape for `|`: type a plain `|` in the command.

### Judgment Checks

| Check | Covers | Why not deterministic |
|---|---|---|
| J1 `balance.md` figures match the final run for every changed row; prose still true | C10 | prose-to-row mapping isn't machine-readable |
| J2 Step 4 per-row KO/clear moves noise-sized (≤ 2.5 pp on named-player rows; larger ones listed and explained) | C6 | noise vs mechanism needs the row's config |
| J3 new loot comments meet Source Hygiene rule 6 (name the rejected alternative) | V18 | rationale quality |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|---|---|---|
| C1 | V3 | before-figures reproduced |
| C2 | V4, V5 | identical; counters live |
| C3 | V6 | moves only where credits decide |
| C4 | V8 | after-worth and shares in band |
| C5 | V9, V15 | slices stay home |
| C6 | V1, V7, V10 | gate ≥ +3.0 each step |
| C7 | V12 | night deltas in band |
| C8 | V13, V14, V15 | dormant, rollable |
| C9 | V2, V16 | lint and BH unchanged |
| C10 | V17, J1 | docs current |

---

## Rollback Plan

Per-step rollback above. Whole plan: `projex-abandon.sh <repo-root> master projex/2612030522-loot-ladder-and-tier-3 --worktree` (base untouched in worktree mode); delete `<S>`.

---

## Notes

### Measurement design (the re-take the proposal asked for)
- **Worth a find:** `loot_worth.py`, exact expectation over the tables (no sampling), anchored by V3 to the proposal's before-figures so after-figures compare like with like.
- **Deeper chance:** the shipped curve, rounded down: floor averages Sump 15.0%, Annex/Foundry 14.8% (the proposal used 15.3%); the tool derives them from `floors`. Measured counterpart: tallies `deeper_found` / `finds_rolled`.
- **Night model:** cleared night = 6 room finds + 3 boss finds + jackpot mean + other credits (careful rows 4/6/8: credits_found − clear × jackpot mean). The proposal's model with every input measured, compared as deltas against the same-tool baseline, since "other" and clear rates moved with the combat queue.
- **KO:** matched gate after each sim step. In ef-sim, loot moves KO only through the dice stream.

### Risks
- Reshuffle drops the gate: margin +1.22 against ≈ ±0.35 noise; fallback in Step 4.
- Wrong value table → wrong targets: V3 anchors it; stop on mismatch.
- Parallel news and Substation merges touch `find_loot`, `sim.json`, docs: take the baseline on the current master; conflicts are append-only except `find_loot`'s tier line.
- EF `main` moves mid-execution (item stores): rebuild, re-baseline the current step.
- In game only (ef-sim can't see it): Annex deeper and Foundry finds now carry ammo and bandages (tier-2 supplies 3.9% / 2.5%), slightly easier nights; tier-1 finds gain junk and household goods (≈ 2% each).

### Follow-ups (not in this plan)
- Fitted-guns NE plan after EF `with.fit` (its own EF plan) and the user's answers: B rolled vs C fixed sets, bands 40%/good and 80%/excellent, the tier-3 boss gun, EF naming.
- EF: `expect.loot` applying the case area's `vars` (would let NE test gated slices in ef-sim).
- The proposal's open question "credits against items" (careful Annex credits vs the Sump's) stays with the user; this plan lands L1b as ruled.

### Open Questions
- (none blocking execution)

### Split decision
No split — size heuristic tripped (> 5 steps) but the steps are one measured sequence on the same files, each step's baseline being the previous step's output; Part F is already split out (needs EF).
