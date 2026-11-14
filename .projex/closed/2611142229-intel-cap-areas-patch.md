# Patch: intel-cap-areas

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (patch)
> **Sprint:** 2611142200-night-set-pieces-sprint.md — iteration 1
> **Parent:** 2611142212-intel-cap-plan.md
> **Directive:** Execute 2611142212-intel-cap-plan.md in plan-execution mode (patch step of sprint iteration 1)
> **Source Plan:** 2611142212-intel-cap-plan.md
> **Result:** Success
> **Related Projex:** 2611142022-night-set-pieces-proposal.md | 2611142200-night-set-pieces-sprint.md

---

## Summary

Map cards capped per area with EF `intel_max`: template `night_area` 3, `ne_sump` 2 (floor(rooms/2)). Template `intel` slots reordered `word_security`, `word_black`, `word_lower`, `boss`, `rooms` so the cap keeps city cards, then the boss rumour, then room tips. Old-order comment replaced; formula comments beside the `run.floors` layout and the Sump's `floors` var. README "The city hears" gained one paragraph. Code commit `70c9676`. Every gate and the probe matched the planner's dry run byte-for-byte.

## Changes

**File:** `ExpeditionFramework/areas.json` — Modified. Hunk A: `intel_max: 3` + 4-line comment after template `layout`. Hunk B: `intel` block reordered (slot bodies verbatim) with rewritten priority comment. Hunk C: `ne_sump` `intel_max: 2` + comment after `vars`. Working file identical (modulo CR) to the plan's `areas.json.planned` (V1 exit 0).
**File:** `README.md` — Modified. One 4-line paragraph after "The upper level and the revolution have no card." (CRLF kept).

## Verification

| ID | Result |
|---|---|
| V1 diff vs planned | exit 0 |
| V1b old comment count | 0 |
| V2 lint --strict | `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`, exit 0 |
| V3 run --runs 4000 | exit 0; `ef-sim night_expeditions_reborn: all checks passed` |
| V4 cmp digest run vs dry run | identical |
| V5a/V5b | differing lines `32 33 34 35` (= runs[31..34]) |
| V5c non-table lines | identical |
| V6 means | identical to dry-run means |
| V7 probe | capped and uncapped tally identical to dry run; capped pc_over/pc_boss_late/pc_rooms_late 0.00 on all rows |
| V8 EF | `6f6b6b0`, status clean |
| V9 diff 83bd9e2..HEAD outside .projex | `ExpeditionFramework/areas.json`, `README.md` |
| V10 NER master | `fc05603`; only the 5 untracked idea docs |

Status: PASS. Criteria C1–C10 met.

## New reference

### Area means (plain mean of area rows; baseline = NER `fc05603` content)

```
ne_sump     rows 12  cleared  52.35 ->  52.51 (+0.16)  KO  24.23 ->  24.31 (+0.07)
ne_annex    rows 20  cleared  23.70 ->  23.58 (-0.11)  KO  38.84 ->  39.02 (+0.18)
ne_foundry  rows  7  cleared  39.23 ->  39.23 (+0.00)  KO  36.29 ->  36.29 (+0.00)
```

Movement: Sump +0.16 cleared / +0.07 KO; Annex -0.11 / +0.18; Foundry unchanged (no intel rows). Only the four `intel: true` rows moved. The Annex KO rise shifts the later Foundry ≥ Annex + 3 pp target by that much.

### Moved rows (baseline vs new)

