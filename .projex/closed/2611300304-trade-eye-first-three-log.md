# Execution Log: trade-eye-first-three

> **Status:** Complete
> **Started:** 20261130 04:21
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
> **Plan File:** .projex/2611300304-trade-eye-first-three-plan.md
> **Parent:** 2611300304-trade-eye-first-three-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611300304-trade-eye-first-three

## Pre-Check Results

```
REPO_ROOT=E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
BRANCH=master
PLAN_REL=.projex/2611300304-trade-eye-first-three-plan.md

PASS  Plan is committed (f9ea3bb projex(review): trade eye plans, with their revision)
WARN  Working tree has 3 uncommitted change(s)

PRE-CHECK PASSED
```

WARN: the 3 changes are other agents' untracked files (two imagine docs, a workshop bbcode); none is this plan's.
Worktree mode keeps them out of this execution; left alone.

## Steps

### 20261130 04:21 - Initialize
**Action:** `projex-worktree.sh` → branch `projex/2611300304-trade-eye-first-three` from `master` 292e697 (T1 squash),
worktree `.projexwt/2611300304-trade-eye-first-three`. Plan status `Ready` → `In Progress` committed as the first
commit on the ephemeral branch, not on `master` (orchestrator: the main checkout is not to be edited). Bootstrap: none
in the worktree (pack data + Python tools; ef-sim lives in scratch).
**Result:** worktree on 292e697.
**Status:** Success

### 20261130 04:30 - Step 0: Bind and reference run
**Action:** EF `main` = 5102997 (`projex: start execution of area-lockdowns`, touches only that plan's `.projex` file;
code = f144b15, the game.start squash). `git archive main` → scratch `ef/`, `dotnet build -c Release tools/EfSim`
(0 warnings, 0 errors). Worktree HEAD (= `master` 292e697 + the start commit) archived → scratch `base/`. From scratch:
`lint base` → `base-lint.txt`; `run base --runs 4000 --digest --tally` → `base-run.txt`; `ne_` lines → `ref-table.txt`,
`digest runs[` lines → `ref-digest.txt`; `base/tools/matched.py base/sim.json base-run.txt ref-table.txt ref-digest.txt`.
ButcherHunt (10445fe) `lint --with base`, `run --with base --digest`; EF samples (`docs/examples/Showcase`,
`docs/examples/Starter`, `samples/SampleArea`) `lint --strict` and `run --digest`.
Scratch folder is the orchestrator's `trades-lockdown/trade-eye-first-three/`, not the plan's `ne-trade-eye/`.
**Result:**
- W0: `lint night_expeditions: 0 error(s), 30 warning(s)`.
- Base run: `ef-sim night_expeditions: all checks passed`; 99 table lines, 99 digest lines; 56 `never picked` WARN lines.
- G0: `existing table rows identical: 99/99`, `existing digest lines identical: 99/99`, `gate: matched Foundry KO - Annex
  KO = +3.27 pp, bar +3.0: PASS`; exit 0.
- ButcherHunt: `lint butcher_hunt: 0 error(s), 0 warning(s)`, run exit 0. EF samples: lint --strict and run exit 0 each.
- E3: `docs/game.md` documents `game.save.networkUpgrade.KEY` (keys `WATER_TRADER`, `RETIRED_CHEMIST`,
  `RETIRED_RANCHER`, `RETIRED_FARMER`, `AQUACULTURE`, `RETIRED_GUNSMITH`) → E3 = yes.
- T1 rows (all `runs` 2000, no `game`): water 82 (Sump careful 999), 87 (Sump greedy 998), 92 (Foundry careful 1092);
  ranch 83, 88, 93; chem 84, 89, 94 (same areas/bots/seeds); chem-dust 97 (Sump careful 999), 98 (Foundry careful 1092).
- A2: `water_guide|chemistry_guide|hydroponic_guide` absent from `sim.json`; `chem-dust` = `chem` + `dream_dust` ×2;
  `chem` carries no dream dust or painkiller. `#dream_dust` and `#painkiller` tags exist (`consumables.json`).
