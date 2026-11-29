# Execution Log: trade-eye-other-six

> **Status:** Complete
> **Started:** 20261130 08:10
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
> **Plan File:** .projex/2611300304-trade-eye-other-six-plan.md
> **Parent:** 2611300304-trade-eye-other-six-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611300304-trade-eye-other-six

## Pre-Check Results

```
REPO_ROOT=E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
BRANCH=master
PLAN_REL=.projex/2611300304-trade-eye-other-six-plan.md

PASS  Plan is committed (f9ea3bb projex(review): trade eye plans, with their revision)
WARN  Working tree has 3 uncommitted change(s)

PRE-CHECK PASSED
```

WARN: the 3 changes are other agents' untracked files (two imagine docs, a workshop bbcode); none is this plan's.
Worktree mode keeps them out of this execution; left alone.

## Steps

### 20261130 08:10 - Initialize
**Action:** `projex-worktree.sh` → branch `projex/2611300304-trade-eye-other-six` from `master` bcc4b75 (the
area-lockdown content squash), worktree `.projexwt/2611300304-trade-eye-other-six`. Plan status `Ready` → `In Progress`
committed as the first commit on the ephemeral branch (5ee34a4), not on `master` (orchestrator: the main checkout is
not to be edited). Bootstrap: none in the worktree (pack data + Python tools; ef-sim lives in scratch).
**Result:** worktree on bcc4b75.
**Status:** Success

### 20261130 08:25 - Step 0: Bind and reference run
**Action:** EF `main` = 6c7fe76 (`feat(core): area lockdowns with a reason on the card`). `git archive 6c7fe76` →
scratch `ef/`, `dotnet build -c Release tools/EfSim` (0 errors). `master` bcc4b75 archived → scratch `base/`. From
scratch: `lint base` → `base-lint.txt`; `run base --runs 4000 --digest --tally` → `base-run.txt`; `ne_` lines →
`ref-table.txt`, `digest runs[` lines → `ref-digest.txt`; `base/tools/matched.py base/sim.json base-run.txt
ref-table.txt ref-digest.txt`. ButcherHunt (10445fe) `lint --with base`, `run --with base --digest`; EF samples
(`docs/examples/Showcase`, `docs/examples/Starter`, `samples/SampleArea`) `lint --strict` and `run --digest`.
Scratch folder is the orchestrator's `trades-lockdown/trade-eye-other-six/`, not the plan's `ne-trade-eye/phase2/`.
**Result:**
- W0: `lint night_expeditions: 0 error(s), 30 warning(s)` (30 sorted WARN lines).
- Base run: `ef-sim night_expeditions: all checks passed`; 121 table lines (rows 0–120), 121 digest lines; 56 run WARN
  lines. Hashes (sha256, 16 hex) table `381ca87ffae6b8a9`, digest `576fe433b4afcea7`.
- G0: `existing table rows identical: 121/121`, `existing digest lines identical: 121/121`, `matched pairs: 20,
  excluded Annex rows: 5`, `gate: matched Foundry KO - Annex KO = +3.27 pp, bar +3.0: PASS`; exit 0.
- ButcherHunt: `lint butcher_hunt: 0 error(s), 0 warning(s)`, run exit 0 (25 digest lines). EF samples: Showcase,
  Starter, SampleArea `lint --strict` `0 error(s), 0 warning(s)`, run exit 0 each.
- V3 base: events.json 15, rules.json 9.
- Re-anchored (the plan predates the area-lockdown content): `master` now has 121 rows, not 112; the lockdown rows are
  112–120 and `EXCLUDED` holds 59 and 112–115, so the new twins start at 121, not 112. The CSVs are 1303 lines; the
  lockdown keys went in mid-file (995–1004, 1023, 1038, 1052), so phase 1's `# Trade eye` block is now 1287–1303, still
  the file's end: the new keys append after it at 1304+. Phase 1 hooks shifted in `rules.json` (`eye_*` values 158–160,
  `standoff` 336, `trade_eye_standoff` 360, `meet_fight` 377, `trade_eye_unjumped` 393, `locker_owner` 476, `hazard` 642).