```
runs[31] baseline: ne_annex           smg-5med     careful    2000    42.8%        12.6%      87.4%
runs[31] new:      ne_annex           smg-5med     careful    2000    41.5%        14.3%      85.8%
digest base: digest runs[31] ne_annex smg-5med careful f9fa93a256fc0c63812d0612199169e4726e3578aeb45b2f10b4d29a77098287
digest new:  digest runs[31] ne_annex smg-5med careful e2be1ccd4d26eb6da3348c226e542982f58a4dac06af70db3ddf8578b8ccd5b9

runs[32] baseline: ne_annex           smg-5med     careful    2000    44.1%        13.6%      86.5%
runs[32] new:      ne_annex           smg-5med     careful    2000    43.2%        15.6%      84.5%
digest base: digest runs[32] ne_annex smg-5med careful b7627373d45d92f39cedc347ecf6fa27191bd9c455955c0cf81b9b606db0285e
digest new:  digest runs[32] ne_annex smg-5med careful 5c4293f649c9753935c60180697b5285c2984cfd74ab1f75a7e6174207b9681e

runs[33] baseline: ne_sump            random0+random1+random2 random     2000    21.3%        63.3%      36.8%
runs[33] new:      ne_sump            random0+random1+random2 random     2000    23.0%        63.9%      36.1%
digest base: digest runs[33] ne_sump random0+random1+random2 random ff5f6b1317b3c65da088481b51aa62515062e71926aae86372660c9c6181a48d
digest new:  digest runs[33] ne_sump random0+random1+random2 random a44d383e1c9716c771a69f1e5c5c151b0b4a12ac24588d2256bce792b7871f17

runs[34] baseline: ne_sump            handmade     careful    2000    47.3%         7.6%      92.5%
runs[34] new:      ne_sump            handmade     careful    2000    47.5%         7.9%      92.2%
digest base: digest runs[34] ne_sump handmade careful b17963f1d64a2da83156864a601a6afb035ef0133f172826f907f0a80ad58581
digest new:  digest runs[34] ne_sump handmade careful bf20140ff9a63c539e8c29db3dd63ef6c25ddfc25d838df3cad3d8a30acf9cde
```

### Gates

- Lint: `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`
- `--runs 4000`: `ef-sim night_expeditions_reborn: all checks passed`

### Probe tally, capped (2000 runs per row)

```
tally: mean of run.NAME at run end
row     area               kit      bot        runs pc_words pc_boss pc_rooms pc_total pc_over pc_full pc_boss_late pc_rooms_late
runs[0] ne_sump            smg-5med careful    2000     0.00    0.51     0.75     1.27    0.00    0.44         0.00          0.00
runs[1] ne_sump            smg-5med careful    2000     0.96    0.37     0.39     1.72    0.00    0.76         0.00          0.00
runs[2] ne_annex           smg-5med careful    2000     0.99    0.51     0.67     2.17    0.00    0.44         0.00          0.00
runs[3] ne_foundry         smg-5med careful    2000     0.52    0.49     0.79     1.80    0.00    0.26         0.00          0.00
runs[4] ne_annex           smg-5med careful    2000     0.00    0.51     0.85     1.36    0.00    0.10         0.00          0.00
WARN tally: run.pc_over was 0 in every run
WARN tally: run.pc_boss_late was 0 in every run
WARN tally: run.pc_rooms_late was 0 in every run
```

### Probe tally, uncapped (`intel_max` 99)

```
tally: mean of run.NAME at run end
row     area               kit      bot        runs pc_words pc_boss pc_rooms pc_total pc_over pc_full pc_boss_late pc_rooms_late
runs[0] ne_sump            smg-5med careful    2000     0.00    0.51     0.86     1.37    0.11    0.33         0.00          0.00
runs[1] ne_sump            smg-5med careful    2000     0.96    0.49     0.88     2.33    0.44    0.32         0.12          0.32
runs[2] ne_annex           smg-5med careful    2000     0.99    0.51     0.85     2.35    0.16    0.29         0.00          0.08
runs[3] ne_foundry         smg-5med careful    2000     0.52    0.49     0.84     1.85    0.05    0.21         0.00          0.00
runs[4] ne_annex           smg-5med careful    2000     0.00    0.51     0.85     1.36    0.00    0.10         0.00          0.00
```

### Default run table (39 rows)

