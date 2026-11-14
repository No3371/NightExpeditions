# Patch: Sump set pieces: dry ledge, rising water, rat warren

> **Status:** Complete
> **Sprint:** 2611142200-night-set-pieces-sprint.md — iteration 3
> **Author:** Claude Sonnet 5.5 (patch executor)
> **Parent:** 2611142358-sump-set-pieces-plan.md
> **Directive:** Execute 2611142358-sump-set-pieces-plan.md exactly (plan-execution mode)
> **Source Plan:** 2611142358-sump-set-pieces-plan.md
> **Related Projex:** 2611142022-night-set-pieces-proposal.md | 2611142229-intel-cap-areas-patch.md | 2611142322-fights-tally-patch.md
> **Result:** Success

---

## Summary

Sump gets one set piece on about one night in three: a dry ledge, rising water or a rat warren replaces the room roll on floor 2, 3 or 4 (never floor 1), with no map hint. NER data only. The pinned `apply.py` was run once; the seven files equal the plan's `planned/` byte for byte, and every output (run table, digests, tally, bands, probe, 4000-run table) equals the planner's dry run byte for byte. Nothing was tuned. Code commit `51fbba2`.

---

## Changes

**Files:** `ExpeditionFramework/rules.json`, `ExpeditionFramework/areas.json`, `ExpeditionFramework/kit.json`, `Localization/en.csv`, `Localization/zh.csv`, `sim.json`, `README.md` (all Modified).

- `rules.json`: `hazard` takes `params { harder: 0 }` (DC and find threshold add `arg.harder`). New shared effects `hot_room`, `forecast_room`, `floor_tail`. `room_table` mod is `run.alarm / 2 + run.next_mod`, clears `run.next_mod` first, and its `next_hot` branch calls `hot_room`. `enter_floor` = `enter_room`, cond(`forecast_room` | `room_table`), `uncast late`, `floor_tail`.
- `areas.json`: rooms `sump_plain` (weight 6), `sump_ledge`, `sump_flood`, `sump_warren`, each pinned by `memory.ne_sim_set_piece`. Sump `vars.set_at = "1 + dice(1, 3)"`, a Sump `layout` with one `set_pieces` pool slot, and the `set_pieces` pool. Template layout untouched.
- `kit.json`: `run_end` ends with `set memory.ne_sim_set_piece 0`, the key's only write (it keeps lint at 0 warnings).
- `en.csv`, `zh.csv`: five keys each (`ne_sump_ledge`, `ne_sump_ledge_echo`, `ne_sump_flood`, `ne_sump_warren`, `ne_sump_warren_hoard`) before `# Annex Nine`.
- `sim.json`: three pinned rows appended after `runs[38]` (seeds 2017/2018/2019, `memory.start.ne_sim_set_piece` 1/2/3), becoming `runs[39]`, `runs[40]`, `runs[41]`.
- `README.md`: `## Set pieces` section, a pinned-row paragraph, "The last eight use" to "The next eight use".

**Why:** accepted proposal's first slice (Option B), at the human's decisions: about 1 in 3 nights, a surprise with no map hint, all three variants kept.

---

## Carry-over rule

What an earlier room left for "the next room", when the next room is a set piece:

| Carry-over | Source today | On a set-piece room |
|---|---|---|
| Forecast scheduled at this depth (`scheduled(run.depth)`) | map `rooms` card, city cards | **Wins.** `forecast_room` runs, as on a plain floor (including the 10% "picked over"), `late` is let go as on a plain floor, and that night has no set piece |
| `run.next_hot` (blown door) | Annex `door` event only, so never in the Sump | **Honored.** `hot_room` runs (the crowd fight), `late` is let go, and that night has no set piece |
| `late` role (an enemy who called for help 20% of the time) | `call_for_help`, `combat.json` | **Deferred** to the next plain floor. The set piece neither musters it nor uncasts it, and the next `room_table` musters it. If the next room is the final room, `enter_final` drops it, as it already does today |
| `run.next_quiet` (peddler) | `peddler` event | **Deferred** to the next plain floor. The set piece does not read or clear it |
| `run.free_searches` (tainted cache, clean water) | `tainted` event | **Lands** via `floor_tail`, as on every floor (it waits while the room is a fight, as today) |
| `run.next_mod` (new, dry ledge +2) | `sump_ledge` | Read and cleared by the next `room_table` roll; a forecast room in between leaves it for the next roll |