- A3: `wade`, `dive`, `dash`, `stim`, `take_stim`, `decoy` present; `decoy` `"mod": "val.ergo + 5"`.
**Status:** Success

### 20261130 04:33 - Step 1: Trade values
**Action:** `rules.json` `values`: after `melee_reach` (comma added), the plan's comment, the nine `trade_*` values with
upgrade terms (E3 = yes), the `eye_*` comment and `eye_tainted`, `eye_unjumped`, `eye_sneak`, verbatim. CRLF kept.
**Result:** V1: `lint night_expeditions: 0 error(s), 30 warning(s)`; sorted WARN lines identical to `base-lint.txt`.
V2: `game.start.` / `networkUpgrade` hits only `rules.json:145–153` (9 lines, 6 with an upgrade term).
**Status:** Success

### 20261130 04:38 - Step 2: Water merchant
**Action:** `events.json`: `tainted.enter` gains the water merchant `EYE(ne_eye_water_tainted)` and the chemist
`EYE(ne_eye_chem_tainted)` (`val.trade_chemist && !val.trade_water_merchant`); the `wade` failure `cond` gains
`{ "when": "val.eye_tainted", … ne_eye_tainted_safe }` between `player.immune` and the sickness branch; `sunken.enter`
(one-line array reflowed) gains `EYE(ne_eye_water_sunken)`; `dive` bleed `when` + `&& !val.trade_water_merchant`;
`vent.enter` gains `EYE(ne_eye_water_vent)`; `dash` failure wraps the `pick_item` in the plan's `cond` (water merchant:
halve, `ne_eye_water_vent_dash`), with a one-line comment above. `areas.json` `sump_flood`: comment + `EYE(ne_eye_water_flood)`
before the `hazard`; `harder` → `"val.trade_water_merchant ? 0 : 1"`. `EYE(K)` written as the plan defines it (say
`tone: hint` + `add run.eye_reads 1`).
**Result:** lint: the only errors are 7 `missing text` for this step's keys (text lands in Step 5); no expression or
shape error; 30 warnings. CRLF kept in both files.
**Status:** Success (lint clean after Step 5)

### 20261130 04:45 - Step 3: Chemist
**Action:** `events.json` `take_stim`: param `knows: 0`; `run.stim` `(arg.tested || arg.knows) && run.natural <= 3 ? 5 :
run.natural`; the `ne_eye_chem_cooler_sorted` `if` after the tested line, with a comment on why `knows` is its own param
(the tested lines name an item). `cooler.enter` gains `EYE(ne_eye_chem_cooler)`; `cooler` `stim` → `take_stim { knows }`,
`test` → `{ tested: 1, knows }`; `cooler2` `stim` → `{ second: 1, knows }`; `med_card` unchanged. Info lines: the two
gamble lines `when: !val.trade_chemist` (stim2 keeps `tone: bad`), each `stim` gains `ne_eye_chem_stim_info` (`good`,
`when: val.trade_chemist`); one comment above `cooler` `stim` (both `stim` buttons reflowed to multi-line). `rules.json`
`standoff`: the chemist-only `run.withdrawal = 0` after `standoff_over = 0`; `{ "trade_eye_standoff": {} }` after the food
hint; new effect `trade_eye_standoff` after `standoff` with the plan's comment, the chemist withdrawal set + `EYE`, and
the rancher `EYE(ne_eye_ranch_animals)` (Step 4's). `events.json` `standoff` choice `dose` after `smokes`, with the
comment (payment like smokes; no roll and why).
Checked: info entries take `when` (EF `PackLoader` info doc comment); `run.commissary` is the Commissary area var
(`areas.json` `vars.commissary: 1`); `#rival`, `#enforcer` tags exist.
**Result:** lint: only `missing text` errors (15 keys, all Step 5's; the 16th, `ne_eye_ranch_heard`, is Step 4's);
WARN lines identical to base. CRLF kept.
**Status:** Success (lint clean after Step 5)

### 20261130 04:50 - Step 4: Rancher
**Action:** `rules.json` `meet_fight` `cond`: new first branch `val.eye_unjumped` → `trade_eye_unjumped` + `standoff
{ comeback }`, with the plan's comment; new effect `trade_eye_unjumped` after `meet_fight` (rancher
`EYE(ne_eye_ranch_heard)`), one-line comment. `events.json` standoff `sneak` mod → `val.ergo + val.eye_sneak`; `decoy`
mod → `val.ergo + 5 + val.eye_sneak`. The rancher standoff line was written in Step 3.
**Result:** lint: 16 `missing text` errors (exactly the 16 plan keys), nothing else; WARN lines identical to base.
Issue: `sed -i` turned `events.json` to LF; converted back to CRLF (`git diff --stat` 4 lines, as intended).
**Status:** Success (lint clean after Step 5)

