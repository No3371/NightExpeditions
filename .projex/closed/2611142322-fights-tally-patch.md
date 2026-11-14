# Patch: Fights tally

> **Status:** Complete
> **Sprint:** 2611142200-night-set-pieces-sprint.md — iteration 2
> **Author:** Claude Sonnet 5.5 (patch)
> **Parent:** 2611142311-fights-tally-plan.md
> **Directive:** Execute 2611142311-fights-tally-plan.md in plan-execution mode (sprint iteration 2 `patch!` step)
> **Source Plan:** 2611142311-fights-tally-plan.md
> **Related Projex:** 2611142229-intel-cap-areas-patch.md (iteration-1 reference table + digest, still current) | 2611142022-night-set-pieces-proposal.md
> **Result:** Success

---

## Summary

Added `run.fights` (+1 at each `combat_start`) and a `tally` key in `sim.json`, plus a README paragraph. Code commit `8cb349f`. Run vars are outside the digest: the 39-row table and 39 digest lines are byte-identical to iteration 1. Post-cap tally baseline recorded below.

---

## Changes

**File:** `ExpeditionFramework/combat.json` — Modified. `{ "add": { "var": "run.fights", "value": 1 } }` first in `kits.fighting.on.combat_start`, with a 4-line rationale comment (names the rejected `room_fight` site and its consequence). Only write of `run.fights` in the pack. Why: every fight starts with `engage`, which emits `combat_start` once; covers both engage sites.

**File:** `sim.json` — Modified. `"tally": ["fights", "kills", "found_items", "credits_found"]` between `runs` and `expect`.

**File:** `README.md` — Modified. One paragraph after the stranger's-reads paragraph: `run --tally` and the `fights` definition.

Working files equal `<scratch>/sprint/it2/plan-dryrun/planned/` (CRLF kept: 564/564, 292/292, 262/262).

---

## Tally Baseline (post-cap reference)

`fights` = fights entered, boss included; a standoff left without combat is not counted. Each column is the per-row mean over 2000 runs. Area means are plain means over each area's rows (Sump 12, Annex 20, Foundry 7), same convention as the cleared/KO area means.

Per-area means (`NER-tally-means.txt`):

```
area        rows        fights         kills   found_items credits_found
ne_sump       12         2.468         1.979         6.760       109.958
ne_annex      20         2.481         1.668         5.584       164.273
ne_foundry     7         2.959         2.951         8.627       453.801
```

Per-row tally (`NER-tally.txt`):

```
tally: mean of run.NAME at run end
row      area               kit                     bot        runs  fights   kills found_items credits_found
runs[0]  ne_sump            random0+random1+random2 random     2000    2.57    0.58        2.27         29.30
runs[1]  ne_annex           random0+random1+random2 random     2000    2.35    0.30        1.80         18.36
runs[2]  ne_foundry         random0+random1+random2 random     2000    2.13    0.26        1.68         17.13
runs[3]  ne_sump            handmade                careful    2000    2.47    2.59        8.01        104.88
runs[4]  ne_sump            smg                     careful    2000    2.76    3.08        9.95        203.18
runs[5]  ne_annex           handmade                careful    2000    2.26    1.82        5.63         72.77
runs[6]  ne_annex           smg-5med                careful    2000    3.05    3.14        8.87        320.09
runs[7]  ne_annex           shotgun                 careful    2000    3.02    3.17        9.05        359.64
runs[8]  ne_foundry         smg-5med                careful    2000    2.81    3.22        9.13        415.02
runs[9]  ne_foundry         shotgun                 careful    2000    2.90    3.41        9.71        491.50
runs[10] ne_sump            knife                   careful    2000    1.60    0.87        4.57         18.50
runs[11] ne_annex           knife                   careful    2000    1.24    0.34        3.23         16.94
runs[12] ne_sump            smg-nomed               careful    2000    2.77    3.05        9.86        195.50
runs[13] ne_sump            handmade                greedy     2000    2.83    2.81        8.76        147.29
runs[14] ne_sump            smg                     greedy     2000    2.81    3.13       10.09        209.75
runs[15] ne_annex           handmade                greedy     2000    2.70    1.92        5.98         77.12
runs[16] ne_annex           smg-5med                greedy     2000    3.39    3.30        9.40        404.47
runs[17] ne_annex           shotgun                 greedy     2000    3.36    3.38        9.80        452.36
runs[18] ne_foundry         smg-5med                greedy     2000    3.21    3.45        9.96        553.69
runs[19] ne_foundry         shotgun                 greedy     2000    3.23    3.59       10.29        611.31
runs[20] ne_sump            knife                   greedy     2000    1.77    1.09        5.29         38.26
runs[21] ne_annex           knife                   greedy     2000    1.53    0.60        3.86         21.56
runs[22] ne_sump            smg-nomed               greedy     2000    2.81    3.11       10.00        205.25
runs[23] ne_sump            random0+random1+random2 random     2000    2.47    0.54        2.29         25.82
runs[24] ne_annex           smg-5med                greedy     2000    3.42    3.33        9.40        409.06
runs[25] ne_annex           smg-5med                careful    2000    3.02    3.05        8.59        308.41
runs[26] ne_foundry         smg-5med                greedy     2000    3.22    3.36        9.83        547.08
runs[27] ne_annex           random0+random1+random2 random     2000    2.42    0.28        1.73         17.55
runs[28] ne_annex           pack_baton              careful    2000    1.41    0.25        3.52         12.10
runs[29] ne_annex           pack_baton              greedy     2000    1.69    0.41        4.58         38.38
runs[30] ne_annex           pack_baton              finisher   2000    1.74    0.87        4.59         41.27
runs[31] ne_annex           smg-5med                careful    2000    3.00    3.38        8.53        328.05
runs[32] ne_annex           smg-5med                careful    2000    2.93    3.05        8.27        338.35
runs[33] ne_sump            random0+random1+random2 random     2000    2.47    0.51        2.31         33.55
runs[34] ne_sump            handmade                careful    2000    2.29    2.39        7.72        108.22
runs[35] ne_annex           random0+random1+random2 random     2000    2.39    0.27        1.62         16.78
runs[36] ne_foundry         smg-5med                greedy     2000    3.21    3.37        9.79        540.88
runs[37] ne_annex           random0+random1+random2 random     2000    2.34    0.25        1.59         15.79
runs[38] ne_annex           random0+random1+random2 random     2000    2.36    0.26        1.64         16.41
```

