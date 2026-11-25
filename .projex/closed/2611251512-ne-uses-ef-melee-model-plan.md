# Night Expeditions reads the framework's melee model; private model and ne_* names go

> **Status:** Complete
> **Completed:** 2026-11-25
> **Walkthrough:** 2611251512-ne-uses-ef-melee-model-walkthrough.md
> **Author:** Sonnet 5.5 (Plan)
> **Parent:** Orchestrator
> **Log:** 2611251512-ne-uses-ef-melee-model-log.md
> **Source:** Direct request (orchestrator brief): a weapon should have one universal model with per-weapon override or modifier
> **Related Projex:** 2611251512-melee-model-in-ef-plan.md (EF repo; Requires: this plan is stacked on its execution) | 2611151326-melee-model-plan.md (closed; the private model this plan retires) | 2611151326-melee-model-walkthrough.md | 2611151422-melee-model-execution-audit.md | 2611151429-melee-model-rationale-comments-patch.md
> **Worktree:** Yes. Orchestrator-decided; the main checkout also holds untracked `.projex/*imagine*` and `.projex/*eval` drafts, `art-reference/` and `workshop/screenshots/` that must stay untouched. Branch from `master`: `projex/2611251512-ne-uses-ef-melee-model`, work-root `.projexwt/2611251512-ne-uses-ef-melee-model`.
> **Executor:** execute-projex (Sonnet), worktree mode. Offline only: no game, no install.

---

## Summary

NE's melee numbers already come from a model over the game's weapon facts (`rules.json` `values`, curated `ne_*` overrides, the `makeshift` tag). The framework now owns the same model (2611251512-melee-model-in-ef-plan.md). NE deletes its copy: `melee_sides`, `melee_bonus`, `melee_price` and the four curated/`makeshift` entries leave `rules.json`; the melee action and the auto-equip order read `val.expedition_framework.melee_sides` and `val.expedition_framework.melee_bonus`. NE keeps what is its own: `melee_mod`, `melee_reach` (the rush refund), the d20 check, the swing effects, soft/stun rules. **Every number NE plays stays the same**: a planner dry run (below) gave byte-identical `ef-sim` output.

**Scope:** `ExpeditionFramework/rules.json`, `ExpeditionFramework/combat.json`, `ExpeditionFramework/kit.json`, `docs/melee.md`, `docs/extending.md`, `docs/rules.md`. `sim.json` is unchanged. No C#, no Localization.
**Estimated Changes:** 6 files, about −30/+35 lines (rules −12, combat 3 reads, kit 1 read, melee.md rewrite of the model half, extending.md ~12, rules.md 1).

---

## Scope Decisions (recorded for orchestrator approval)

Decisions 1, 2 and 4 are the EF plan's (see 2611251512-melee-model-in-ef-plan.md); this plan carries the NE consequence of each.

| # | Question | NE consequence |
|---|---|---|
| 1 | Melee in | NE stops owning the die/to-hit formulas; reads the framework's. Same inputs (`cells`, `reach`, `price`, `purposes`) and same constants, so same outputs. |
| 2 | Firearms | Out. NE's `gun_damage`, `shot_mod`, `heavy_gun`, `ergo`, `jam` stay in `rules.json` untouched: they are NE's own tuning of the game's gun stats and EF has no table to replace them with. |
| 3 | How NE consumes | Through the framework's cross-pack value read, `val.expedition_framework.NAME`. NE overrides nothing privately. A pack can still replace the framework's value for everyone with a `patch` on `expedition_framework:values.melee_sides`; `docs/rules.md` names that. NE keeps its own values only for NE mechanics (`melee_mod`, `melee_reach`). |
| 4 | Generic EF | The `makeshift` tag goes: the framework carries the shiv's and pipe's -1 as `bonus_adj` on their ids. NE's `stun_gun` (`ne_sides` 3, `ne_bonus` 1) and `hatchet` (`ne_sides_adj` 3) curation moves to the framework's `sides`/`bonus` and `sides_adj` (same numbers, same ids). NE keeps `non_lethal` on `tazer`, `stun_baton`, `stun_gun`: that is NE's rule, not the framework's. |

