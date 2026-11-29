# Execution Log: trade-tools-keys

> **Status:** Complete
> **Started:** 20261130 03:35
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
> **Plan File:** .projex/2611300305-trade-tools-keys-plan.md
> **Parent:** 2611300305-trade-tools-keys-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611300305-trade-tools-keys

## Pre-Check Results

```
REPO_ROOT=E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
BRANCH=master
PLAN_REL=.projex/2611300305-trade-tools-keys-plan.md

PASS  Plan is committed (cba7df5 projex(review): trade tools as keys plan)
WARN  Working tree has 8 uncommitted change(s)

PRE-CHECK PASSED
```

WARN: the 8 changes are other agents' files (T2/T3 plans and reviews, two imagine docs, a workshop bbcode); none
is this plan's. Worktree mode keeps them out of this execution; left alone.

## Steps

### 20261130 03:36 - Step 0: Initialize
**Action:** plan status `Ready` → `In Progress` on `master` (0b87153). `git merge-base --is-ancestor bf11eac master`
→ 0 (patrol close is on `master`). `projex-worktree.ps1` → branch `projex/2611300305-trade-tools-keys`, worktree
`.projexwt/2611300305-trade-tools-keys`. Bootstrap: none needed in the worktree (pack data + Python tools; ef-sim
lives in scratch).
**Result:** worktree on `master` 0b87153.
**Status:** Success

### 20261130 03:38 - Step 1: ef-sim, base outputs
**Action:** EF `main` = 01caa08 (only `.projex` commits after 4906d91: `git diff --stat 4906d91 main` outside
`.projex` empty; not the parallel `projex/2611300256-game-start-reads` branch). `git archive` → scratch, `dotnet build
-c Release tools/EfSim` (0 warnings, 0 errors). NE `master` 0b87153 archived → scratch `base`; `run --runs 4000
--digest --tally`, `lint`; table and digest lines split out. EF `tests/Sim` from the same scratch EF:
`dotnet run -c Release --project tests/Sim`.
**Result:** base `ef-sim night_expeditions: all checks passed`; lint `0 error(s), 30 warning(s)`; V4 on base →
`82 82 e0b97f285e102b70 72e5885c5a534198` = the plan's base hashes (`master` data unchanged since a9d2ca3). EF
`tests/Sim`: `All checks passed`.
**Status:** Success

### 20261130 03:42 - Step 2: `rules.json` tags and `home_dc`
**Action:** as the plan: `keycard` + `cmd_keycard` (with comment), `food` + `nutrifruit` (with comment), the 7 trade
tags after `food` under the plan's comment, `tool` list + 12 ids, `val.marked` before the `home_dc` comment,
`home_dc` `- val.marked`. Deviation (dead-rat decision, option (b)): the tag comment's last sentence "decoy is a live
animal let go in a standoff." → "decoy is a rat thrown wide in a standoff; the game keeps a dead rat's id and nothing
here can tell it from a live one, so the text holds for either."
**Result:** V1: `7`; the 4 lines (keycard :9, food :11, marked :100, home_dc :103). File CRLF, no BOM kept.
**Status:** Success

### 20261130 03:44 - Step 3: `events.json` and `kit.json`
**Action:** as the plan: `take_stim` `tested` line → `cases` (card line for `tested == 2`); standoff `decoy` after
`smoke_slip`; stranger `seeds` after `food`; vent hint `["#cutter", "#eng_card"]` and `eng_card` after `valve`; cooler
hint `["#scanner", "#assay", "#med_card"]`, `test` select `["#scanner", "#assay"]`, `med_card` after `test`; tainted
`test_water` after `clean`; `kit.json` `head_home` `info` marked line. Deviation (option (b)): the decoy comment
reworded: "A rat thrown wide (#decoy, the rancher's rats): every head and nose follows it ... A dead rat keeps the id
`rat` and no filter tells it apart, so the text throws it rather than lets it run: a live-animal text would show "it
bolts" for a carcass." The choice JSON itself is the plan's, unchanged.
**Result:** V2: `5`; `4`; `1`.
**Status:** Success