---

## Verification

**Gates (EF `6f6b6b0`, clean, `--no-build`, one sim at a time):**

```
V1  7 files cmp-identical to planned/ (rules, areas, kit, en, zh, sim, README)
V1b pin write count 1; seed 2017-2019 rows 3; sim.json removed lines 2
V2  lint night_expeditions_reborn: 0 error(s), 0 warning(s)   (lint exit 0)
V3  run --digest --tally: exit 0, "all checks passed" x1
V4  annex/foundry table rows identical: True
    annex/foundry digest lines identical: True (27 lines)
V5  RESULT: PASS (bands exit 0)
V6  NER-run, NER-digest, NER-tally, NER-bands: cmp 0 vs dry run
V7  probe tally: cmp 0 vs dry run (probe exit 0)
    --runs 4000 output: cmp 0 vs dry run
```

**Sign-off table** (proposal format; human tick boxes left unticked)

Sump rows (cleared, KO): iteration 1 -> new (delta)

| Row | Cleared | KO |
|---|---|---|
| runs[ 0] random | 20.9 -> 20.2 (-0.7) | 64.7 -> 64.6 (-0.1) |
| runs[ 3] handmade careful | 42.4 -> 41.7 (-0.7) | 5.8 -> 6.7 (+0.9) |
| runs[ 4] smg careful | 92.0 -> 92.6 (+0.6) | 1.7 -> 1.6 (-0.1) |
| runs[10] knife careful | 11.2 -> 12.4 (+1.2) | 11.4 -> 11.7 (+0.3) |
| runs[12] smg-nomed careful | 90.8 -> 89.9 (-0.9) | 2.0 -> 2.2 (+0.2) |
| runs[13] handmade greedy | 64.9 -> 61.1 (-3.8) FLAG 3-5 | 19.9 -> 22.4 (+2.5) |
| runs[14] smg greedy | 97.2 -> 97.6 (+0.4) | 2.1 -> 1.8 (-0.3) |
| runs[20] knife greedy | 24.4 -> 24.7 (+0.3) | 44.9 -> 44.9 (+0.0) |
| runs[22] smg-nomed greedy | 94.7 -> 94.4 (-0.3) | 2.9 -> 2.9 (+0.0) |
| runs[23] random (memory carry) | 21.1 -> 22.1 (+1.0) | 64.5 -> 63.9 (-0.6) |
| runs[33] random (intel) | 23.0 -> 22.0 (-1.0) | 63.9 -> 64.2 (+0.3) |
| runs[34] handmade careful intel | 47.5 -> 46.9 (-0.6) | 7.9 -> 7.6 (-0.3) |

Max |delta| 3.8 (band: 3 pp ok, 3-5 explained below, >5 sign-off).

Sump area mean: cleared 52.51 -> 52.13 (-0.38), KO 24.31 -> 24.54 (+0.23). Band +-1.5: ok.

Sump tally per night (12 existing rows), base -> new:

| Metric | Base | New | Delta | Band |
|---|---|---|---|---|
| fights | 2.468 | 2.458 | -0.4% | +-5%, ok |
| kills | 1.979 | 1.976 | -0.2% | info |
| found_items | 6.760 | 6.712 | -0.7% | at most +5%, ok |
| credits_found | 109.958 | 108.058 | -1.7% | at most +5%, ok |

Pinned rows vs `runs[3]` (42.4 / 5.8, finds 8.01):

| Pinned row | Cleared | KO | Fights | Finds | Credits | Cap |
|---|---|---|---|---|---|---|
| dry ledge (`runs[39]`) | 53.4 | 7.2 (+1.4) | 2.14 | 7.88 (-0.13) | 116.3 | KO +3, ok |
| rising water (`runs[40]`) | 54.8 | 7.8 (+2.0) | 2.15 | 7.16 (-0.85) | 116.4 | KO +3, ok |
| rat warren (`runs[41]`) | 25.2 | 5.0 (-0.8) | 2.95 | 8.64 (+0.63) | 73.5 | KO +5, finds +1.5, ok |

Annex/Foundry digest lines identical ✓ (27 table rows and 27 digest lines)

Human sign-off: [ ] bands accepted  [ ] frequency (about 1 in 3) felt right  [ ] variants kept

