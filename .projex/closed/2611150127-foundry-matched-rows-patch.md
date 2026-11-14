# Patch: Foundry matched rows

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (patch executor)
> **Sprint:** 2611142200-night-set-pieces-sprint.md — iteration 4
> **Parent:** 2611150100-foundry-matched-rows-plan.md
> **Related Projex:** 2611150100-foundry-matched-rows-plan.md | 2611142200-night-set-pieces-sprint.md | 2611150016-sump-set-pieces-patch.md | 2611150039-sump-set-pieces-audit-fixes-patch.md
> **Directive:** Execute `2611150100-foundry-matched-rows-plan.md` (all steps) in plan-execution mode
> **Source Plan:** 2611150100-foundry-matched-rows-plan.md
> **Result:** Success

---

## Summary

15 Foundry rows appended to `sim.json` (`runs[42..56]`), one twin per Annex row config the Foundry lacked, so all 20 Annex rows have exactly one Foundry partner. README testing section names the rows; new subsection "Foundry against the Annex" states the matched numbers. No play change. Matched Foundry KO minus Annex KO: **+3.98 pp** (2000 runs/row), **+3.88 pp** (4000 runs/row), bar +3.0: PASS at both. All four outputs (2000/4000 sim, both `matched.py` outputs) byte-identical to the planner dry run.

Code commit: `d26a0c3` (`sim.json`, `README.md` only).

---

## Changes

### sim.json

**File:** `sim.json`
**Change Type:** Modified
**What Changed:**
- `runs[41]` gains a trailing comma; 15 Foundry rows appended (`runs[42..56]`), 57 rows total; rows 0-40 byte-identical to `c506bac` (CRLF form), checked with `cmp`.
- File copied from the planner's dry-run pack (`plan-dryrun/pack/sim.json`); `cmp` equal.

**Why:** Foundry twin of each Annex config; only area and seed differ; no `expect`.

### README.md

**File:** `README.md`
**Change Type:** Modified
**What Changed:**
- `## Testing`: seed-range wording (rows seeded 2001-2016 / 2017-2019) + paragraph naming the 15 new rows.
- `## Balance against the original`: new `### Foundry against the Annex` subsection with the 4000-run matched table.
- File copied from the dry-run pack; `cmp` equal.

**Why:** Document the rows and why area means over unequal row mixes mislead.

---

## Pairing

| Annex row | Config (Annex seed) | Foundry partner | Status | Why it means the same in the Foundry |
|---|---|---|---|---|
| `runs[1]` | random, random kit (1029) | `runs[2]` (1091) | exists | plain |
| `runs[5]` | handmade, careful (1030) | `runs[42]` (1092) | **added** | plain |
| `runs[6]` | smg-5med, careful (1030) | `runs[8]` (1092) | exists | plain |
| `runs[7]` | shotgun, careful (1030) | `runs[9]` (1092) | exists | plain |
| `runs[11]` | knife, careful (1030) | `runs[43]` (1092) | **added** | plain |
| `runs[15]` | handmade, greedy (1029) | `runs[44]` (1091) | **added** | plain |
| `runs[16]` | smg-5med, greedy (1029) | `runs[18]` (1091) | exists | plain |
| `runs[17]` | shotgun, greedy (1029) | `runs[19]` (1091) | exists | plain |
| `runs[21]` | knife, greedy (1029) | `runs[45]` (1091) | **added** | plain |
| `runs[24]` | smg-5med greedy, memory.start ledger 10/30/120/10, no carry (2002) | `runs[46]` (2020) | **added** | `memory.ledger_*` is pack-wide (`kit.json` run_end adds, `rules.json` boss lines read); text only |
| `runs[25]` | smg-5med careful, carry (2003) | `runs[47]` (2021) | **added** | rival: both areas have `rival_turf: 1` (`areas.json` vars); Kade's 25% room-fight chance (`rules.json` `room_fight`) applies in both. Foundry's `runs[26]` is greedy with a rival start, so not this config |
| `runs[27]` | random, carry (2005) | `runs[48]` (2022) | **added** | carry = rival memory + rep settle, both pack-wide; rep settle runs at run_end (`rules.json` `rep_settle` comment) |
| `runs[28]` | pack_baton careful, start rival met1/spared1/last2, carry (2006) | `runs[49]` (2023) | **added** | rival turf in both; same start |
| `runs[29]` | pack_baton greedy, carry (2007) | `runs[50]` (2024) | **added** | as `runs[27]` |
| `runs[30]` | pack_baton finisher, carry (2008) | `runs[51]` (2025) | **added** | as `runs[27]` |
| `runs[31]` | smg-5med careful, intel, security 80 / black 80 (2009) | `runs[52]` (2026) | **added** | reputation is city-wide; Foundry reads it in the same events (patrol, peddler, enforcer bribe in `events.json`); `word_black` → `peddler` in both areas |
| `runs[32]` | smg-5med careful, intel, security −80 / black −80 (2010) | `runs[53]` (2027) | **added** | same inputs; **difference by design:** the Annex's `word_security` pool is `["patrol"]`, the Foundry's is `[]`, so at −80 the Annex can get a scheduled hunting patrol the Foundry cannot. Kept: it is how each area answers the same player state, not a different set-up |
| `runs[35]` | random, `days`, day 6, carry (2013) | `runs[54]` (2028) | **added** | `days` is area-neutral (Foundry `runs[36]` already uses it); turf differs (Annex security, Foundry upper), which is area design |
| `runs[37]` | random, day 14, start rep_week 0 / rep_gain_upper 150, carry (2015) | `runs[55]` (2029) | **added** | `game.day` read only in `kit.json` run_end week roll; start values feed post-play settle only |
| `runs[38]` | random, start rep_gain_lower 150 / security 150, carry (2016) | `runs[56]` (2030) | **added** | as `runs[37]` |