### 20261130 03:46 - Step 4: Text (en, ja, zh)
**Action:** appended the plan's 20-line block (header + 19 keys) to each CSV, CRLF, via a scratch script. Deviation
(option (b)): the four decoy lines rewritten so they hold for a live or a dead rat (thrown, not let loose):
- en: `ne_action_decoy,Throw one wide` | `ne_action_decoy_info,Toss your {0} across the floor and slip past while they
  look` | `ne_decoy_ok,You toss the {0} wide. It lands across the floor, every head and nose turns to it, and you're
  past before anyone looks back.` | `ne_decoy_fail,The {0} lands short, a step from your boots. Every eye follows
  it—to you.`
- ja: `遠くへ放る` | `{0}を床の向こうへ放り、その隙に抜ける` | `{0}を遠くへ放ると、床の向こうに落ちた。連中の目も鼻もそっちを向く。誰かが振り返る頃には、もう脇を抜けていた。` |
  `{0}は手前に落ち、足元から一歩のところに転がった。連中の目がそれを追い――こちらで止まった。`
- zh: `扔远点` | `把 {0} 扔到对面，趁他们看过去时溜过去` | `你把 {0} 远远扔了出去，它落在对面地上，所有人的眼睛和鼻子都转了过去。等有人回过头，你早已溜过去了。` |
  `{0} 扔近了，落在离你靴子一步远的地方。所有人的目光跟着它——落到了你身上。`
The other 15 keys are the plan's verbatim.
**Result:** V7: each CSV base 1252 → 1272 lines (+20); the same 19 keys in the same order; `{0}` count per key equal
across locales; no duplicate keys; no padded values; CRLF, no BOM.
**Status:** Success

### 20261130 03:48 - Step 5: `sim.json`
**Action:** the plan's 5 kits after `smg-large`; bots `careful` and `greedy` only (edited inside those two bot arrays
by a scratch script that asserts one match each; the same rule texts in the other 6 bots untouched): standoff
`["smoke_slip", "decoy", "sneak"]`, event list gains `med_card`, `eng_card`, `seeds`, `test_water` as the plan; the
plan's 15 rows `82–96`; `expect.offered` + `"decoy", "seeds", "med_card", "eng_card", "test_water"`. Deviation (new
scope from the T2/T3 reviews, orchestrator): kit `chem-dust` = `chem` + `{ "id": "dream_dust", "count": 2 }`, after
`farm`, and two base rows after row 96: `97` Sump `chem-dust` careful seed 999, `98` Foundry `chem-dust` careful
seed 1092 (no `game` pins).
**Result:** `sim.json` parses: 99 rows, 22 kits; rows 97/98 as above.
**Status:** Success

### 20261130 04:05 - Step 6: Prove against base and probe
**Action:** from the worktree with the Step 1 ef-sim: `lint`, `lint --strict`, `run --runs 4000 --digest --tally`
→ scratch `run.txt`; a scratch compare script (V4 hashes, rows 0–81 table/digest/tally, WARN and other lines);
`tools/matched.py sim.json run.txt base-table.txt base-digest.txt`; ButcherHunt `lint --with` and `run --with
--digest` against this NE and the base NE copy; `tools/rumour_keys.py`.
**Result:**
- V3: `ef-sim night_expeditions: all checks passed` (all 5 new offered ids offered).
- V4: run `99 99 d6e90d256550a1fc be0958a5514c87f3` (rows 0–98). Rows 0–96 alone: table `dd72fe1bf9a54ec8` = the
  probe's table hash exactly (every new row's numbers equal Appendix A); digest `439cc46017ceb67f` ≠ the probe's
  `7967535c7b9fff5b`: expected, the four decoy lines were rewritten (dead-rat decision), and a digest hashes the log
  text. Table identical to the probe proves no behaviour moved; only text did.
- V5: exit 0; `existing table rows identical: 82/82`; `existing digest lines identical: 82/82`; `gate: matched Foundry
  KO - Annex KO = +3.27 pp, bar +3.0: PASS`.
- V5b: tally lines `runs[0]`–`runs[81]` identical to base; every other non-row line identical.
- Run WARN lines 58 → 56: gone `bots.careful[10]` and `bots.greedy[10]` "never picked an option" (the `ranch` kit feeds
  its nutrifruit in standoffs); none new. As the plan predicted.