```
area               kit          bot        runs  cleared  knocked out  extracted
ne_sump            random0+random1+random2 random     2000    20.9%        64.7%      35.3%
ne_annex           random0+random1+random2 random     2000    10.0%        76.1%      24.0%
ne_foundry         random0+random1+random2 random     2000     6.8%        78.6%      21.4%
ne_sump            handmade     careful    2000    42.4%         5.8%      94.2%
ne_sump            smg          careful    2000    92.0%         1.7%      98.4%
ne_annex           handmade     careful    2000     4.6%        18.2%      81.9%
ne_annex           smg-5med     careful    2000    38.9%        14.9%      85.2%
ne_annex           shotgun      careful    2000    46.3%        13.8%      86.3%
ne_foundry         smg-5med     careful    2000    34.3%        17.9%      82.2%
ne_foundry         shotgun      careful    2000    41.1%        16.7%      83.3%
ne_sump            knife        careful    2000    11.2%        11.4%      88.6%
ne_annex           knife        careful    2000     5.1%        11.1%      88.9%
ne_sump            smg-nomed    careful    2000    90.8%         2.0%      98.0%
ne_sump            handmade     greedy     2000    64.9%        19.9%      80.1%
ne_sump            smg          greedy     2000    97.2%         2.1%      98.0%
ne_annex           handmade     greedy     2000     6.3%        47.1%      52.9%
ne_annex           smg-5med     greedy     2000    53.4%        31.0%      69.0%
ne_annex           shotgun      greedy     2000    61.5%        25.3%      74.7%
ne_foundry         smg-5med     greedy     2000    46.4%        37.3%      62.7%
ne_foundry         shotgun      greedy     2000    54.0%        31.2%      68.8%
ne_sump            knife        greedy     2000    24.4%        44.9%      55.2%
ne_annex           knife        greedy     2000     7.6%        50.1%      50.0%
ne_sump            smg-nomed    greedy     2000    94.7%         2.9%      97.2%
ne_sump            random0+random1+random2 random     2000    21.1%        64.5%      35.6%
ne_annex           smg-5med     greedy     2000    52.9%        30.8%      69.2%
ne_annex           smg-5med     careful    2000    37.2%        15.0%      85.1%
ne_foundry         smg-5med     greedy     2000    46.3%        36.0%      64.0%
ne_annex           random0+random1+random2 random     2000     9.4%        76.8%      23.3%
ne_annex           pack_baton   careful    2000     5.9%        13.0%      87.1%
ne_annex           pack_baton   greedy     2000    11.6%        49.3%      50.8%
ne_annex           pack_baton   finisher   2000    10.3%        51.2%      48.9%
ne_annex           smg-5med     careful    2000    41.5%        14.3%      85.8%
ne_annex           smg-5med     careful    2000    43.2%        15.6%      84.5%
ne_sump            random0+random1+random2 random     2000    23.0%        63.9%      36.1%
ne_sump            handmade     careful    2000    47.5%         7.9%      92.2%
ne_annex           random0+random1+random2 random     2000     9.0%        74.8%      25.2%
ne_foundry         smg-5med     greedy     2000    45.7%        36.3%      63.7%
ne_annex           random0+random1+random2 random     2000     8.4%        76.2%      23.8%
ne_annex           random0+random1+random2 random     2000     8.6%        75.9%      24.1%
WARN sim.json: bots.careful[3] never picked an option
WARN sim.json: bots.careful[4] never picked an option
WARN sim.json: bots.careful[8] never picked an option
WARN sim.json: bots.careful[9] never picked an option
WARN sim.json: bots.careful[16] never picked an option
WARN sim.json: bots.careful[20] never picked an option
WARN sim.json: bots.greedy[3] never picked an option
WARN sim.json: bots.greedy[4] never picked an option
WARN sim.json: bots.greedy[8] never picked an option
WARN sim.json: bots.greedy[9] never picked an option
WARN sim.json: bots.greedy[16] never picked an option
WARN sim.json: bots.greedy[20] never picked an option
WARN sim.json: bots.finisher[3] never picked an option
WARN sim.json: bots.finisher[4] never picked an option
WARN sim.json: bots.finisher[8] never picked an option
WARN sim.json: bots.finisher[9] never picked an option
WARN sim.json: bots.finisher[12] never picked an option
WARN sim.json: bots.finisher[16] never picked an option
WARN sim.json: bots.finisher[20] never picked an option
WARN sim.json: bots.finisher[21] never picked an option
packing: 6 case(s), 0 failed
loot: 2 case(s), 0 failed
ef-sim night_expeditions_reborn: all checks passed
```