- A1: `val.eye_unjumped`, `val.eye_sneak`, `trade_eye_unjumped`, `trade_eye_standoff`, `EYE_TWINS`, `run.eye_reads`
  exist as phase 1 wrote them; `EYE(K)` is the hint `say` + `add run.eye_reads 1` pair.
- A2: T1 rows (runs 2000, no `game`): `fence` Sump careful 999 = 85, Foundry careful 1092 = 95; `farm` Sump careful
  999 = 86, Foundry careful 1092 = 96 (also greedy 90/91, not twinned). Stranger `seeds` exists with `"dc": 8`.
- A3: `aquatic` appears nowhere in the pack; tags are read only by `#` conditions.
- 2611300304-trade-deal-plan.md not executed: no `"id": "deal"` in `events.json`.
- Reference rows for the band: handmade Sump careful [3] 47.4/9.1, SMG Sump careful [4] 89.7/2.1, knife Sump careful
  [10] 17.6/15.5; Foundry `smg-5med` careful [8] 35.0/21.1, handmade [42] 4.4/32.8, knife [43] 4.3/22.8; T1 fence
  [85] 13.0/2.2, farm [86] 16.3/15.2, fence Foundry [95] 3.3/21.0, farm Foundry [96] 4.2/23.1 (cleared / KO %).
- E3 = yes (phase 1): the AQUACULTURE upgrade row is due in Step 8.
**Status:** Success

### 20261130 08:40 - Step 1: Shared values and the snapper tag
**Action:** `rules.json` `values`: `eye_unjumped` and `eye_sneak` → the plan's After forms (boss test first; rancher,
aquafarmer `#aquatic`, rock bottom Sump `#human`); new `eye_dive` (aquafarmer 3) and `eye_smell` (hydroponic farmer 2)
with the plan's comment; the comment above `eye_unjumped` extended (snapper for the aquafarmer, Sump people for rock
bottom; the boss test draws nothing and an add-on patching either must keep it). `enemies.json` `ne_enemy_snapper`
tags + `aquatic`, one comment line. CRLF kept (Edit tool).
**Result:** V1: `lint night_expeditions: 0 error(s), 30 warning(s)`; sorted WARN lines identical to `base-lint.txt`.
V5: `"aquatic"` one hit, in `ne_enemy_snapper`. Identity is measured once in Step 9 (one 4000-run run per state).
**Status:** Success