---

## Verification

**Method:** EfSim `6f6b6b0` (`--no-build`), sequential. Evidence in `<scratch>/sprint/it2/`.

| ID | Check | Result |
|----|-------|--------|
| V9 | EF HEAD `6f6b6b0`, clean | PASS |
| V1 | 3 files equal `planned/` (`diff --strip-trailing-cr`) | PASS |
| V1b | one `"add"` of `run.fights`; CR count = line count in all 3 files | PASS (1; 564 564, 292 292, 262 262) |
| V2 | `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`, exit 0 | PASS (`NER-lint.txt`, `gates.exit`) |
| V3 | `run --digest --tally` exit 0, `all checks passed` x1 | PASS (`NER-run-digest-tally.txt`) |
| V4 | table `cmp` vs iteration-1 `NER-run.txt` | PASS (identical) |
| V5 | digest `cmp` vs iteration-1 `NER-digest.txt`; 39 lines | PASS |
| V5b | refcheck vs fenced blocks of 2611142229-intel-cap-areas-patch.md | PASS (both `identical`) |
| V6 | tally and means `cmp` vs planner dry run; no `WARN tally`; no row with `fights` <= 0 | PASS (0, 0) |
| V7 | 39 tally rows | PASS |
| V8 | site probe: `WARN tally: run.fp_diff was 0 in every run` x1; no row with `fights` != `fp`; probe means `cmp` | PASS |
| V10 | `diff --name-only de1f020..HEAD -- . ':!.projex'` | PASS (combat.json, README.md, sim.json) |

Site probe means (`probe-means.txt`; `fp` = counter at the pack's two `engage` sites, `rf` = `room_fight` entries, not a fight count):

```
area        rows        fights            fp       fp_diff            rf         kills   found_items credits_found
ne_sump       12         2.468         2.468         0.000         1.357         1.979         6.760       109.958
ne_annex      20         2.481         2.481         0.000         1.678         1.668         5.584       164.273
ne_foundry     7         2.959         2.959         0.000         1.857         2.951         8.627       453.801
```

`WARN tally: run.fp_diff was 0 in every run` (the expected all-zero note: `fights` equals the engage-site counter on every run of every row).

Evidence: `<scratch>/sprint/it2/` — `NER-lint.txt`, `gates.exit`, `NER-run-digest-tally.txt`, `NER-run.txt`, `NER-digest.txt`, `NER-tally.txt`, `NER-tally-means.txt`, `probe.txt`, `probe-means.txt`, `probe-pack/`.

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611142311-fights-tally-plan.md | Source plan | Marked `[PATCHED]`, Complete, moved to `closed/` |
| 2611142229-intel-cap-areas-patch.md | Iteration-1 reference | None; table and digest still current |
| 2611142200-night-set-pieces-sprint.md | Sprint nav | None (absorb's job) |

---

## Notes

- Deviations from plan: none.