### 20261130 04:55 - Step 5: Text
**Action:** self-executed (no do-projex: one scripted append). Scratch `append_text.py` appends to each CSV a header
`# Trade eye: what a trade reads in a room ({0} is a number or the item)` (English in all three, as every existing
section header is) and the plan's 16 keys in the plan's order, en/ja/zh text verbatim from the plan table; CRLF, no BOM;
asserts no `"` and no padded value.
**Result:** each CSV 1272 → 1289 lines (+17); keys on lines 1274–1289 in all three; `{0}` sets equal per key; no padded
values (V5 script). V1: `lint night_expeditions: 0 error(s), 30 warning(s)`, sorted WARN lines identical to base.
**Status:** Success

### 20261130 05:02 - Step 6: Sim rows, bots, tally
**Action:** scratch `edit_sim.py` (asserts each anchor once, CRLF kept): the 8 bot rules `["feed", "smokes"]` →
`["feed", "dose", "smokes"]` (asserted exactly 8); kit `chem-guide` after `chem-dust` = `chem-dust` items +
`{ "id": "chemistry_guide" }`, same credits/bag_space; `tally` + `"eye_reads", "doses_given"`; `expect.offered` + `"dose"`;
13 rows appended (99–111): twins of every T1 base row on `water`/`ranch`/`chem`/`chem-dust`, in base-row order —
99 water Sump careful 999 `start.water_merchant` (base 82), 100 ranch `start.rancher` (83), 101 chem `start.chemist`
(84), 102–104 the same on Sump greedy 998 (87–89), 105–107 Foundry careful 1092 (92–94), 108 chem-dust Sump careful
999 `start.chemist` (97), 109 chem-dust Foundry careful 1092 `start.chemist` (98); 110 guide row `chem-guide` Sump
careful 999, no `game`; 111 upgrade row ranch Sump careful 999 `"save.networkUpgrade.RETIRED_RANCHER": 1`. Every T1 kit
already had a Sump careful row, so no extra base row. `tools/matched.py` (scratch `edit_matched.py`): `EYE_TWINS` =
the 11 twins with their base rows plus (97, 110) and (83, 111), and the `trade eye twins (information)` block after the
gate line; header comment updated; exit code untouched. No `PAIRS`/`EXCLUDED` change.
**Result:** lint `0 error(s), 30 warning(s)`; the run is Step 7.
**Status:** Success

### 20261130 05:25 - Step 7: Identity and measurement
**Action:** self-verified (no verify-projex: identity is a byte comparison, the band a table lookup). From scratch:
`run <work-root> --runs 4000 --digest --tally` → `new-run.txt`; `tools/matched.py sim.json new-run.txt ref-table.txt
ref-digest.txt`; scratch `compare.py` (rows 0–98 table/digest/tally, WARN and other lines, hashes); ButcherHunt
`lint --with` / `run --with --digest` and EF samples `lint --strict` / `run --digest` against the worktree, `cmp` with
base. Probes (scratch pack copies, `sim.json` runs replaced, `expect` dropped) for twins whose KO came out above base.
Fix: `matched.py` info block columns widened (a 9-wide `runs[100]` ran into the next column).
**Result:**
- V4: `ef-sim night_expeditions: all checks passed` (`dose` offered); `existing table rows identical: 99/99`,
  `existing digest lines identical: 99/99`; `gate: matched Foundry KO - Annex KO = +3.27 pp, bar +3.0: PASS` (= G0);
  exit 0. Hashes: rows 0–98 table/digest `d6e90d256550a1fc` / `be0958a5514c87f3` = base; all 112 rows
  `66916fe702ed1527` / `88dcaa1b75d44d7a`. Tally: every old column of rows 0–98 identical; WARN lines 56 = 56, none
  gone or new; every other output line identical.