**3-5 pp explanation, `runs[13]` Sump handmade greedy.** 2000 runs: cleared 64.9 -> 61.1 (-3.8), KO 19.9 -> 22.4 (+2.5). At `--runs 4000` (`NER-run4000.txt` vs iteration 1's `NER-run4000.txt`): cleared 63.6 -> 61.9 (-1.7), KO 20.1 -> 22.8 (+2.7), so about half the 2000-run drop is noise (2 sigma is about 3.0 pp). The rest is real and expected: the weakest gun with the boss-pushing bot takes the warren's sure fight (no standoff to slip) before the boss. It stays within +-3 at 4000. Not a sign-off item. A future derive may trim the warren (searches 2 -> 1, or a standoff) if the human wants it flatter.

**Probe (scratch copy with counters).** Unpinned Sump rows: `sp_any` 0.32 on `runs[3]` and `runs[13]`: a set piece is reached on about 1/3 of nights (runs that end early never reach it); `sp_lost` 0.00. Intel rows: `runs[33]` `sp_any` 0.22 / `sp_lost` 0.08, `runs[34]` 0.25 / 0.05, so forecasts take the set-piece room. Pinned rows `runs[39]`/`[40]`/`[41]`: `sp_pin` 1/2/3, `sp_kind` 0.97/1.95/2.89 (`sp_pin` x `sp_any`), so the pinned piece and only it plays. `nm_used` 0.67 on the ledge row (+2 spent on the next plain floor when one follows) and 0.00 on flood and warren.

**Scope:** `git diff --name-only c1739d5..HEAD -- . ':!.projex'` lists exactly the seven files.

**Evidence:** `<scratch>/sprint/it3/`: `NER-lint.txt`, `NER-run-digest-tally.txt`, `NER-run.txt`, `NER-digest.txt`, `NER-tally.txt`, `NER-bands.txt`, `probe.txt`, `NER-run4000.txt`, `gates.exit`; the planner's dry run in `plan-dryrun/` untouched.

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|---|---|---|
| 2611142358-sump-set-pieces-plan.md | Source plan | Marked [PATCHED], Status Complete, moved to closed/ |
| 2611142200-night-set-pieces-sprint.md | Sprint | None (absorb's job) |

---

## Notes

- `next_hot` never fires in the Sump (the `door` event is Annex-only), so the honored-`next_hot` branch is unexercised by any row. The Annex digest identity proves `hot_room` is the old body unchanged.
- `memory.ne_sim_set_piece` ships in game data. It is 0 in play and reset to 0 at every run end.
- `new-projex` placed this doc in `.projex/closed/` (patches are born closed), not `.projex/`.

---

## Reference: full 42-row table (iteration 3)

```
area               kit          bot        runs  cleared  knocked out  extracted
ne_sump            random0+random1+random2 random     2000    20.2%        64.6%      35.4%
ne_annex           random0+random1+random2 random     2000    10.0%        76.1%      24.0%
ne_foundry         random0+random1+random2 random     2000     6.8%        78.6%      21.4%
ne_sump            handmade     careful    2000    41.7%         6.7%      93.3%
ne_sump            smg          careful    2000    92.6%         1.6%      98.5%
ne_annex           handmade     careful    2000     4.6%        18.2%      81.9%
ne_annex           smg-5med     careful    2000    38.9%        14.9%      85.2%
ne_annex           shotgun      careful    2000    46.3%        13.8%      86.3%
ne_foundry         smg-5med     careful    2000    34.3%        17.9%      82.2%
ne_foundry         shotgun      careful    2000    41.1%        16.7%      83.3%
ne_sump            knife        careful    2000    12.4%        11.7%      88.3%
ne_annex           knife        careful    2000     5.1%        11.1%      88.9%
ne_sump            smg-nomed    careful    2000    89.9%         2.2%      97.8%
ne_sump            handmade     greedy     2000    61.1%        22.4%      77.7%
ne_sump            smg          greedy     2000    97.6%         1.8%      98.2%
ne_annex           handmade     greedy     2000     6.3%        47.1%      52.9%
ne_annex           smg-5med     greedy     2000    53.4%        31.0%      69.0%
ne_annex           shotgun      greedy     2000    61.5%        25.3%      74.7%
ne_foundry         smg-5med     greedy     2000    46.4%        37.3%      62.7%
ne_foundry         shotgun      greedy     2000    54.0%        31.2%      68.8%
ne_sump            knife        greedy     2000    24.7%        44.9%      55.2%
ne_annex           knife        greedy     2000     7.6%        50.1%      50.0%
ne_sump            smg-nomed    greedy     2000    94.4%         2.9%      97.2%
ne_sump            random0+random1+random2 random     2000    22.1%        63.9%      36.2%
ne_annex           smg-5med     greedy     2000    52.9%        30.8%      69.2%
ne_annex           smg-5med     careful    2000    37.2%        15.0%      85.1%
ne_foundry         smg-5med     greedy     2000    46.3%        36.0%      64.0%
ne_annex           random0+random1+random2 random     2000     9.4%        76.8%      23.3%
ne_annex           pack_baton   careful    2000     5.9%        13.0%      87.1%
ne_annex           pack_baton   greedy     2000    11.6%        49.3%      50.8%
ne_annex           pack_baton   finisher   2000    10.3%        51.2%      48.9%
ne_annex           smg-5med     careful    2000    41.5%        14.3%      85.8%
ne_annex           smg-5med     careful    2000    43.2%        15.6%      84.5%
ne_sump            random0+random1+random2 random     2000    22.0%        64.2%      35.8%
ne_sump            handmade     careful    2000    46.9%         7.6%      92.4%
ne_annex           random0+random1+random2 random     2000     9.0%        74.8%      25.2%
ne_foundry         smg-5med     greedy     2000    45.7%        36.3%      63.7%
ne_annex           random0+random1+random2 random     2000     8.4%        76.2%      23.8%
ne_annex           random0+random1+random2 random     2000     8.6%        75.9%      24.1%
ne_sump            handmade     careful    2000    53.4%         7.2%      92.8%
ne_sump            handmade     careful    2000    54.8%         7.8%      92.3%
ne_sump            handmade     careful    2000    25.2%         5.0%      95.1%
```

## Reference: 42 digest lines (iteration 3)

```
digest runs[0] ne_sump random0+random1+random2 random 92d02b0165f37c20fd920d019d8fd8b50215ba51336c3e69b0ba49d645d34ce1
digest runs[1] ne_annex random0+random1+random2 random 26c095dd28f7c5f7c845b08781b01a7aeebf2eda8d52850167fde939e5f5c8f7
digest runs[2] ne_foundry random0+random1+random2 random 1b4baaf169ebf61bac5153607b51fcf9e0c629b022d42bbce63d8fa81359549d
digest runs[3] ne_sump handmade careful b0cc81bb4e12909f1ca57732db8100d56777e34abe92f1a3d04aa66b10347ff6
digest runs[4] ne_sump smg careful 4fcce58cac00195f10ee27844733fa400f80b2dbf025a73f08b13f3463aca741
digest runs[5] ne_annex handmade careful 73552e8fbf2620f9363dc339f54bae39b89ac29165d06804ef0be350d46dfb2c
digest runs[6] ne_annex smg-5med careful cd3e7c33c7713f9c0d1493c1bf94c7813af59203477555b1139ed3ee0b604783
digest runs[7] ne_annex shotgun careful fddfe3b017f72f5e1518c507ca14d336625d7d52ba5b02a7659f12406af4152e
digest runs[8] ne_foundry smg-5med careful 9e212bbd5d5a87395a8e161a46ad3fd6a70375aec6e90c3db6410c40dab214c0
digest runs[9] ne_foundry shotgun careful 3cc393190674ee0b7b3cc43ed0059e0eecda94809f622c1543c2ff61b86bd60e
digest runs[10] ne_sump knife careful f2415e1a4bc2bdb5c8ba3808dc7f40ef20aceb99e737c78497103b3052c17b86
digest runs[11] ne_annex knife careful 184df488af4df607ea3dbfdb0dfd2d0d6edf195e64148906594d9810067cdbf3
digest runs[12] ne_sump smg-nomed careful 072bcf60e83f8d3940e6478df84b8de5661eb19a201fbd497d0dc8d3be5d9208
digest runs[13] ne_sump handmade greedy 3f5e19da818e145ce0369ddf890feab71c4669271e6d52cc8bb3524a101ed256
digest runs[14] ne_sump smg greedy 9ced37a017bf86ea3716cc82cb2708138b23847d47fb6c52f43c60b9b9fe70a5
digest runs[15] ne_annex handmade greedy c36db985a5ddf5ec503c5c951baa961ba638d285f0b6ac9bf3efa510cffb9c11
digest runs[16] ne_annex smg-5med greedy 2f926a4d00be0976a35e83a33ff106465d76c737f4f4c3f49c679ebb007442ca
digest runs[17] ne_annex shotgun greedy 351f86633351f9b19c23b51bc4898bb83715ee03ac4d2e1d6e623af53e55445f
digest runs[18] ne_foundry smg-5med greedy 7375f3fc7fb8dcde223f429390d88da40a2b352e3aca3d55850b9adae912a58d
digest runs[19] ne_foundry shotgun greedy 1fde465fbfa7fc5f190138701976511731327cb1a4abb89bf714711853b41008
digest runs[20] ne_sump knife greedy 2ebba03535e3a9be04843ffe13b038b7f459e4c0c96301d3ac2249576cd6dd69
digest runs[21] ne_annex knife greedy 752dbadcd52e59462e7770de6e29a95495c3f1eaf3829120aaef91b7b9ee1783
digest runs[22] ne_sump smg-nomed greedy 943d1a61470259b11f3280c295ebb713d733d7e23f06562dc88f814e5ed9edad
digest runs[23] ne_sump random0+random1+random2 random 9cda7204e1e284cbac8c07977299f2c58d2fc587c89dc8f03c0e9b2e16efa8c2
digest runs[24] ne_annex smg-5med greedy 46967cccd98aec2eb145d8013d055718ffbb1077f0823dd37084e62f2ec7271f
digest runs[25] ne_annex smg-5med careful 2bc7ee1b7f695b57a8286df07dcec981cb14d5bfd371e810489cacf73f1bde42
digest runs[26] ne_foundry smg-5med greedy 340753d73f4d838d9f6228b8bd74d67856647b27c553a41484da8b765dfe2146
digest runs[27] ne_annex random0+random1+random2 random 817aa639257ab64713aedb82672f3f154897c2a8ffb62e69e4045800971bf56d
digest runs[28] ne_annex pack_baton careful 083355622b4a4cc119e2b1b20db7a20672304f64021dc2ec1e929fe0788c46e7
digest runs[29] ne_annex pack_baton greedy 0d6ee0fc024da43b75ce6da0194b41a34d37dbaee0801dbccd4e0974ae298777
digest runs[30] ne_annex pack_baton finisher 6abdb70008b9a35c24b41305e0c8304cfb364ba38f924e8b53f3a24b7b90aa37
digest runs[31] ne_annex smg-5med careful e2be1ccd4d26eb6da3348c226e542982f58a4dac06af70db3ddf8578b8ccd5b9
digest runs[32] ne_annex smg-5med careful 5c4293f649c9753935c60180697b5285c2984cfd74ab1f75a7e6174207b9681e
digest runs[33] ne_sump random0+random1+random2 random dd5d56e1c2bc3a93fe84baac2010539bc713840a2b9c62caea7572af4b292a27
digest runs[34] ne_sump handmade careful d820273a38be9b1dae3c2a9e174cde240112956ff4af91e69130adb6d2563de0
digest runs[35] ne_annex random0+random1+random2 random 4a6ee7ea6239ea406baaeeccc1a7ccf504f5051c59095e58e00f05a18af9aa74
digest runs[36] ne_foundry smg-5med greedy 8589f531b993cf3fcf12f0088a8dd2960d04fae4628e17af4ce49673a2aa1901
digest runs[37] ne_annex random0+random1+random2 random 7417995f90e0242d67aa718f471f2bb5a1ab97065fc8ec41f20fa5c598ad17ca
digest runs[38] ne_annex random0+random1+random2 random 79f3ba65fc63d63cea669058ebcaf0832d66826969dfe52da07ba4060342e8cc
digest runs[39] ne_sump handmade careful af7b05fa79aebab01e3ba44c7189b14b5d187ddc0fabb8dd059219e69db64f90
digest runs[40] ne_sump handmade careful 2e9d6cdb44fd0b7fb9867e7429f14ba015cbb45c5ad916d09900b202c24d8e36
digest runs[41] ne_sump handmade careful b70ddeea83d0fd0a69b6239a0e7cae952db51c7f8eda576d7eb1bfb43acb3f57
```

## Reference: tally (iteration 3)

```
tally: mean of run.NAME at run end
row      area               kit                     bot        runs  fights   kills found_items credits_found
runs[0]  ne_sump            random0+random1+random2 random     2000    2.54    0.52        2.16         25.02
runs[1]  ne_annex           random0+random1+random2 random     2000    2.35    0.30        1.80         18.36
runs[2]  ne_foundry         random0+random1+random2 random     2000    2.13    0.26        1.68         17.13
runs[3]  ne_sump            handmade                careful    2000    2.44    2.56        7.87        100.04
runs[4]  ne_sump            smg                     careful    2000    2.73    3.05        9.86        200.72
runs[5]  ne_annex           handmade                careful    2000    2.26    1.82        5.63         72.77
runs[6]  ne_annex           smg-5med                careful    2000    3.05    3.14        8.87        320.09
runs[7]  ne_annex           shotgun                 careful    2000    3.02    3.17        9.05        359.64
runs[8]  ne_foundry         smg-5med                careful    2000    2.81    3.22        9.13        415.02
runs[9]  ne_foundry         shotgun                 careful    2000    2.90    3.41        9.71        491.50
runs[10] ne_sump            knife                   careful    2000    1.61    0.90        4.53         17.62
runs[11] ne_annex           knife                   careful    2000    1.24    0.34        3.23         16.94
runs[12] ne_sump            smg-nomed               careful    2000    2.75    3.09        9.86        193.32
runs[13] ne_sump            handmade                greedy     2000    2.82    2.77        8.73        139.55
runs[14] ne_sump            smg                     greedy     2000    2.79    3.12       10.07        210.16
runs[15] ne_annex           handmade                greedy     2000    2.70    1.92        5.98         77.12
runs[16] ne_annex           smg-5med                greedy     2000    3.39    3.30        9.40        404.47
runs[17] ne_annex           shotgun                 greedy     2000    3.36    3.38        9.80        452.36
runs[18] ne_foundry         smg-5med                greedy     2000    3.21    3.45        9.96        553.69
runs[19] ne_foundry         shotgun                 greedy     2000    3.23    3.59       10.29        611.31
runs[20] ne_sump            knife                   greedy     2000    1.79    1.16        5.36         37.82
runs[21] ne_annex           knife                   greedy     2000    1.53    0.60        3.86         21.56
runs[22] ne_sump            smg-nomed               greedy     2000    2.79    3.09        9.99        203.62
runs[23] ne_sump            random0+random1+random2 random     2000    2.52    0.57        2.36         28.73
runs[24] ne_annex           smg-5med                greedy     2000    3.42    3.33        9.40        409.06
runs[25] ne_annex           smg-5med                careful    2000    3.02    3.05        8.59        308.41
runs[26] ne_foundry         smg-5med                greedy     2000    3.22    3.36        9.83        547.08
runs[27] ne_annex           random0+random1+random2 random     2000    2.42    0.28        1.73         17.55
runs[28] ne_annex           pack_baton              careful    2000    1.41    0.25        3.52         12.10
runs[29] ne_annex           pack_baton              greedy     2000    1.69    0.41        4.58         38.38
runs[30] ne_annex           pack_baton              finisher   2000    1.74    0.87        4.59         41.27
runs[31] ne_annex           smg-5med                careful    2000    3.00    3.38        8.53        328.05
runs[32] ne_annex           smg-5med                careful    2000    2.93    3.05        8.27        338.35
runs[33] ne_sump            random0+random1+random2 random     2000    2.43    0.50        2.20         29.72
runs[34] ne_sump            handmade                careful    2000    2.28    2.38        7.55        110.37
runs[35] ne_annex           random0+random1+random2 random     2000    2.39    0.27        1.62         16.78
runs[36] ne_foundry         smg-5med                greedy     2000    3.21    3.37        9.79        540.88
runs[37] ne_annex           random0+random1+random2 random     2000    2.34    0.25        1.59         15.79
runs[38] ne_annex           random0+random1+random2 random     2000    2.36    0.26        1.64         16.41
runs[39] ne_sump            handmade                careful    2000    2.14    2.15        7.88        116.34
runs[40] ne_sump            handmade                careful    2000    2.15    2.17        7.16        116.44
runs[41] ne_sump            handmade                careful    2000    2.95    3.32        8.64         73.50
```