**Excluded Annex rows: none.** Checked candidates: rival turf (both areas have it), rep/memory set-ups (pack-wide memory keys; settle is post-play), pinned events (only Sump rows pin, via `ne_sim_set_piece`), `days`/`intel` rows (flags are area-neutral; `runs[32]`'s card difference is the area's own design, noted above).

---

## Verification

**Method:** lint, 2000- and 4000-run EfSim (`--no-build`, EF `main` checkout, one run at a time), `matched.py` (pinned, sha256 `93e4894c613456f423ee180af43596990814a7839d72c6b101bd9618551e7314`), `cmp`/`sha256sum` against the dry run.

**Gate lines:**

```text
lint night_expeditions_reborn: 0 error(s), 0 warning(s)
lint exit 0 | run2000 exit 0 | run4000 exit 0 | matched2000 exit 0 | matched4000 exit 0
all checks passed: 1 in NER-run2000.txt, 1 in NER-run4000.txt
existing table rows identical: 42/42 (2000) | existing digest lines identical: 42/42 | existing table rows identical: 42/42 (4000)
gate: matched Foundry KO - Annex KO = +3.98 pp, bar +3.0: PASS   (2000 runs)
gate: matched Foundry KO - Annex KO = +3.88 pp, bar +3.0: PASS   (4000 runs)
WARN lines identical to it3/fix (warn-same)
sim.json, README.md: cmp equal to planned files
code commit file list: README.md, sim.json
```

**Byte identity to dry run (cmp identical; sha256):**

```text
1e5e8ba9f3f3dc882fc85e28a47139629e571ac41b727a51e5450e0d5179539d  NER-run2000.txt
23f32e43b6649b7f3cc7ed74c33d5364d431f567a2ee5d0fe9065749f47c187d  NER-run4000.txt
4b8b72acc430d53269a6bb0ea492b99335bdf3491dd231f6d6ed7b12724e429f  matched2000.txt
4859924cf1bbd4f2fbd856d765e14e52467e7e2faac1c3ed1873c9bcfaa244b7  matched4000.txt
```

### matched2000.txt (verbatim)

