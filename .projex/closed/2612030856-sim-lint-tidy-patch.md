# Patch: sim and lint tidy (rows 28/49 at 4000 runs, ja/zh placeholders)

> **Status:** Complete
> **Author:** Claude Opus 5.5 (subagent of Orchestrator)
> **Parent:** Orchestrator
> **Directive:** (a) Give rows 28 and 49 (Annex / Foundry `pack_baton` careful, carried memory; matched pair) 4000 runs so the default run ends "all checks passed". (b) Fix the 4 lint warnings (ja/zh `ne_enemy_knifer_miss_0`, `ne_enemy_slag_bot_miss_0` carry `{0}` en lacks) in the right direction so `lint --strict` exits 0.
> **Source Plan:** Direct (human follow-ups in 2612030522-loot-ladder-and-tier-3-walkthrough.md and 2611291759-margin-tiers-walkthrough.md)
> **Result:** Success
> **Related Projex:** 2612030522-loot-ladder-and-tier-3-walkthrough.md | 2611291759-margin-tiers-walkthrough.md | 2612030847-nocomment-cleanup-patch.md (previous patch)

---

## Summary

Code commit `0d042ac` (`chore(sim): rows 28 and 49 at 4000 runs, ja/zh miss lines follow en`). Default `ef-sim run` now ends `all checks passed` (was `2 check(s) failed`, row 28); `lint --strict` exits 0 (was 4 warnings). 4000-run output byte-identical, gate +3.81 pp unchanged.

---

## Changes

### sim.json rows 28 and 49

**File:** `sim.json` — Modified
- `runs[28]` (line 870, seed 20006) and `runs[49]` (line 921, seed 20023): `"runs": 2000` → `4000`.

**Why:** both rows' `memory.expect` (`rival_beaten` ≥ 1, `rival_soft` 1) need a rare soft win over Kade across carried nights; at 2000 the window can miss it (row 28 missed at b636f13; row 49 was the same risk, noted in margin-tiers). Raising both together keeps the pair identical apart from `area` / `seed` / `expect`, as `matched.py` requires. Loosening the checks was the other option; not taken (directive).

### ja / zh miss lines

**Files:** `Localization/ja.csv`, `Localization/zh.csv` — Modified (line 377 knifer, line 639 slag bot in each)

| Key | Before | After |
|---|---|---|
| ja `ne_enemy_knifer_miss_0` | `{0}のナイフが喉元すれすれを風を切って掠めた。` | `冷たい刃が喉元すれすれを風を切って掠めた。` |
| ja `ne_enemy_slag_bot_miss_0` | `{0}の放ったスラグがすぐ横の床に飛び散り、そのまま冷えて固まった。` | `溶けたスラグがすぐ横の床に飛び散り、そのまま黒く冷えて固まった。` |
| zh `ne_enemy_knifer_miss_0` | `{0} 的刀锋贴着你的喉结险险掠过。` | `冰冷的刀锋贴着你的喉结险险掠过。` |
| zh `ne_enemy_slag_bot_miss_0` | `{0} 喷出的熔渣落在你脚边，滋啦作响地冷却成了铁疙瘩。` | `熔渣溅落在你脚边，滋啦作响地冷却成了铁疙瘩。` |

**Why (direction):** the lines are said by combat.json's enemy turn (`"text": "{attack.$miss}", "args": ["self.name"]`), so `{0}` renders either way; the choice is editorial. en is the source and writes each enemy's `miss_0` as a nameless description and `miss_1` with `{0}`; 23 other nameless en hit/miss lines are translated without `{0}`. So ja/zh follow en: the name is dropped and en's imagery restored ("Cold steel" → 冷たい刃 / 冰冷的刀锋; "Molten slag … crusting black" → 溶けた…黒く / 熔渣溅落). en unchanged.

### Docs

**File:** `docs/testing.md` — Modified (Special row notes, `pack_baton` bullet): states rows 28 and 49 run 4000, why, and that equal `runs` keep the `matched.py` pair.

---

## Verification

**Method:** ef-sim from ExpeditionFramework master 23697bc; before = 1e3906f (after the nocomment patch; its runs are byte-identical to b636f13), after = 0d042ac. `matched.py` before used `git show HEAD:sim.json` from before.

**Result:**
```
lint --strict          before: 0 error(s), 4 warning(s), exit 1   after: 0 error(s), 0 warning(s), exit 0
run (default)          before: FAIL runs[28] rival_beaten / rival_soft; 2 check(s) failed, exit 1
                       after:  ef-sim night_expeditions: all checks passed, exit 0
                       diff: only rows 28 and 49 (table, digest, tally lines) + the result line;
                       those rows' lines equal the --runs 4000 run's rows 28/49
run --runs 4000        before/after: cmp identical; all checks passed
matched.py at 4000     before +3.81 pp PASS   after +3.81 pp PASS (Annex KO 43.67 | Foundry KO 47.49)
matched.py at 2000     before +3.98 pp PASS   after +4.01 pp PASS (Annex KO 43.67 | Foundry KO 47.68)
```

Row 28 at 4000: cleared 5.8%, KO 19.0% (2000: 6.0%, 19.7%). Row 49 at 4000: cleared 5.1%, KO 23.8% (2000: 4.5%, 23.8%).

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|---|---|---|
| 2612030522-loot-ladder-and-tier-3-walkthrough.md | Follow-up "decide row 28/49's 2000-run luck check" | Checked off: both raised to 4000, link here |
| 2611291759-margin-tiers-walkthrough.md | Follow-up "Row 49's rival_beaten floor at 2000 runs" | Checked off: raised to 4000 with row 28, link here |

---

## Notes

- The default run takes ~7 min; rows 28/49 add ~2000 nights each.
- Balance docs quote the 4000-run gate, which this patch does not move; any doc quoting the 2000-run gate (+3.98) now reads +4.01.