### Digest (39 lines)

```
digest runs[0] ne_sump random0+random1+random2 random b36e2a61b20162c85d78685f09af7b193dbfab4a2387e1e8fc84f0b69def32da
digest runs[1] ne_annex random0+random1+random2 random 26c095dd28f7c5f7c845b08781b01a7aeebf2eda8d52850167fde939e5f5c8f7
digest runs[2] ne_foundry random0+random1+random2 random 1b4baaf169ebf61bac5153607b51fcf9e0c629b022d42bbce63d8fa81359549d
digest runs[3] ne_sump handmade careful b5c720be6dbb724ccc349defa2bd5e8275e6e5d2b0a223744f676e1f7f22db05
digest runs[4] ne_sump smg careful 2787dc98bd8845eef7c24e192d10e8ce7f5638b5e22ba74957c48fe9761e5c58
digest runs[5] ne_annex handmade careful 73552e8fbf2620f9363dc339f54bae39b89ac29165d06804ef0be350d46dfb2c
digest runs[6] ne_annex smg-5med careful cd3e7c33c7713f9c0d1493c1bf94c7813af59203477555b1139ed3ee0b604783
digest runs[7] ne_annex shotgun careful fddfe3b017f72f5e1518c507ca14d336625d7d52ba5b02a7659f12406af4152e
digest runs[8] ne_foundry smg-5med careful 9e212bbd5d5a87395a8e161a46ad3fd6a70375aec6e90c3db6410c40dab214c0
digest runs[9] ne_foundry shotgun careful 3cc393190674ee0b7b3cc43ed0059e0eecda94809f622c1543c2ff61b86bd60e
digest runs[10] ne_sump knife careful aebd0b4e769f0773dc2e839ca5fb631ecad7956496d2c222037b8878d69472a4
digest runs[11] ne_annex knife careful 184df488af4df607ea3dbfdb0dfd2d0d6edf195e64148906594d9810067cdbf3
digest runs[12] ne_sump smg-nomed careful 88c961411b51287ff9f9e5b79023495525c9af981b8b5802f3b45b8e5e1323c2
digest runs[13] ne_sump handmade greedy 43abf948b82da1e23d70ea41595744024ceb59a9661da5eb1091eef995f532af
digest runs[14] ne_sump smg greedy 1fc66cbdd1792013d08836eba0e5689c3daad0fab1667616157606792c6e70e0
digest runs[15] ne_annex handmade greedy c36db985a5ddf5ec503c5c951baa961ba638d285f0b6ac9bf3efa510cffb9c11
digest runs[16] ne_annex smg-5med greedy 2f926a4d00be0976a35e83a33ff106465d76c737f4f4c3f49c679ebb007442ca
digest runs[17] ne_annex shotgun greedy 351f86633351f9b19c23b51bc4898bb83715ee03ac4d2e1d6e623af53e55445f
digest runs[18] ne_foundry smg-5med greedy 7375f3fc7fb8dcde223f429390d88da40a2b352e3aca3d55850b9adae912a58d
digest runs[19] ne_foundry shotgun greedy 1fde465fbfa7fc5f190138701976511731327cb1a4abb89bf714711853b41008
digest runs[20] ne_sump knife greedy 9c00ee694b8e87fd77152aaa489d11b2a8433aeac3c5de6e9f0351d076660f6b
digest runs[21] ne_annex knife greedy 752dbadcd52e59462e7770de6e29a95495c3f1eaf3829120aaef91b7b9ee1783
digest runs[22] ne_sump smg-nomed greedy 18ddd07b6369f91f48ec74e9da713d2fc4748d4041c96288fedbd40e4b4bcc05
digest runs[23] ne_sump random0+random1+random2 random 44cdc27bf26187e33d63f03659bf1bd76ebcd209dbaf07ce565cca52d768dc86
digest runs[24] ne_annex smg-5med greedy 46967cccd98aec2eb145d8013d055718ffbb1077f0823dd37084e62f2ec7271f
digest runs[25] ne_annex smg-5med careful 2bc7ee1b7f695b57a8286df07dcec981cb14d5bfd371e810489cacf73f1bde42
digest runs[26] ne_foundry smg-5med greedy 340753d73f4d838d9f6228b8bd74d67856647b27c553a41484da8b765dfe2146
digest runs[27] ne_annex random0+random1+random2 random 817aa639257ab64713aedb82672f3f154897c2a8ffb62e69e4045800971bf56d
digest runs[28] ne_annex pack_baton careful 083355622b4a4cc119e2b1b20db7a20672304f64021dc2ec1e929fe0788c46e7
digest runs[29] ne_annex pack_baton greedy 0d6ee0fc024da43b75ce6da0194b41a34d37dbaee0801dbccd4e0974ae298777
digest runs[30] ne_annex pack_baton finisher 6abdb70008b9a35c24b41305e0c8304cfb364ba38f924e8b53f3a24b7b90aa37
digest runs[31] ne_annex smg-5med careful e2be1ccd4d26eb6da3348c226e542982f58a4dac06af70db3ddf8578b8ccd5b9
digest runs[32] ne_annex smg-5med careful 5c4293f649c9753935c60180697b5285c2984cfd74ab1f75a7e6174207b9681e
digest runs[33] ne_sump random0+random1+random2 random a44d383e1c9716c771a69f1e5c5c151b0b4a12ac24588d2256bce792b7871f17
digest runs[34] ne_sump handmade careful bf20140ff9a63c539e8c29db3dd63ef6c25ddfc25d838df3cad3d8a30acf9cde
digest runs[35] ne_annex random0+random1+random2 random 4a6ee7ea6239ea406baaeeccc1a7ccf504f5051c59095e58e00f05a18af9aa74
digest runs[36] ne_foundry smg-5med greedy 8589f531b993cf3fcf12f0088a8dd2960d04fae4628e17af4ce49673a2aa1901
digest runs[37] ne_annex random0+random1+random2 random 7417995f90e0242d67aa718f471f2bb5a1ab97065fc8ec41f20fa5c598ad17ca
digest runs[38] ne_annex random0+random1+random2 random 79f3ba65fc63d63cea669058ebcaf0832d66826969dfe52da07ba4060342e8cc
```

### Evidence

Under `scratchpad/sprint/it1/` (orchestration scratchpad): `NER-lint.txt`, `NER-run4000.txt`, `NER-run-digest.txt`, `NER-run.txt`, `NER-digest.txt`, `NER-means.txt`, `probe/capped.txt`, `probe/uncapped.txt`, `probe.out`, `run4000.exit`, `digest.exit`. Plan dry run in `plan-dryrun/`. Baseline in `c-proof/base/NER-run.txt` and `c-proof/digest2/NER-digest-base.txt`.

## Impact on Related Projex

| Document | Relationship | Update Made |
|---|---|---|
| 2611142212-intel-cap-plan.md | Source plan | Marked `[PATCHED]`, status Complete, moved to closed/ |
| 2611142200-night-set-pieces-sprint.md | Sprint nav | Untouched (absorb's job) |

## Notes

No deviations from the plan. `.exit` evidence files record exit codes of the sim runs.