```text
existing table rows identical: 42/42
existing digest lines identical: 42/42

matched pairs: 20, excluded Annex rows: 0, runs per row: 2000
annex    foundry  config                                                A clr   A KO  F clr   F KO   d clr   d KO
runs[1]  runs[2]  random0+random1+random2 random                         10.0   76.1    6.8   78.6    -3.2   +2.5
runs[5]  runs[42] handmade careful                                        4.6   18.2    4.0   28.8    -0.6  +10.6
runs[6]  runs[8]  smg-5med careful                                       38.9   14.9   34.3   17.9    -4.6   +3.0
runs[7]  runs[9]  shotgun careful                                        46.3   13.8   41.1   16.7    -5.2   +2.9
runs[11] runs[43] knife careful                                           5.1   11.1    4.3   18.6    -0.8   +7.5
runs[15] runs[44] handmade greedy                                         6.3   47.1    5.6   49.8    -0.7   +2.7
runs[16] runs[18] smg-5med greedy                                        53.4   31.0   46.4   37.3    -7.0   +6.3
runs[17] runs[19] shotgun greedy                                         61.5   25.3   54.0   31.2    -7.5   +5.9
runs[21] runs[45] knife greedy                                            7.6   50.1    6.6   54.8    -1.0   +4.7
runs[24] runs[46] smg-5med greedy [memory]                               52.9   30.8   47.0   35.6    -5.9   +4.8
runs[25] runs[47] smg-5med careful [memory]                              37.2   15.0   32.2   19.7    -5.0   +4.7
runs[27] runs[48] random0+random1+random2 random [memory]                 9.4   76.8    7.8   79.0    -1.6   +2.2
runs[28] runs[49] pack_baton careful [memory]                             5.9   13.0    4.8   16.5    -1.1   +3.5
runs[29] runs[50] pack_baton greedy [memory]                             11.6   49.3    9.3   51.2    -2.3   +1.9
runs[30] runs[51] pack_baton finisher [memory]                           10.3   51.2    9.6   52.8    -0.7   +1.6
runs[31] runs[52] smg-5med careful [intel,game]                          41.5   14.3   35.5   18.7    -6.0   +4.4
runs[32] runs[53] smg-5med careful [intel,game]                          43.2   15.6   37.1   19.3    -6.1   +3.7
runs[35] runs[54] random0+random1+random2 random [memory,days,game]       9.0   74.8    7.6   78.6    -1.4   +3.8
runs[37] runs[55] random0+random1+random2 random [memory,game]            8.4   76.2    8.3   76.4    -0.1   +0.2
runs[38] runs[56] random0+random1+random2 random [memory]                 8.6   75.9    7.2   78.5    -1.4   +2.6

matched set (20 pairs): Annex cleared 23.58 KO 39.02 | Foundry cleared 20.48 KO 43.00 | gap cleared -3.11 KO +3.98
plain configs (information) (9 pairs): Annex cleared 25.97 KO 31.96 | Foundry cleared 22.57 KO 37.08 | gap cleared -3.40 KO +5.12
gate: matched Foundry KO - Annex KO = +3.98 pp, bar +3.0: PASS

tally of appended Foundry rows (information): fights kills found_items credits_found
runs[42] handmade careful                                        1.98     1.66        5.37         70.42
runs[43] knife careful                                           1.13     0.21        2.88         13.66
runs[44] handmade greedy                                         2.33     1.80        5.91         86.65
runs[45] knife greedy                                            1.28     0.41        3.59         20.46
runs[46] smg-5med greedy [memory]                                3.22     3.47       10.06        555.29
runs[47] smg-5med careful [memory]                               2.85     3.15        9.15        398.41
runs[48] random0+random1+random2 random [memory]                 2.12     0.24        1.67         20.69
runs[49] pack_baton careful [memory]                             1.27     0.23        3.44         18.48
runs[50] pack_baton greedy [memory]                              1.48     0.46        4.23         47.60
runs[51] pack_baton finisher [memory]                            1.48     0.68        4.37         47.00
runs[52] smg-5med careful [intel,game]                           2.85     3.46        8.86        429.68
runs[53] smg-5med careful [intel,game]                           2.73     3.15        8.95        454.24
runs[54] random0+random1+random2 random [memory,days,game]       2.12     0.22        1.67         23.38
runs[55] random0+random1+random2 random [memory,game]            2.10     0.24        1.68         24.37
runs[56] random0+random1+random2 random [memory]                 2.21     0.24        1.68         20.75
```

### matched4000.txt (verbatim)