- V6: lint `0 error(s), 30 warning(s)`, whole output identical to base; `lint --strict` identical to base (both exit 1
  on the same 30 warnings; strict fails on warnings, base included).
- New rows (cleared / KO): Sump careful water 15.6/15.7, ranch 25.7/14.9, chem 16.3/16.2, fence 13.0/2.2, farm
  16.3/15.2, chem-dust 16.3/16.2 (knife `[10]` 17.6/15.5, handmade `[3]` 47.4/9.1); Sump greedy water 35.1/43.2, ranch
  51.4/32.2, chem 34.2/44.1, fence 59.1/24.5, farm 33.5/45.2 (knife `[20]` 38.2/41.1, handmade `[13]` 67.2/21.6);
  Foundry careful water 4.8/23.3, ranch 7.1/21.3, chem 4.4/24.4, fence 3.3/21.0, farm 4.2/23.1, chem-dust 4.4/24.4
  (knife `[43]` 4.3/22.8, handmade `[42]` 4.4/32.8).
- `chem-dust` rows 97/98 equal `chem` rows 84/94 in outcomes and tally (the `careful` bot has no `snort_dream` rule,
  so the dust is never taken); their digests differ.
- V8: ButcherHunt lint `0 error(s), 0 warning(s)` with this NE and with base; run `all checks passed` both; 25 digest
  lines identical and the whole output identical (0 differing lines).
- V10: `rumour_keys.py` exit 0, `missing: 0`.
**Status:** Success (committed ff42e66 with Steps 2–5: the gate proof needs every data edit together)

### 20261130 04:10 - Step 7: Docs
**Action:** `docs/rules.md` new `## Trade tools` before `## Gunsmith Expansion` (the plan's sentence and table; the
`#decoy` row says "Throw it wide" and that a dead rat works the same; the "not keys (yet)" line, plus a note that a
spent strip still counts). `README.md` "Before you go" bullet linking `docs/rules.md#trade-tools`. `docs/testing.md`
rows `82–98` line (kits, seeds, twins, `chem-dust` rows 97/98, no `game` pins) and a "Trade kits" special-row note:
kitchen knife facts, the cleaver's pinned `sides`/`bonus` and estimated size, the fence gun's numbers and its 2
rounds, why no Annex rows, only `careful`/`greedy` know the new ids, and that those bots pick `clean` before
`test_water` so the water/chem/chem-dust/farm rows rarely spend a strip (order left as is). `docs/balance.md`
`## Trade kits` after `## Carried load`: this run's 17 rows beside the knife and handmade twins, and the reading.
Deviations (review): the fence's rounds given as 2 (not the plan's "8"); the rancher's gain attributed to cleaver ≈ +4
and nutrifruit/decoy ≈ +2–4 each, overlapping (not the decoy alone); `chem-dust` rows and their reading added.
**Result:** V9: `docs/rules.md:178 ## Trade tools`; `docs/balance.md:336 ## Trade kits`; `82–98` ×2 in testing.md;
`trade-tools` ×1 in README.
**Status:** Success (committed d43ed03)

### 20261130 03:52 - Step 8: Builds, ScanCheck (run before the docs, after the data edits)
**Action:** `dotnet build NightExpeditions.csproj -c Release` with absolute `-p:GameManaged`, `-p:ZohApi`,
`-p:ZohApi2` (game `Mods/ZohFramework`) and `-p:InstallDir=<scratch>/ne-install/`; again with `-p:SelfTests=true`
and `-p:InstallDir=<scratch>/ne-install-st/`. ZF `tests/ScanCheck` on both installs.
**Result:** both builds 0 errors (fresh DLLs; installed `events.json` carries the `decoy` choice). ScanCheck plain:
`HARD FLAGS: 0`, `PENDING: 0`, `CAPABILITIES: none`; SelfTests: the same. No EF code changed, so EF release builds
were not rerun (EF `tests/Sim` passed in Step 1 on EF `main` 01caa08).
**Status:** Success