Numbers do not change anywhere (no deliberate balance change in this plan), so the proof is identity, not a band.

---

## Objective

### Problem / Gap / Need
Two copies of one model (EF's table before the EF plan, NE's `values` after) is one too many; once the framework has the model, NE's private names (`ne_sides`, `ne_bonus`, `ne_sides_adj`, `ne_bonus_adj`, tag `makeshift`) would be a second vocabulary for the same four numbers.

### Success Criteria
- [ ] SC1 — `rules.json` has no `melee_sides`, `melee_bonus`, `melee_price` values, no `ne_sides`/`ne_bonus`/`ne_sides_adj`/`ne_bonus_adj` anywhere in NE, no `makeshift` tag entry; `melee_mod` and `melee_reach` remain; `stun_gun`, `tazer`, `stun_baton` keep `non_lethal`.
- [ ] SC2 — the melee action's order and check, and the auto-equip order, read `val.expedition_framework.melee_sides` / `melee_bonus`; `sim.json`, `combat.json` (other than those reads) and `kit.json` unchanged.
- [ ] SC3 — `lint` output byte-identical to the baseline (0 errors, the baseline's warnings, same lines).
- [ ] SC4 — `run --runs 2000 --digest --tally` and `--runs 4000 …` outputs byte-identical to the baseline (the rows, the digests, the tallies, the checks line); `tools/matched.py` output identical.
- [ ] SC5 — the 14-weapon probe (13 game melee weapons with measured facts, plus a fictional mod weapon) digest output byte-identical to the baseline probe.
- [ ] SC6 — docs state current behaviour: `melee.md` describes NE's use of the framework's model, the curated names are the framework's (`sides`, `bonus`, `sides_adj`, `bonus_adj`), the weapon table keeps its numbers and drops the `Framework's table` column; `extending.md` and `rules.md` follow.
- [ ] SC7 — the main checkout's tracked files and its untracked drafts are untouched.

### Out of Scope
- Any balance change; firearms; the `non_lethal`/`stun` soft-hit rules; sound; the area/ledger/rival systems.
- Committing or editing the untracked `.projex/*imagine*`, `.projex/*eval`, `art-reference/`, `workshop/screenshots/`.

---

## Context

### Current State
- `rules.json` `values`: `melee_price`, `melee_sides` (`ne_sides > 0 ? ne_sides : clamp((cells + 2*reach + 2)/3, 3, 12)`, plus `ne_sides_adj`, floor 1), `melee_bonus` (`ne_sides > 0 ? ne_bonus : clamp(1 - purposes - #makeshift + melee_price, -2, 2)`, plus `ne_bonus_adj`), `melee_reach` (`run.rushing && item.reach >= 6 ? 1 : 0`), `melee_mod`. `item_stats`: `stun_gun` (non_lethal, ne_sides 3, ne_bonus 1), `glass_shard_shiv` and `pipe_weapon` (makeshift), `hatchet` (ne_sides_adj 3), `tazer`/`stun_baton` (non_lethal).
- Uses: `combat.json` melee action (`order`, check `mod`, `swing_hit` `sides`) and `kit.json` auto-equip `order`: three `val.melee_sides` reads, three `val.melee_bonus` reads (`combat.json` order and mod, `kit.json` order; confirm with grep in Step 1). `melee_reach` and `melee_mod` are read in the same check `mod`.
- `docs/melee.md` documents the four values and the `ne_*` curation; `docs/extending.md` § Items teaches modders `ne_sides`/`ne_bonus`/`ne_sides_adj` and the `makeshift` tag; `docs/rules.md` lists the melee values as patchable `values.NAME`.
- `sim.json` kits carry measured facts as props (`combat_knife`, `pack_baton`), so the framework's values read the same facts in ef-sim as in game.
- NE's pack id: `night_expeditions` (lint's last line); areas `ne_sump`, `ne_annex`, `ne_foundry`.

### Key Files

> Quick reference — detailed changes are in Implementation below.

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/rules.json` | Values, item_stats | Delete the three model values, the `ne_*`/`makeshift` entries, their comment; keep `melee_mod`, `melee_reach` and the `non_lethal` tags |
| `ExpeditionFramework/combat.json` | Melee action | Three reads → `val.expedition_framework.*` |
| `ExpeditionFramework/kit.json` | Night start auto-equip | Order reads → `val.expedition_framework.*` |
| `docs/melee.md` | Player/modder doc | Model half describes use of the framework's model; weapon table kept, last column dropped |
| `docs/extending.md` | Modding guide | `item_stats` example and bullets use `sides`/`bonus`/`sides_adj`/`bonus_adj`; no `makeshift` bullet |
| `docs/rules.md` | Patch table | Melee values row names the framework's values |

### Dependencies
- **Requires:** 2611251512-melee-model-in-ef-plan.md executed. NE's checks run against that plan's EF code: before it merges to EF `main`, point them at the EF worktree (below).
- **Blocks:** nothing.

### How NE's offline checks point at EF code
`ef-sim` reads the framework from its own source tree (`<ef-sim.exe folder>/../../../../..`), so the EF tree to test is chosen by which `ef-sim.exe` runs. Three names:

| Name | What | Where |
|---|---|---|
| `<ef-before>` | EF at the EF plan's base commit, pristine, with its own built ef-sim | `<scratch>/ef-base` from the EF plan's Step 0 if it still exists; else re-create: `git -C <ef-repo-root> archive <EF_BASE> \| tar -x -C <scratch>/ef-base` and `dotnet build -c Release tools/EfSim` there. `EF_BASE` = full SHA the EF branch was cut from (the EF execution log records it; also `git -C <ef-repo-root> merge-base main projex/2611251512-melee-model-in-ef` while the branch exists) |
| `<ef-after>` | EF with the model | the EF execution worktree, `<ef-repo-root>/.projexwt/2611251512-melee-model-in-ef`, or EF `main` once that plan is closed and merged; `dotnet build -c Release tools/EfSim` there (no game needed) |
| `<ne-before>` | NE at the baseline | `git -C <ne-repo-root> archive <NE_BASE> \| tar -x -C <scratch>/ne-base`, `NE_BASE` = full SHA of `master` at worktree creation (`git rev-parse master`). Pinned, so concurrent commits to master cannot move the baseline |

`E0=<ef-before>/tools/EfSim/bin/Release/net8.0/ef-sim.exe`, `E1=<ef-after>/tools/EfSim/bin/Release/net8.0/ef-sim.exe`, `W=<work-root>`. Before = `E0` on `<ne-before>`; after = `E1` on `W`. The only differences are therefore this plan's NE edits plus the EF plan's code.

### Constraints
- Docs current-behaviour only (no "now", "used to", "as before", "no longer", changelog, compat). Stage by explicit path; never push; full SHAs in git commands; no `HEAD~`/`^` refs.
- No `dotnet build` of NE (`NightExpeditions.csproj`) is needed: this plan edits JSON and docs. If run anyway: `-p:InstallDir=<scratch>/install/`.
- Scratch under `<scratch>`; remove `<scratch>/probe*` and the extracted trees when done. The worktree must be clean at close.
- Nothing is edited in the main checkout; its dirty state (untracked drafts) is recorded before and compared after (V12).

### Assumptions
- A1: `val.expedition_framework.NAME` compiles as the EF plan's loader feature specifies (dry-run confirmed: lint `0 error(s), 31 warning(s)`, identical to baseline).
- A2: the framework's curated entries equal NE's (stun_gun 3/+1, hatchet +3 sides, shiv and pipe -1): EF plan Decision 4, checked by V5.
- A3: `item_stats` numbers merge across packs and NE's entries for `stun_gun` etc. keep only tags: tags add up (`docs/items.md`).

### Impact Analysis
- **Direct:** the six files.
- **Adjacent:** `swing_hit` `sides` argument, equip order, `melee_reach`/`melee_mod` (read in the same `mod`), `tools/matched.py` (reads `sim.json` + run output, unchanged).
- **Downstream:** other mods' weapons keep getting model numbers (now from the framework); a mod's `ne_sides*` entries (none known) stop doing anything, since NE's names are gone: it is unreleased.

---

## Implementation

### Overview
Baseline first (no edits). Then data (`rules.json`, reads), then docs, then after-run and identity checks. One commit per step with `stage-n-commit`, explicit paths, `<work-root>` as repo argument. Do-Projex: Encouraged on Step 3.

### Step 1: Worktree, pins, baseline (no edits)

**Objective:** Capture NE's current output with the EF code that existed before the EF plan.
**Confidence:** High
**Depends on:** 2611251512-melee-model-in-ef-plan.md executed (so `<ef-after>` exists); `<ef-before>` exists or re-created as above.

```bash
{projex-scripts}/projex-worktree.sh <ne-repo-root> projex/2611251512-ne-uses-ef-melee-model master
NE_BASE=$(git -C <ne-repo-root> rev-parse master)       # log it; must equal the worktree's start commit
git -C <ne-repo-root> status --porcelain > <scratch>/ne-main-status-before.txt     # V12 reference (untracked drafts are listed)
mkdir -p <scratch>/ne-base && git -C <ne-repo-root> archive $NE_BASE | tar -x -C <scratch>/ne-base
mkdir -p <scratch>/ne-before
E0=<ef-before>/tools/EfSim/bin/Release/net8.0/ef-sim.exe
$E0 lint <scratch>/ne-base > <scratch>/ne-before/lint.txt 2>&1; echo $? > <scratch>/ne-before/lint.exit
$E0 run <scratch>/ne-base --runs 2000 --digest --tally > <scratch>/ne-before/run-2000.txt 2>&1; echo $? > <scratch>/ne-before/run-2000.exit
$E0 run <scratch>/ne-base --runs 4000 --digest --tally > <scratch>/ne-before/run-4000.txt 2>&1; echo $? > <scratch>/ne-before/run-4000.exit
python <scratch>/ne-base/tools/matched.py <scratch>/ne-base/sim.json <scratch>/ne-before/run-2000.txt > <scratch>/ne-before/matched-2000.txt 2>&1; echo $? > <scratch>/ne-before/matched-2000.exit
python <scratch>/ne-base/tools/matched.py <scratch>/ne-base/sim.json <scratch>/ne-before/run-4000.txt > <scratch>/ne-before/matched-4000.txt 2>&1; echo $? > <scratch>/ne-before/matched-4000.exit
```

Probe (13 game melee weapons with measured facts + one mod weapon, 56 rows). Write `<scratch>/mkprobe.py` (outside any repo):

```python
import json,sys
src,dst=sys.argv[1],sys.argv[2]
sim=json.load(open(src,encoding="utf-8"))
facts={"glass_shard_shiv":(3,3,8,0),"box_cutter":(4,4,28,2),"skinning_knife":(4,4,100,0),"kitchen_knife":(5,5,45,1),
 "combat_knife":(5,5,75,0),"pipe_weapon":(6,5,15,0),"crowbar":(6,6,75,1),"hatchet":(6,4,55,1),"tazer":(6,3,100,0),
 "stun_baton":(6,6,165,0),"kitchen_cleaver":(8,5,65,1),"combat_machete":(9,9,185,0),"stun_gun":(10,4,250,0),"pack_blade":(7,6,120,0)}
probe={"version":1,"kits":{},"bots":sim["bots"],"bridge":sim["bridge"],"runs":[],"tally":sim["tally"]}
seed=7000
for i,(c,r,p,u) in facts.items():
    k="w_"+i
    probe["kits"][k]={"credits":60,"items":[{"id":"bandage_item","count":3},
      {"id":i,"tags":["melee","weapon","in_hand"],"props":{"cells":c,"reach":r,"breadth":1,"price":p,"kinds":0,"purposes":u}}]}
    for bot in ("careful","greedy"):
        for area in ("ne_sump","ne_annex"):
            probe["runs"].append({"area":area,"kit":k,"bot":bot,"runs":1000,"seed":seed}); seed+=1
json.dump(probe,open(dst,"w",encoding="utf-8"),indent=1)
```

```bash
python <scratch>/mkprobe.py <scratch>/ne-base/sim.json <scratch>/probe-sim.json
cp -r <scratch>/ne-base <scratch>/ne-base-probe && cp <scratch>/probe-sim.json <scratch>/ne-base-probe/sim.json
$E0 run <scratch>/ne-base-probe --digest --tally > <scratch>/ne-before/probe.txt 2>&1; echo $? > <scratch>/ne-before/probe.exit
```

Runtime: 2000 runs about 2.5 minutes, 4000 about 5, probe about 2 (planner's machine). Run them concurrently if wanted.
Facts used by the probe are NE `docs/melee.md`'s measured table (cells, reach, price, purposes: shiv 3/3/8/0, box cutter 4/4/28/2, skinning 4/4/100/0, kitchen knife 5/5/45/1, combat knife 5/5/75/0, pipe 6/5/15/0, crowbar 6/6/75/1, hatchet 6/4/55/1, tazer 6/3/100/0, stun baton 6/6/165/0, cleaver 8/5/65/1, machete 9/9/185/0, stun gun 10/4/250/0) and `pack_blade` 7/6/120/0.
**Verification:** V0.
**If this fails:** a baseline command that exits non-zero is still the baseline; keep its exit file and output. Do not edit anything to make it pass.

### Step 2: `rules.json` and the reads

**Objective:** Drop the private model; read the framework's.
**Confidence:** High
**Depends on:** Step 1

**Files:** `ExpeditionFramework/rules.json`, `ExpeditionFramework/combat.json`, `ExpeditionFramework/kit.json`

**Changes:**

```jsonc
// rules.json item_stats  Before:
"tazer": { "tags": ["non_lethal"] },
"stun_baton": { "tags": ["non_lethal"] },
"stun_gun": { "tags": ["non_lethal"], "ne_sides": 3, "ne_bonus": 1 },
"glass_shard_shiv": { "tags": ["makeshift"] },
"pipe_weapon": { "tags": ["makeshift"] },
"hatchet": { "ne_sides_adj": 3 },
// After:
"tazer": { "tags": ["non_lethal"] },
"stun_baton": { "tags": ["non_lethal"] },
"stun_gun": { "tags": ["non_lethal"] },
```

`rules.json` `values`: delete `melee_price`, `melee_sides`, `melee_bonus` and the comment block above them; keep `melee_mod` and `melee_reach` with their comment (the 6-cell long-weapon line and the refund). Rewrite the `item_stats` comment that mentions `makeshift`/`ne_sides` (lines above `item_stats`): it keeps the non_lethal and revolver/soft_shells sentences and drops the makeshift/ne_* sentences. Add one comment on `melee_reach`: it reads the weapon's `reach` fact itself because the rush refund is NE's rule; the die and the hit bonus are the framework's (`val.expedition_framework.melee_sides` / `melee_bonus`).

`combat.json` melee action and `kit.json` equip order: replace every `val.melee_sides` with `val.expedition_framework.melee_sides` and every `val.melee_bonus` with `val.expedition_framework.melee_bonus` (do not touch `val.melee_mod`, `val.melee_reach`).
**Rationale:** the dotted form is the loader feature of the EF plan; `val.melee_sides` would now resolve to nothing in NE's pack (lint would report `no value named melee_sides`). Alternative rejected: keep thin aliases in `rules.json` (`"melee_sides": "val.expedition_framework.melee_sides"`), which is one more name for one thing.
**Verification:** V1, V2, V3.
**If this fails:** revert the three files; if lint reports a problem with the dotted read, the EF branch under test lacks the loader feature: stop and return to the orchestrator.

### Step 3: Docs

**Objective:** Docs describe NE's use of the framework's model, current behaviour only.
**Confidence:** High
**Depends on:** Step 2

**Files:**
- `docs/melee.md`: keep the opening idea (numbers come from what the game reports, not from a list of ids, so another mod's weapon gets numbers) but say they come from Expedition Framework's melee model (its `items.md` page names the formulas); keep NE's own rule, `melee_reach`, as a one-row table; remove the rows for `melee_sides`/`melee_bonus`/`melee_price` and the `makeshift` sentence; say the junk-grade shiv and pipe take 1 off through the framework's `bonus_adj`; curated numbers go in any pack's `item_stats`: `sides` above 0 replaces the model (`bonus` then used as given), `sides_adj` and `bonus_adj` add; update the "The model never reads `sides` or `bonus`…" paragraph to match (the framework reads them: `sides` above 0 switches both); keep the "when two melee weapons are in hand" sentence; keep the weapon table with its numbers, drop the `Framework's table` column and the `ne_sides_adj`/`ne_sides` annotations (say "curated by the framework" for hatchet and stun gun); keep the closing hatchet and stun gun sentence.
- `docs/extending.md` § Items: example `"my_maul": { "sides": 10, "bonus": -1 }`, `"my_hammer": { "sides_adj": 2 }`; bullet: "A melee weapon from any mod already gets a damage die and a hit bonus from its size, reach, price and other uses. `sides` (with `bonus`) replaces those numbers; `sides_adj` and `bonus_adj` add to them. See Melee weapons."; delete the `makeshift` bullet.
- `docs/rules.md` patch table row: "A check or a formula: `sneak_dc`, `home_dc`, `flee_dc`, `bribe`, `bait_dc` | `values.NAME` (`rules.json`)"; add: "The melee die and hit bonus | `expedition_framework:values.melee_sides` and `melee_bonus`; `melee_reach` is `values.melee_reach`". Keep line ~23 (rush rule) as is.
- Check `README.md` row linking melee.md still describes the page: change "the melee model's four values, curated overrides, the weapon table" to "how melee numbers come from the framework's model, curated overrides, the weapon table" if the old text names four values.
**Verification:** V9, V10, J1.

### Step 4: After-run and identity

**Objective:** Prove nothing NE plays changed.
**Confidence:** High
**Depends on:** Steps 2-3

```bash
cd <ef-after> && dotnet build -c Release tools/EfSim -v q
E1=<ef-after>/tools/EfSim/bin/Release/net8.0/ef-sim.exe; W=<work-root>; mkdir -p <scratch>/ne-after
$E1 lint $W > <scratch>/ne-after/lint.txt 2>&1; echo $? > <scratch>/ne-after/lint.exit
$E1 run $W --runs 2000 --digest --tally > <scratch>/ne-after/run-2000.txt 2>&1; echo $? > <scratch>/ne-after/run-2000.exit
$E1 run $W --runs 4000 --digest --tally > <scratch>/ne-after/run-4000.txt 2>&1; echo $? > <scratch>/ne-after/run-4000.exit
python $W/tools/matched.py $W/sim.json <scratch>/ne-after/run-2000.txt > <scratch>/ne-after/matched-2000.txt 2>&1
python $W/tools/matched.py $W/sim.json <scratch>/ne-after/run-4000.txt > <scratch>/ne-after/matched-4000.txt 2>&1
cp -r $W <scratch>/ne-after-probe && python <scratch>/mkprobe.py $W/sim.json <scratch>/ne-after-probe/sim.json
$E1 run <scratch>/ne-after-probe --digest --tally > <scratch>/ne-after/probe.txt 2>&1; echo $? > <scratch>/ne-after/probe.exit
```
(`cp -r $W` copies the worktree's `.git` pointer and `.projex`: ef-sim ignores both. Delete the probe copies afterwards.) Compare per V4-V8. Write the comparison and the weapon-by-weapon probe result into the execution log. Remove `<ef-after>`'s `bin`/`obj` only if `<ef-after>` is the EF worktree and the orchestrator will not reuse it (otherwise leave to the EF plan's cleanup).
**Verification:** V3-V8, V11, V12.

---

## Verification Plan

`B=<scratch>/ne-before`, `A=<scratch>/ne-after`, `W=<work-root>`, `BASE` = NE_BASE full SHA.

> Commands in the Command column use \`\|\` only as the markdown-table escape for \`|\`: type a plain \`|\` (pipe, alternation or shell pipe).

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V0 | SC3-SC5 | `cat $B/*.exit; wc -l $B/run-2000.txt $B/probe.txt` | exit files present; non-empty outputs (dry run: lint exit 0, runs exit 0, 197 lines for 2000-run output, 188 for the probe) | missing baseline |
| V1 | SC1 | `grep -nE 'melee_(sides\|bonus\|price)\|ne_sides\|ne_bonus\|makeshift' $W/ExpeditionFramework/rules.json` | no output | model left behind |
| V2 | SC1, SC2 | `grep -rnE 'val\.melee_(sides\|bonus)\|ne_sides\|ne_bonus' $W/ExpeditionFramework $W/docs $W/README.md $W/sim.json` | no output | stale reads or names |
| V3 | SC2 | `grep -c 'val.expedition_framework.melee_' $W/ExpeditionFramework/combat.json $W/ExpeditionFramework/kit.json` | `combat.json:3` and `kit.json:2` (counts of matching lines; the dry run: combat 3, kit 1 line, 2 reads) — confirm against `git diff BASE..HEAD` that every replaced read was a `val.melee_sides`/`melee_bonus` | missed read |
| V4 | SC3 | `diff $B/lint.txt $A/lint.txt && diff $B/lint.exit $A/lint.exit` | no output (dry run: `0 error(s), 31 warning(s)`, exit 0) | a changed load problem |
| V5 | SC4 | `cmp $B/run-2000.txt $A/run-2000.txt && cmp $B/run-4000.txt $A/run-4000.txt` | no output (byte-identical); `cat $A/run-*.exit` all 0; `grep -c 'all checks passed' $A/run-2000.txt` = 1 | any number moved |
| V6 | SC4 | `diff $B/matched-2000.txt $A/matched-2000.txt && diff $B/matched-4000.txt $A/matched-4000.txt` | no output | matched-row gate drift |
| V7 | SC5 | `cmp $B/probe.txt $A/probe.txt` | no output (every weapon row, digest and tally identical) | model ≠ model: curated entry or `makeshift` equivalence broken |
| V8 | SC5 | probe sensitivity control, once: in a scratch copy of `<ef-after>` change `hatchet` `sides_adj` 3 to 2, rebuild, run the probe: `cmp` against `$B/probe.txt` **differs** (dry run: 12 rows differ). Delete the copy | differs | a probe that cannot see a change proves nothing |
| V9 | SC6 | `git -C $W diff BASE..HEAD -- docs README.md \| grep '^+' \| grep -niE '\b(now\|used to\|as before\|no longer\|previously\|formerly\|changelog)\b'` | no output | changelog language |
| V10 | scope | `git -C $W diff --name-only BASE..HEAD` | only `ExpeditionFramework/rules.json`, `ExpeditionFramework/combat.json`, `ExpeditionFramework/kit.json`, `docs/melee.md`, `docs/extending.md`, `docs/rules.md`, optionally `README.md`, and this plan's `.projex/` files | stray edits (`sim.json` must not appear) |
| V11 | SC1 | `grep -c '"non_lethal"' $W/ExpeditionFramework/rules.json` compared with `git -C $W show BASE:ExpeditionFramework/rules.json \| grep -c '"non_lethal"'` | equal | non_lethal entries lost |
| V12 | SC7 | `git -C <ne-repo-root> status --porcelain \| diff - <scratch>/ne-main-status-before.txt` | no output | main checkout touched (its untracked drafts stay untracked) |
| V13 | cleanliness | `git -C $W status --porcelain` | empty | uncommitted work |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1: `melee.md` reads correctly: framework model named, NE's own rush rule kept, weapon table numbers equal the probe's facts and results | SC6 | prose quality |
| J2 (human, optional): in the game, debug kit → fight with crowbar and combat knife, the hits and log read as before | SC4 (game side) | needs the game; ef-sim models no real inventory |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| SC1 | V1, V11 | model gone, tags kept |
| SC2 | V2, V3, V10 | reads switched, nothing else |
| SC3 | V4 | identical |
| SC4 | V5, V6 | byte-identical |
| SC5 | V7, V8 | identical, and probe sensitive |
| SC6 | V9, J1 | no changelog words |
| SC7 | V12 | empty diff |

---

## Expected Results (planner dry run)

Pinned to EF `3cbf91792ecc594ffe5dd0d8f17a7b52143b63a0` and NE `2137c1f6125668d6b705a786872d150a29f11c27`; the EF plan's edits applied by hand in a scratch copy (loader change in `NamedValue`, `main.json` model, the four curated entries), then NE's `rules.json`/`combat.json`/`kit.json` edited as in Step 2. Results:

- lint (non-strict): both `0 error(s), 31 warning(s)` (zh.csv placeholder warnings), exit 0, output identical. `lint --strict` exits 1 on those warnings at baseline: that is why V4 compares output and exit code instead of expecting a clean strict lint.
- `run --runs 2000 --digest --tally`: exit 0 both, 197 lines, **byte-identical** (sha256 prefix `aca716f64d94`, valid only at these two pins; the executor's own hashes may differ if either repo moved).
- 14-weapon probe, 56 rows × 1000 runs: exit 0 both, 188 lines, **byte-identical** (`48089fb40881`). Control: `hatchet` `sides_adj` 3→2 made 12 probe rows differ (V8).
- `tests/Sim` of the EF copy with those edits: all checks passed (the EF plan adds its own tests).
- Not dry-run: 4000-run output and `matched.py` (same mechanism as the 2000 run; the executor proves them).

---

## Rollback Plan

Per-step rollback above. Full abandon: `projex-abandon` with `--worktree` (leave branch/worktree deletion to the user if blocked). Main checkout is untouched. Delete `<scratch>/ne-base*`, `ne-before`, `ne-after*`, `probe-sim.json`, `mkprobe.py`.

---

## Notes

### Risks
- Stacking: if the EF branch changes after NE's baseline was taken, `<ef-after>` must be rebuilt and Step 4 re-run; the baseline stays valid (pinned `<ef-before>` + `<ne-before>`).
- If the EF plan's `val.PACK.NAME` is renamed or dropped in review, Step 2's reads change with it (single sed over three files).
- Merge order: EF first (close it, merge to `main`), then NE; NE's `master` does not carry EF code, so a NE commit that reads `val.expedition_framework.melee_sides` fails to load against an older installed framework. Release both together.
- Other mods' weapons that set `sides`/`bonus` for another purpose switch to override semantics (none known; unreleased).
- The framework's concurrent patching (spawn/cast): if it lands before the EF branch is cut it is in both baselines; if after, it cannot affect these checks.

### Open Questions
- [ ] None blocking. Approval points are the EF plan's (firearms excluded; `val.PACK.NAME`; EF carries the four curated entries).