```text
existing table rows identical: 42/42

matched pairs: 20, excluded Annex rows: 0, runs per row: 4000
annex    foundry  config                                                A clr   A KO  F clr   F KO   d clr   d KO
runs[1]  runs[2]  random0+random1+random2 random                          8.6   76.0    7.1   78.5    -1.5   +2.5
runs[5]  runs[42] handmade careful                                        4.0   18.9    3.8   27.5    -0.2   +8.6
runs[6]  runs[8]  smg-5med careful                                       39.4   14.5   33.9   18.8    -5.5   +4.3
runs[7]  runs[9]  shotgun careful                                        46.7   14.4   39.0   17.1    -7.7   +2.7
runs[11] runs[43] knife careful                                           4.7   11.4    4.4   17.5    -0.3   +6.1
runs[15] runs[44] handmade greedy                                         5.5   46.4    5.4   50.2    -0.1   +3.8
runs[16] runs[18] smg-5med greedy                                        52.7   31.2   45.1   37.2    -7.6   +6.0
runs[17] runs[19] shotgun greedy                                         60.8   25.4   54.3   30.9    -6.5   +5.5
runs[21] runs[45] knife greedy                                            7.5   49.9    6.0   55.2    -1.5   +5.3
runs[24] runs[46] smg-5med greedy [memory]                               53.4   30.1   47.6   34.5    -5.8   +4.4
runs[25] runs[47] smg-5med careful [memory]                              37.6   14.2   32.0   19.3    -5.6   +5.1
runs[27] runs[48] random0+random1+random2 random [memory]                 9.1   76.3    7.8   78.5    -1.3   +2.2
runs[28] runs[49] pack_baton careful [memory]                             6.1   13.0    5.0   17.2    -1.1   +4.2
runs[29] runs[50] pack_baton greedy [memory]                             11.2   50.1    8.8   52.1    -2.4   +2.0
runs[30] runs[51] pack_baton finisher [memory]                           10.7   51.0    9.3   53.0    -1.4   +2.0
runs[31] runs[52] smg-5med careful [intel,game]                          41.8   14.3   36.1   18.0    -5.7   +3.7
runs[32] runs[53] smg-5med careful [intel,game]                          43.7   15.0   37.9   19.1    -5.8   +4.1
runs[35] runs[54] random0+random1+random2 random [memory,days,game]       8.7   76.3    7.1   79.5    -1.6   +3.2
runs[37] runs[55] random0+random1+random2 random [memory,game]            7.8   77.1    8.3   77.2    +0.5   +0.1
runs[38] runs[56] random0+random1+random2 random [memory]                 8.4   75.9    7.6   77.8    -0.8   +1.9

matched set (20 pairs): Annex cleared 23.42 KO 39.07 | Foundry cleared 20.33 KO 42.95 | gap cleared -3.09 KO +3.88
plain configs (information) (9 pairs): Annex cleared 25.54 KO 32.01 | Foundry cleared 22.11 KO 36.99 | gap cleared -3.43 KO +4.98
gate: matched Foundry KO - Annex KO = +3.88 pp, bar +3.0: PASS

tally of appended Foundry rows (information): fights kills found_items credits_found
runs[42] handmade careful                                        1.99     1.69        5.39         69.36
runs[43] knife careful                                           1.14     0.22        2.97         14.26
runs[44] handmade greedy                                         2.32     1.80        5.88         84.02
runs[45] knife greedy                                            1.29     0.42        3.56         19.62
runs[46] smg-5med greedy [memory]                                3.22     3.48       10.10        553.98
runs[47] smg-5med careful [memory]                               2.86     3.16        9.15        399.32
runs[48] random0+random1+random2 random [memory]                 2.13     0.24        1.68         21.15
runs[49] pack_baton careful [memory]                             1.26     0.24        3.43         19.11
runs[50] pack_baton greedy [memory]                              1.47     0.43        4.20         43.93
runs[51] pack_baton finisher [memory]                            1.47     0.67        4.28         49.43
runs[52] smg-5med careful [intel,game]                           2.83     3.44        8.93        432.75
runs[53] smg-5med careful [intel,game]                           2.73     3.14        8.95        457.87
runs[54] random0+random1+random2 random [memory,days,game]       2.16     0.23        1.65         22.53
runs[55] random0+random1+random2 random [memory,game]            2.13     0.24        1.67         24.81
runs[56] random0+random1+random2 random [memory]                 2.17     0.24        1.67         22.96
```

### New rows tally, 2000 runs (information; copied from the plan's dry run, whose `NER-run2000.txt` is byte-identical to this run's)

Tally of new rows, 2000 runs (fights / kills / found_items / credits_found, information): `42` 1.98/1.66/5.37/70.42 · `43` 1.13/0.21/2.88/13.66 · `44` 2.33/1.80/5.91/86.65 · `45` 1.28/0.41/3.59/20.46 · `46` 3.22/3.47/10.06/555.29 · `47` 2.85/3.15/9.15/398.41 · `48` 2.12/0.24/1.67/20.69 · `49` 1.27/0.23/3.44/18.48 · `50` 1.48/0.46/4.23/47.60 · `51` 1.48/0.68/4.37/47.00 · `52` 2.85/3.46/8.86/429.68 · `53` 2.73/3.15/8.95/454.24 · `54` 2.12/0.22/1.67/23.38 · `55` 2.10/0.24/1.68/24.37 · `56` 2.21/0.24/1.68/20.75.

**Status:** PASS

**Not checked:** judgment checks (README prose reads right in context; pairing rationale is a design reading) were not independently re-judged beyond equality with the planned text. EF HEAD at run time was `fde196b`, not `a985df6`/`171564b`; `git diff --stat a985df6 fde196b` lists only `.projex/` files, so EfSim sources are unchanged (binary not rebuilt; byte-identical outputs are the guard).

Evidence: `<scratch>/sprint/it4/` (`NER-lint.txt`, `NER-run2000.txt`, `NER-run4000.txt`, `matched2000.txt`, `matched4000.txt`, `msg1.txt`).

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|---|---|---|
| 2611150100-foundry-matched-rows-plan.md | Source plan | Marked `[PATCHED]`, status Complete, moved to `.projex/closed/` |
| 2611142200-night-set-pieces-sprint.md | Parent sprint | none by this executor (orchestrator updates) |

---

## Notes

- Margin over the bar is ~0.9 pp (see plan § Risks); `runs[32]`/`runs[53]` differ by design (Annex has a `word_security` patrol card the Foundry lacks).
- Sim outputs do not contain the pack path, so worktree runs were byte-comparable to the scratch-copy dry run (assumption confirmed).