### 20261130 04:15 - Completion
**Action:** criteria walk (below); quality pass over the diff (JSON loads in ef-sim and both builds; comments name
their rejected alternative, no projex ids or labels; text parity V7); worktree `bin/`, `obj/` removed (build output
went to scratch `-p:InstallDir`; scratch left in the executor's own folder outside the repo). Plan: status
`Complete`, `Log` line, header counts fixed (11 files: 4 data, 3 locales, 4 docs; 7 new tags; bots `careful` and
`greedy`; executed with 6 kits / 17 rows), A5 added, Risks rancher attribution corrected, J3 cleaver line added.
**Result:** C1 ✓ V1 | C2 ✓ V2, V3 | C3 ✓ V7 (J1: en/ja/zh decoy lines rewritten natively; the rest the plan's) |
C4 ✓ V4 (rows 0–96 table = probe), V5 82/82 ×2 + PASS, V5b | C5 ✓ 6 kits, 17 rows `82–98`, 5 offered ids (V3) |
C6 ✓ V6 | C7 ✓ V8, V10 | C8 ✓ V9 | C9 ✓ V11 + ScanCheck on SelfTests too. J3 not run (no game launch): scanner
"Read the water", a strip spent from its box, the cleaver passing packing.
**Status:** Success

## Deviations

- **Dead rat as `#decoy` (review must-fix 1, orchestrator picked option (b)):** the four decoy text keys in en/ja/zh
  rewritten for a rat thrown wide (holds live or dead); the `rules.json` tag comment and the `events.json` decoy
  comment reworded the same way; plan gains A5; `docs/rules.md` `#decoy` row says a dead rat works the same. Effect:
  rows 82–96 table identical to the probe; their digest hash moves (`439cc46017ceb67f` vs probe `7967535c7b9fff5b`),
  rows 0–81 untouched.
- **Fence rounds (review must-fix 2):** `docs/balance.md` says 2 rounds (one per `heavy_pistol_ammo`), not 8.
- **`chem-dust` kit (new scope from the T2 and T3 reviews, orchestrator):** `chem` + 2 `dream_dust`, rows `97` Sump
  careful 999 and `98` Foundry careful 1092, after the plan's 15 rows. Under `careful` it plays exactly as `chem`
  (no dose rule in that bot); T2/T3 twins on it only differ where they read or press the dose.
- **Lesser review items applied:** rancher attribution (Risks, balance.md); `docs/testing.md` says the bots rarely use
  strips (bot order not changed); only `careful`/`greedy` edited (script asserted one match per bot); plan header
  counts; ScanCheck on the SelfTests install too; J3 cleaver line. The stranger hint left as `#food` (orchestrator).
- **Tag placement:** the 7 trade tags sit right after `food`, as the plan's After block shows.
- **Commits:** Steps 2–6 in one commit (ff42e66), as the gate proof needs every data edit together; docs d43ed03.
  The base-branch start commit 0b87153 lacks the `Co-Authored-By` line the brief asks for (doc-only; not amended,
  since it is on `master`).
- **No task-list tool** in this environment; the plan's steps were tracked in this log.

## Issues Encountered

- A first `Monitor` wait matched `error(s)` in the lint line and ended early; re-armed with a stricter pattern.
- ef-sim `lint --strict` exits 1 on NE base and on this branch alike (the 30 existing warnings); identical output.

## Data Gathered

See Step 6 (new rows beside their twins) and `docs/balance.md` § Trade kits. Hashes: base `e0b97f285e102b70` /
`72e5885c5a534198` (82 rows); this branch `d6e90d256550a1fc` / `be0958a5514c87f3` (99 rows); rows 0–96 table
`dd72fe1bf9a54ec8` (= probe).

## User Interventions

### 20261130 03:35 - Before Step 1: orchestrator decisions
**Context:** dispatch by the projex orchestrator after review 2611300320-trade-tools-keys-review.md (Revise).
**User Direction:** (orchestrator, not the human) apply must-fix 1 as option (b), must-fix 2, the `chem-dust` kit and
rows, the lesser items listed above; leave the stranger hint; run EF `tests/Sim` and ButcherHunt checks with ef-sim
from EF `main`; do not close.
**Action:** applied as logged deviations.
**Result:** all checks pass.
**Impact on Plan:** deviations above; no change to rows 0–81.