- V6: `eye_reads` 0 in rows 0–98; > 0 in every new row (0.06 to 1.08). `doses_given` 0.26 (108), 0.17 (109), 0.26
  (110), 0 everywhere else (plain `chem` twins included).
- V7: row 110 (`chem-guide`) and 108 (`chem-dust` + `start.chemist`) both `4000 17.4% 15.5% 84.5%`; row 111 (upgrade)
  and 100 (`start.rancher`) both `4000 26.9% 15.1% 84.9%`.
- V8: ButcherHunt lint (`0 error(s), 0 warning(s)`) and run (25 digest lines) byte-identical to base; Showcase, Starter,
  SampleArea lint and run byte-identical.
- V9: `trade eye twins (information)` block, 13 lines.
- V3: events.json 15, rules.json 9, areas.json 2.
- Twins (cleared / KO %, base → twin): Sump careful water 15.6/15.7 → 16.1/16.0, ranch 25.7/14.9 → 26.9/15.1, chem
  16.3/16.2 → 16.4/16.1, chem-dust 16.3/16.2 → 17.4/15.5; Sump greedy water 35.1/43.2 → 33.2/44.0, ranch 51.4/32.2 →
  49.6/33.3, chem 34.2/44.1 → 34.7/43.5; Foundry careful water 4.8/23.3 → 4.8/23.3, ranch 7.1/21.3 → 7.4/21.4, chem
  4.4/24.4 → 4.7/23.1, chem-dust 4.4/24.4 → 5.4/23.7. Beside them: knife Sump careful `[10]` 17.6/15.5, handmade `[3]`
  47.4/9.1, SMG `[4]` 89.7/2.1; Foundry `smg-5med` careful `[8]` 35.0/21.1, handmade `[42]` 4.4/32.8, knife `[43]` 4.3/22.8.
- Band (Step 7 table): ceiling holds — every Sump twin KO ≥ 2.1 and clear ≤ 89.7, every Foundry twin KO ≥ 21.1 (21.4
  lowest) and clear ≤ 35.0 → Keep; no rancher or chemist twin below its ceiling row's KO, so no lever applied. Floor:
  the Sump careful twins (16–27% cleared, 15–16% KO) stay far from handmade 47.4/9.1 → Keep, gap reported (T3 and T4
  follow).
- "Twin above its base row's KO" (water careful +0.3, ranch careful +0.2, water greedy +0.8, ranch greedy +1.1, ranch
  Foundry +0.1): checked as a possible hurting edge; it is seed divergence, not an edge. Same seed, but any edge that
  changes one draw moves every later run onto other dice. Probes at 8000 runs: ranch greedy seeds 5101–5103 base KO
  33.9/33.8/33.1 (mean 33.6) vs twin 33.4/33.0/33.4 (33.3), cleared 49.9 → 51.2; water greedy 43.9/44.1/43.9 (43.97) vs
  43.2/44.0/43.2 (43.47); ranch Sump careful 14.0/14.4/15.1 (14.5) vs 14.7/15.2/14.4 (14.77); water Sump careful seeds
  5101–5109 base mean 15.70 vs twin 15.72; ranch Foundry careful 21.5/21.1/21.5 vs 21.5/20.9/21.9. Attribution probe for
  the water merchant (flood `harder` put back to 1, seeds 5101–5109): mean KO 15.63, the same as both. No edge raises KO.
**Status:** Success