### 20261130 08:48 - Step 2: Aquafarmer
**Action:** `events.json` `sunken.enter` gains `EYE(ne_eye_fish_sunken)` after the water merchant's; `dive` mod →
`val.light + val.sick + 1 + val.eye_dive`. `rules.json` `trade_eye_unjumped` gains the aquafarmer
`EYE(ne_eye_fish_snapper)` (`val.trade_aquafarmer && all_enemies(target.#aquatic)`). Deviation (within scope, no row
moves): the rancher's existing `trade_eye_unjumped` line `when: val.trade_rancher` → `val.trade_rancher &&
all_enemies(target.#animal)`, and the rancher's standoff line `val.trade_rancher && val.eye_sneak > 0` gains `&&
all_enemies(target.#animal)`, with a comment. Phase 1 could leave them bare because only the rancher made
`eye_unjumped`/`eye_sneak` true; now a player with two trades (a start and another trade's network upgrade, e.g. rock
bottom + RETIRED_RANCHER) would hear "claws on concrete" from a crew of people. For a rancher alone both new terms are
implied by `eye_unjumped`/`eye_sneak > 0`, and they draw nothing, so phase 1's rows stay put.
**Result:** lint: 2 errors, both `missing text` for this step's keys (text lands in Step 7); WARN lines identical to
base. CRLF kept.
**Status:** Success (lint clean after Step 7)

### 20261130 08:55 - Step 3: Hydroponic farmer
**Action:** `events.json` `vent.enter` gains `EYE(ne_eye_farm_vent)` after the water merchant's; `dash` mod →
`val.sick + val.eye_smell`; `tainted.enter` gains `EYE(ne_eye_farm_tainted)` (`val.trade_hydroponic_farmer &&
!val.eye_tainted`) after the chemist's, with a two-line comment (information only; a trade that already said how
speaks for her). `rules.json` `hazard`: the farmer's Foundry `EYE(ne_eye_farm_foundry)` after the light hint, before
the check; check mod → `val.light + val.sick + (run.area_no == 3 ? val.eye_smell : 0)`; the hazard comment says the
smell is on the roll in the same room, not a forecast.
**Result:** lint: 5 errors, all `missing text` (this step's 3 keys and Step 2's 2); WARN lines identical. CRLF kept.
**Status:** Success (lint clean after Step 7)

### 20261130 09:02 - Step 4: Fence
**Action:** `rules.json` `locker_owner` `when` → `dice(1, 100) <= (val.trade_fence ? arg.percent / 2 : arg.percent)`
with the plan's comment (dice drawn first, the same for everyone). `events.json` `locker.enter` gains
`EYE(ne_eye_fence_locker)` after the keypad block; `values.peddler_pays` → `run.peddler_wary ? 60 : (val.trade_fence ?
84 : 80)` (parenthesised for the nested ternary) and the values comment extended (84 < 85: no profit buying back);
`peddler.enter` gains `EYE(ne_eye_fence_peddler)` (`val.trade_fence && !run.peddler_wary && !run.peddler_refuses`)
after the greeting `cond`, before `new_cart`. The counter's info line already reads `val.peddler_pays`, so it shows 84.
**Result:** lint: 7 errors, all `missing text` (Steps 2–4 keys); WARN lines identical. CRLF kept.
**Status:** Success (lint clean after Step 7)

### 20261130 09:10 - Step 5: Apprentice and rock bottom
**Action:** `events.json` `stranger`: `give` DC `"8 - 2 * val.trade_apprentice"`, `food` `"10 - 2 * …"`, T1's `seeds`
`"8 - 2 * …"` (scratch `edit_step5.py`, each line asserted by number and by its choice id); `stranger.enter` gains
`EYE(ne_eye_shop_stranger)` under the same lower-level band as the gifts, with a comment; the `seeds` comment notes the
apprentice's 2. `standoff` `talk_down` DC `"7 - 2 * val.trade_apprentice"`; its comment says the standing gate stays.
`rules.json` `trade_eye_unjumped` gains rock bottom's `EYE(ne_eye_bottom_known)` (`val.trade_rock_bottom &&
run.area_no == 1 && all_enemies(target.#human)`).
**Result:** lint: 9 errors, all `missing text` (Steps 2–5 keys); WARN lines identical. CRLF kept.
**Status:** Success (lint clean after Step 7)

### 20261130 09:15 - Step 6: Gunsmith
**Action:** `rules.json` `trade_eye_standoff` gains the plan's gunsmith block verbatim (`val.trade_gunsmith &&
count_enemies(target.#ranged_style) > 0` → hint `ne_eye_gun_read` with `count_enemies(target.#ranged_style)` as `{0}` +
`eye_reads`), with a comment: information only, enemies have no jam or wear, no odds or dice. Checked: EF
`docs/expressions.md` documents `count_enemies(cond)`; NE already uses it (`fall_back_dc`); 12 enemies carry
`ranged_style`.
**Result:** lint: 10 errors, exactly the 10 plan keys `missing text`; WARN lines identical. CRLF kept.
**Status:** Success (lint clean after Step 7)

### 20261130 09:25 - Step 7: Text
**Action:** self-executed (one scripted append; no do-projex). Scratch `append_text.py` appends the 10 keys in the
plan's order to each CSV right after phase 1's `# Trade eye` block (the file's end), under that block's header (no new
header); CRLF, no BOM; asserts no `"`, no padded value, no ASCII comma in ja/zh, no key already present. en verbatim
from the plan. ja/zh written native in the pack's voice (plain-form narration in ja, 你 in zh, as phase 1's reworded
lines) rather than taken verbatim from the plan's drafts; the pack's own terms used: 闇商人 / 小贩 for the peddler (as
`ne_event_peddler_intro`), カミツキガメ / 鳄龟 (`ne_enemy_snapper`). Changes from the drafts, by key:
- `ne_eye_fish_sunken` ja `物が沈むのは…と知っている` → `物がどこに溜まるかは知っている。排水口のそばだ。` (the en's two
  beats); zh `像一缸没人清理过的鱼缸底` (缸 twice) → `跟没人清理过的鱼缸底一个样`, `你清楚得很：出水口边上`.
- `ne_eye_fish_snapper` ja `距離を取れ` (an order, off the narration's plain form) → `間を空けてやればいい`; zh `扑你` (a
  turtle does not pounce) → `来咬你`, `给它让条道` → `离它远点就行`.
- `ne_eye_farm_vent` ja `熱湯と古い油の匂い` after `臭っていた` (smell twice) → `熱い湯と古い油だ`; zh `热水和陈年油污的味道` →
  `热水味，混着陈年油垢`, `早已屏住了呼吸` (literary) → `已经屏住了气`.
- `ne_eye_farm_foundry` ja `来ると分かっていた` (knew it would come, not smelled) → `手前から嗅ぎつけていた`; zh `灼热` →
  `滚烫`, `你早闻出来了，心里有准备` → `你老远就闻出来了，早有防备`.
- `ne_eye_farm_tainted` ja `何も生えていない` → `何も育たない`, `藻すらない` → `藻すら浮いていない`, the seedlings clause
  reordered; zh `浮渣` (dross, foundry slag) → `水藻`, `秧苗` (rice seedlings) → `苗`.
- `ne_eye_fence_locker` ja `引っかき傷は知っている印だ` → `刻まれた印には見覚えがある`, `住処ではなく受け渡し場所` →
  `誰かのねぐらじゃない、受け渡しの隠し場所だ`; zh `交货点` → `交货的暗点`, `谁的家` → `谁的窝`.
- `ne_eye_fence_peddler` ja: subject `男` → `闇商人`, split in two beats; zh: subject `他` → `小贩`, `收价` (not a word
  people say) → `收你东西的价钱`.
- `ne_eye_shop_stranger` ja `何度も` → `何百回も` (the en's hundred), `客` → `相手` (the stranger is not a customer
  tonight); zh `卖过` → `招呼过`, `他们` → `他` (one stranger).
- `ne_eye_bottom_known` ja `仲間だと踏んだ` → `同類だと見なした`, `手を出さない` → `先には動かない` (the en's "moves"); zh
  `打量了一下` → `打量了一眼` only.
- `ne_eye_gun_read` ja `{0}人` → `{0} 人`, `持ち方` → `握り方`, the neglected-gun clause reordered; zh `其中 {0} 个` →
  `有 {0} 个人`, `擦过` → `保养过`.
**Result:** each CSV 1303 → 1313 lines; keys on 1304–1313 in all three. V4 (scratch `v4_text.py`): `PASS` — equal
line counts, each key once on the same line, `{0}` sets equal (`ne_eye_gun_read` `{0}` in all three, others none), no
padded value, CRLF, no BOM. V1: `lint night_expeditions: 0 error(s), 30 warning(s)`, sorted WARN lines identical to
base. `rumour_keys.py`: missing 0, never said 0, story/placeholder mismatches 0.
**Status:** Success

### 20261130 09:40 - Step 8: Sim rows
**Action:** `sim.json`: 10 rows appended after the lockdown rows (re-anchored: 121–130, not 112+), each the base row's
area/kit/bot/runs/seed plus the pin: 121 knife Sump careful 999 `start.aquafarmer` (base 10), 122 `start.apprentice`
(10), 123 `start.rock_bottom` (10), 124 farm Sump careful 999 `start.hydroponic_farmer` (T1's 86), 125 farm Foundry
careful 1092 `start.hydroponic_farmer` (T1's 96), 126 fence Sump careful 999 `start.fence` (T1's 85), 127 fence
Foundry careful 1092 `start.fence` (T1's 95), 128 handmade Sump careful 999 `start.gunsmith` (3), 129 `smg-5med`
Foundry careful 1092 `start.gunsmith` (8); and, E3 being yes, 130 knife Sump careful 999 with
`"save.networkUpgrade.AQUACULTURE": 1` (must equal 121). T1's rows exist, so no fallback row was used.
`tools/matched.py` `EYE_TWINS` += `(10, 121), (10, 122), (10, 123), (86, 124), (96, 125), (85, 126), (95, 127), (3, 128),
(8, 129), (10, 130)`. No `PAIRS`/`EXCLUDED` change (no Annex row). `sim.json` stays LF, `matched.py` CRLF.
**Result:** lint `0 error(s), 30 warning(s)`, WARN lines identical; the run is Step 9.
**Status:** Success

### 20261130 10:20 - Step 9: Identity and measurement
**Action:** self-verified (identity is a byte comparison, the band a table lookup). From scratch: `run <work-root>
--runs 4000 --digest --tally` → `new-run.txt`; `tools/matched.py sim.json new-run.txt ref-table.txt ref-digest.txt`;
scratch `compare.py` (rows 0–120 table/digest/tally, WARN and other lines). ButcherHunt `lint --with` / `run --with
--digest` and EF samples `lint --strict` / `run --digest`, `cmp` with base. Band table applied; its fence lever applied
and the run repeated once (`new-run2.txt`). Probe (scratch pack copy, `sim.json` runs replaced, top-level `expect`
dropped, lever in place): knife Sump careful base / aquafarmer / rock bottom and fence Foundry careful base / fence on
seeds 5101–5103 at 8000 runs.
**Result:**
- V2 (both runs): `ef-sim night_expeditions: all checks passed`; `existing table rows identical: 121/121`, `existing
  digest lines identical: 121/121`; `gate: matched Foundry KO - Annex KO = +3.27 pp, bar +3.0: PASS` (= G0); exit 0.
  `compare.py`: rows 0–120 table and digest identical (lockdown rows 112–120 included), tally old columns of rows 0–120
  identical, run WARN lines 56 = 56 same set, every other output line identical. 131 table / 131 digest lines.
- V6: `eye_reads` 0.00 in rows 0–98 and 112–120; phase 1 twins 99–111 unchanged (0.23 1.07 0.38 0.23 1.08 0.37 0.06
  0.50 0.22 0.37 0.24 0.37 1.07; `doses_given` 0.26 / 0.17 / 0.26 in 108–110 only); new rows 121–130: 0.24, 0.05,
  0.56, 0.06, 0.66, 0.11, 0.11, 0.47, 0.54, 0.24 — every new row > 0. Gunsmith twins equal their base rows exactly:
  128 = [3] `4000 47.4% 9.1%`, 129 = [8] `4000 35.0% 21.1%`. Upgrade row 130 (AQUACULTURE) = 121 (`start.aquafarmer`):
  `4000 17.8% 16.2% 83.8%`.
- V7: ButcherHunt lint (`0 error(s), 0 warning(s)`) and run (25 digest lines) byte-identical to base; Showcase,
  Starter, SampleArea lint and run byte-identical.
- Twins, first run (half-odds fence; cleared / KO %, base → twin): aquafarmer 121 (base 10) 17.6/15.5 → 17.8/16.2;
  apprentice 122 (10) 17.6/15.5 → 17.6/15.5; rock bottom 123 (10) 17.6/15.5 → 19.3/15.9; farmer Sump 124 (86)
  16.3/15.2 → 16.3/15.2; farmer Foundry 125 (96) 4.2/23.1 → 4.4/22.8; fence Sump 126 (85) 13.0/2.2 → 13.1/2.2; fence
  Foundry 127 (95) 3.3/21.0 → 3.2/20.4; gunsmith 128 (3) 47.4/9.1 → 47.4/9.1; gunsmith 129 (8) 35.0/21.1 → 35.0/21.1.
- Band: ceiling rows SMG Sump careful [4] 2.1 KO, `smg-5med` Foundry careful [8] 21.1 KO. Fence Foundry twin 127 KO
  20.4 < 21.1 → the table's fence lever: `locker_owner` `arg.percent / 2` → `arg.percent * 3 / 4` (comment updated),
  rerun once. Second run: 126 13.1/2.1 (= the Sump ceiling, not below), 127 3.1/20.6 — still under 21.1. Every other
  row identical between the two runs.
- Why the ceiling cannot be held by this plan's levers: T1's fence Foundry base row 95 is itself at 21.0, already under
  21.1 with no trade. Probe, seeds 5101/5102/5103 at 8000: fence Foundry base 19.6/20.7/20.3 (mean 20.2) vs twin
  19.3/20.7/20.3 (20.1) — the eye moves the fence's Foundry KO by about 0.1 pp, inside noise; the kit sits under
  the SMG ceiling on every seed. The same probe for the twins above their base KO: knife base 15.6/15.4/15.5 (15.50),
  aquafarmer 15.2/15.3/15.3 (15.27), rock bottom 15.7/15.7/15.7 (15.70): aquafarmer's +0.7 on seed 999 is seed
  divergence; rock bottom +0.2 is inside one standard error (~0.3 pp for the mean difference).
- Other readings: the apprentice twin equals its base: the `knife` kit carries no food or seeds and no bot rule picks
  `give`, and no row stands at security ≥ 50 against deserters, so the −2 is never rolled (the line shows 0.05 a
  night). The farmer's Sump twin equals its base: in the Sump she has only the tainted-water line (vent and the hazard
  bonus are the Foundry's). The ceiling holds for every twin but 127.
**Status:** Partial — identity and C4 pass; the band's ceiling trips on the fence Foundry twin and the plan's one
lever does not hold it. Per the orchestrator's instruction ("if it can't be held, stop and report") execution stops
here: Step 10 (docs, builds) is not done. The draft docs edits made while the runs went (rules.md, extending.md,
testing.md, reputation.md, README.md) were saved to the executor's scratch as `docs-step10-draft.patch` and removed
from the worktree, so nothing half-done is committed. Already run on this state: EF `tests/Sim` `All checks passed`
(Outcomes: knocked_out=3872, cleared=942, left=186); EF Release plain / `-p:SelfTests=true` / `-p:DevTools=true` 0
warnings 0 errors (scratch InstallDir, distinct DLLs); ScanCheck on the three EF installs `HARD FLAGS: 0`, `PENDING:
0`, `CAPABILITIES: none`; `rumour_keys.py` exit 0. NE builds and NE ScanCheck not run.

### 20261130 10:45 - Post-Step 9: standing checks on the stopped state
**Action:** branch tip e3fd790 archived to scratch `final/`; NE Release build plain and `-p:SelfTests=true` (absolute
`-p:GameManaged`, `-p:ZohApi`, `-p:ZohApi2`, scratch `-p:InstallDir`); ZF ScanCheck on both installs;
`rumour_keys.py`, `zoh_members.py <ZF checkout>`; `run <work-root> --digest --tally` at each row's own counts against
the same run on base (`base-own.txt`).
**Result:** NE plain / SelfTests 0 warnings 0 errors, distinct DLLs (`23c192fadf2e8fb5` / `588f80270b407e8a`);
ScanCheck both `HARD FLAGS: 0`, `PENDING: 0`, `CAPABILITIES: none`; `rumour_keys` missing 0, never said 0, story and
placeholder mismatches 0, exit 0; `zoh_members` 15 lookups, 70 types read, problems 0, exit 0. Own counts: `all checks
passed` (the lockdown rows' `expect.locked` at their own 300/200/3 runs included); rows 0–120 table, digest and old
tally columns identical to base; WARN 56 = 56. Nothing created in the worktree (`status --ignored` empty); ZF checkout
`status` clean.
**Status:** Success

### 20261130 11:05 - Step 9 (resumed): lever reverted, final measurement
**Action:** per the orchestrator's decision (User Interventions), `locker_owner` back to `arg.percent / 2` with the
plan's comment ("half the owners she would meet never come"); `rules.json` is now byte-identical to its Step 8 state.
`run <work-root> --runs 4000 --digest --tally` → `final-run.txt`, `matched.py`, `compare.py`; lint; ButcherHunt.
**Result:** `final-run.txt` is byte-identical to Step 9's first run (`new-run.txt`, half odds). `ef-sim
night_expeditions: all checks passed`; `existing table rows identical: 121/121`, `existing digest lines identical:
121/121`; gate +3.27 pp PASS (= G0), exit 0; rows 0–120 tally identical, WARN 56 = 56, other lines identical. Lint `0
error(s), 30 warning(s)`, WARN lines identical. ButcherHunt lint and run byte-identical to base. V4 text `PASS`.
Final twins = the first-run numbers above (fence Sump 126 13.1 / 2.2, fence Foundry 127 3.2 / 20.4).
**Band verdict:** Keep, with the fence Foundry twin's trip accepted (reason in User Interventions; recorded in
`docs/balance.md` § The other six trades).
**Status:** Success

### 20261130 11:20 - Step 10: Docs, builds, checks
**Action:** self-executed (no do-projex). The draft saved at the stop (`docs-step10-draft.patch`) applied cleanly, then:
- `docs/rules.md` § The peddler: 84% to a fence. § Trade tools: the stranger gift DCs 2 less for an apprentice.
  § Trades: "Every trade reads the room"; 12 rows for the six trades; the closing paragraph (no boss group spared, a
  room ambush still jumps every trade, rock bottom a stranger outside the Sump, rows read `trade_*` values); the old
  "the other six … read nothing yet" sentence removed.
- `docs/extending.md` § Trades: the hook points list `eye_dive`, `eye_smell` and the three groups in `eye_unjumped`; a
  patch to `eye_unjumped`/`eye_sneak` must keep the leading boss test; the `aquatic` tag for an add-on's water animal.
- `docs/balance.md` § The trade eye: new `### The other six trades` (twin table, gunsmith/apprentice/farmer/aquafarmer
  and rock bottom notes, the band with the accepted fence Foundry trip and its reasons, the three-quarters trial);
  closing line now names the lockdown rows unchanged too.
- `docs/testing.md`: rows table `121–130`; the twin note covers both twin ranges and the locker owner's die; tally and
  `matched.py` mention `121–130`.
- `docs/reputation.md`: talk-down DC 5 for an apprentice. `README.md`: the feature line names all nine trades.
NE Release builds, ScanCheck, `rumour_keys`, `zoh_members` on the tip c1e25bd (scratch `final/` export); own-counts run.
**Result:**
- V8: `trade_aquafarmer`/`trade_gunsmith` in `docs/rules.md` (244–245), `docs/extending.md` (319–320),
  `docs/balance.md` (426–427).
- V3: events.json 29 (base 15), rules.json 18 (base 9): each ≥ base + 6.
- V9: EF `tests/Sim` `All checks passed` (knocked_out=3872, cleared=942, left=186; EF unchanged at 6c7fe76, so the
  earlier run stands); EF Release plain / SelfTests / DevTools 0 warnings 0 errors; NE Release plain / SelfTests 0
  warnings 0 errors (distinct DLLs `23c192fadf2e8fb5` / `588f80270b407e8a`); ScanCheck on NE ×2 and EF ×3: `HARD
  FLAGS: 0`, `PENDING: 0`, `CAPABILITIES: none`; `rumour_keys` missing 0, never said 0, mismatches 0, exit 0;
  `zoh_members` 15 lookups, 70 types, problems 0, exit 0. Own counts: `all checks passed`; rows 0–120 identical.
- Hygiene: added lines in data, tools, text and docs carry no projex id, plan label or step number.
**Status:** Success

## Deviations

- **Re-anchoring (no outcome change):** the plan was written before the area-lockdown content landed. New twins are
  rows 121–130 (not 112+), `EXCLUDED` (59, 112–115) untouched, CSV keys at 1304–1313 (phase 1's block now ends at
  1303), `rules.json` hooks at shifted lines (Step 0).
- **Scratch folder:** the orchestrator's `trades-lockdown/trade-eye-other-six/`, not the plan's `ne-trade-eye/phase2/`.
- **Plan status commit** on the ephemeral branch, not on `master` (orchestrator: main checkout not edited).
- **Rancher lines tightened (Step 2):** `trade_eye_unjumped`'s rancher line and `trade_eye_standoff`'s rancher line
  now also require `all_enemies(target.#animal)`, so a player holding two trades does not hear the rancher's animal
  lines against people or a non-animal aquatic group. Implied for a rancher alone; draws nothing; no row moved.
- **`peddler_pays` parenthesised** (`60 : (val.trade_fence ? 84 : 80)`) for the nested ternary.
- **ja/zh written native, not the plan's drafts** (Step 7 lists every change); en verbatim.
- **Fence lever applied, then reverted (Step 9):** `locker_owner` `/ 2` → `* 3 / 4`, as the band table says; it did
  not hold the ceiling (20.4 → 20.6). On the orchestrator's decision it went back to `/ 2`; the trip is accepted.

## Issues Encountered

- **Ceiling trip on the fence Foundry twin (resolved: accepted by the orchestrator, see User Interventions):** twin 127 KO 20.4 at half odds, 20.6 with the
  lever, against `smg-5med` Foundry careful [8] 21.1. T1's own fence Foundry row [95] is 21.0 with no trade, and on
  three more seeds the base (20.2) and the twin (20.1) agree: the fence kit sits under the Foundry SMG ceiling by
  itself; the fence's eye adds nothing measurable. No lever in this plan can raise it. Execution stopped here per the
  orchestrator; Step 10 (docs) not done (draft patch in the executor's scratch). Choices for whoever decides: accept the
  trip as T1's kit (and keep or undo the lever: at three quarters vs half the Foundry twin moved 20.4 → 20.6, inside
  noise, and the Sump fence twin 2.2 → 2.1, at the Sump ceiling), drop the fence's locker edge (the twin would then be
  the peddler and the lines only, near its base's 21.0: still under 21.1), or revisit T1's fence kit.
- `sed`/heredoc: a Bash heredoc with backticks failed to parse; log entries were written with the Edit tool and CRLF
  restored by a scratch script.

## User Interventions

### 20261130 11:00 - Post-Step 9: orchestrator accepts the ceiling trip
**Context:** execution stopped Blocked at Step 9: fence Foundry twin 127 KO 20.4 (20.6 with the plan's lever) under
`smg-5med` Foundry careful [8] 21.1.
**User Direction:** the orchestrator (acting for the user; not a human message) decided: accept the trip. Reason: T1's
fence Foundry base row already sits at 21.0 KO without any trade; the fence's eye moves Foundry KO by ~0.1 pp (the
8000-run probe); and the fence clears 3% against the SMG's 35%, so its low KO comes from going home early on 2 rounds,
not from being safer than an SMG. The ceiling's intent ("no trade safer than a gun") holds. Revert the lever to the
plan's design (`arg.percent / 2`, "owner half as often"), since three quarters bought nothing beyond noise; re-run the
checks; finish Step 10 (docs, `balance.md` § The trade eye with the band verdict and this accepted trip); set plan and
log Complete; leave the worktree clean; do not close.
**Action:** lever reverted and re-measured (Step 9 resumed); Step 10 done; statuses Complete.
**Result:** see Step 9 (resumed) and Step 10.
**Impact on Plan:** the band table's fence lever is not kept; the trip is accepted and documented.