### 20261130 05:45 - Step 8: Docs, builds, checks
**Action:** self-executed. `docs/rules.md` new `## Trades` after `## Trade tools` (the plan said "after `## The
peddler`"; Patrols and Trade tools now follow the peddler, and Trades belongs beside Trade tools): what makes a trade,
a start/upgrade/book table for the nine, the three trades' room table (rancher: "a group you meet in a room never strikes
first; a room ambush and the rat warren still jump you"), who is never in withdrawal and why, and "the other six trades
have their values but read nothing in a room yet". `docs/balance.md` new `## The trade eye` (last section): twin table
with differences, the knife/handmade/SMG and Foundry rows beside it, guide and upgrade rows equal to their twins, seed
divergence and the probes, chemist (scanner tests first, the dust is what pays), rancher (bots feed first, so the rows
measure the first strike), water merchant, the band verdict, "Rows 0–98 and their digests are unchanged". `docs/testing.md`:
rows `99–111` table entry, a "Trade eye twins" special-row note (shared bot rule with `dose`, identity, seed
divergence), tally counters eighteen → twenty with `eye_reads` and `doses_given`, a "Trade eye twins" bullet in the
`matched.py` section, positional coupling names `EYE_TWINS`. `docs/extending.md` new `## Trades` after "Changing what is
there": the nine values, `val.night_expeditions.trade_X`, a widening `replace` patch, a modded start, the `eye_*` values
and the two shared effects as hook points. `docs/reputation.md` and `docs/ledger.md`: a dose counts as smokes do.
`README.md`: a "Before you go" line on trades; install line → an Expedition Framework "that reads `game.start` and the
network upgrades (see its changelog) or later".
Builds and checks (after Step 7's data, before these docs; docs are not packaged as data): NE `dotnet build
NightExpeditions.csproj -c Release` with absolute `-p:GameManaged`, `-p:ZohApi`, `-p:ZohApi2` (game `Mods/ZohFramework`)
and `-p:InstallDir=<scratch>/ne-install/`, again `-p:SelfTests=true` → `ne-install-st/`; EF (scratch export of `main`)
`ExpeditionFramework.csproj -c Release` plain / `-p:SelfTests=true` / `-p:DevTools=true` → scratch `ef-install-*`; ZF
`tests/ScanCheck` on all five installs; EF `dotnet run -c Release --project tests/Sim` (scratch export of `main`);
`tools/rumour_keys.py`; `tools/zoh_members.py <ZF checkout>`.
**Result:** V10: `docs/rules.md:198 ## Trades`, `docs/extending.md:310 ## Trades`, `docs/balance.md:381 ## The trade
eye`, `README.md:71` names `game.start`; `dose` in reputation 1, ledger 1, testing 5. V11: NE plain and SelfTests `0 個警告
0 個錯誤` (fresh DLLs, distinct; installed `events.json` carries `dose`); EF plain/SelfTests/DevTools `0 個警告 0 個錯誤`;
ScanCheck on each of the five: `HARD FLAGS: 0`, `PENDING: 0`, `CAPABILITIES: none`; EF `tests/Sim`: `All checks
passed`; `rumour_keys.py` exit 0 (`missing: 0`, mismatches 0); `zoh_members.py` exit 0 (`problems: 0`). Nothing
installed into the game's `Mods` folder.
**Status:** Success

### 20261130 05:50 - Completion
**Action:** criteria walk; quality pass over `master..HEAD` (every edit loads in ef-sim lint and run and in both NE
builds; comments state present behaviour and name their rejected alternative where they make a choice; no projex
ids, plan labels or step numbers in any shipped file: grep of added lines clean; CRLF kept in every data, text and doc
file); worktree `bin/`, `obj/` removed (build output went to scratch `-p:InstallDir`); scratch (EF export, base copy,
probe packs, run outputs, installs) left in the executor's own scratch folder outside the repo. Plan: status
`Complete`, `Log` line, criteria ticked.
**Result:** C1 ✓ V1, V2 | C2 ✓ V1, V3, V6 | C3 ✓ V1, V3, V6 (`dose` offered; `doses_given` only in 108–110) | C4 ✓ V1,
V3, V6 | C5 ✓ V1, V5 (ja/zh are the plan's drafts, for the user to review) | C6 ✓ V4 99/99 ×2, gate +3.27 = G0 PASS, V8 |
C7 ✓ V4, V6, V7 | C8 ✓ V9, `docs/balance.md` § The trade eye, band verdict Keep (ceiling holds, floor gap reported) |
C9 ✓ V10 | C10 ✓ V11. Judgment: in-game chemist/gunsmith check not run (no game launch; by hand only, not required).
**Status:** Success

## Deviations

- **Start commit on the ephemeral branch:** plan status `Ready` → `In Progress` committed as the branch's first commit
  (3351b3f), not on `master`: the orchestrator forbade edits in the NE main checkout.
- **Scratch folder:** the orchestrator's `trades-lockdown/trade-eye-first-three/`, not the plan's `ne-trade-eye/`.
- **Per-step lint:** Steps 2–4 commit with `missing text` lint errors for their own keys (text is Step 5, as the plan
  orders it); lint is 0 errors from Step 5 on.
- **`take_stim` comment:** one added comment line names why `knows` is its own param (the tested lines name an item).
  The vent `cond` and the `cooler` info `when`s carry one-line comments; the `trade_eye_unjumped` effect a one-line
  comment.
- **`docs/rules.md` placement:** `## Trades` after `## Trade tools` (which now follows the peddler and patrols).
- **`matched.py`:** `EYE_TWINS` also holds (97, 110) and (83, 111), so the guide and upgrade rows print beside their
  base; columns widened after the first run (Step 7).
- **Twin KO above base:** the Step 7 table says "bug"; investigated with multi-seed probes and found to be seed
  divergence (Step 7), so no data change.
- **No task-list tool** used; steps tracked in this log.

## Issues Encountered

- `sed -i` (Git Bash) writes LF: `events.json`, `docs/testing.md`, `tools/matched.py` converted back to CRLF after it.
- Bash heredocs with quotes failed in the tool's shell; scripts were written to scratch files instead.
- The tool's `python` shim passes `|` to cmd: a probe-spec separator changed to `@`.

## Data Gathered

See Step 7 (twins beside base, knife, handmade, SMG; probes) and `docs/balance.md` § The trade eye. Hashes: base
(99 rows) table `d6e90d256550a1fc` / digest `be0958a5514c87f3`; this branch (112 rows) `66916fe702ed1527` /
`88dcaa1b75d44d7a`, rows 0–98 = base.

## User Interventions

### 20261130 04:21 - Before Step 0: orchestrator dispatch
**Context:** dispatch by the projex orchestrator (not the human) after review 2611300320-trade-eye-review.md (Revise,
already folded into the plan).
**User Direction:** worktree mode; ef-sim from EF `main` (not the parallel area-lockdowns branch); no EF edits; builds
to scratch `-p:InstallDir`; no edits in the NE main checkout; do not close; leave the worktree clean; apply the plan's
named lever if a ceiling trips, else stop.
**Action:** followed; no ceiling tripped, so no lever.
**Result:** all checks pass.
**Impact on Plan:** start commit on the branch (Deviations).

### 20261130 - Close: ja/zh review (close-projex, orchestrator's direction)
**Context:** the brief requires native ja/zh in NE's voice; Step 5 wrote the plan's drafts verbatim.
**Action:** each of the 16 keys read against the pack's existing lines for the same rooms; 10 ja and 9 zh values
reworded (commit 19cfc42 `fix(text): trade eye lines read natively in ja and zh`): sickness as poisoning (毒/中毒, not
an upset stomach); the pack's own words for the cooler's ampoules (小瓶/药瓶), the foam tray (泡沫内胆) and the Sump's
bore (トンネル/隧道); ja health loss as 体力を {0} 失った; calques of "drip line" removed; ja `打って` (injecting) →
`薬が切れて`; ja `食事` → `餌を漁っている` for animals; zh `牲口` (livestock) → `动物`. en unchanged; per-key table in
the walkthrough.
**Result:** V5 pass (same lines, `{0}` sets equal, no padded value); lint 0 errors / 30 warnings; the final run is
byte-identical to Step 7's `new-run.txt` (text does not reach the sim's digests).
**Impact on Plan:** C5 holds; ja/zh no longer drafts.
