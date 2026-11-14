# Audit: Foundry matched rows patch

> **Status:** Complete (Accept with fixes)
> **Author:** Claude Sonnet 5.5 (auditor)
> **Sprint:** 2611142200-night-set-pieces-sprint.md — iteration 4
> **Parent:** 2611150127-foundry-matched-rows-patch.md
> **Related Projex:** 2611150127-foundry-matched-rows-patch.md | 2611150100-foundry-matched-rows-plan.md | 2611142200-night-set-pieces-sprint.md

---

> **Audit Date:** 2026-11-15 | **Auditor:** Claude Sonnet 5.5 | **Work Period:** 2026-11-15
> **Subject:** commits `d26a0c3` (`sim.json`, `README.md`) and `be469ec` (patch doc), branch tip `be469ec` | **Related:** plan above; human decision "Fix the measurement"

## Audit Summary

**Claim:** 15 Foundry twins appended to `sim.json` (`runs[42..56]`) so all 20 Annex rows have a Foundry partner differing only in area, seed, `expect`; no play change; matched Foundry KO − Annex KO ≥ +3.0 pp (claimed +3.98 at 2000 runs, +3.88 at 4000).

**Verdict:** Verified (Accept with fixes — all fixes are Low/Minor; none blocks the iteration).

**Assessment:** Completeness: High | Correctness: High | Quality: High | Value: High

**Top Issues:**
1. Matched comparison is not reproducible from the repo: `matched.py` (pair list, gate) lives only in scratch; README gives the numbers, not the pairing.
2. Per-pair "more in all 20" is true but the smallest gaps (+0.1 to +0.9) are inside sampling noise; README wording invites over-reading.
3. Dropped `expect` blocks: 6 of the 11 Annex expectations hold unchanged in the Foundry (free regression guards); 5 fail by area design.

---

## Claims vs Evidence

| Claim | Evidence | Status | Notes |
|---|---|---|---|
| lint 0 errors 0 warnings | own `lint --strict` → `audit/lint.txt` | ✓ | exit 0 |
| 2000-run sim clean, outputs byte-identical to dry run | own run `audit/run2000.txt`; `cmp` vs executor `NER-run2000.txt` equal; sha256 `1e5e8ba9…539d` matches patch doc | ✓ | "all checks passed", packing 6/0, loot 2/0 |
| 42 old table rows unchanged | `diff` of `ne_` rows vs `it3/fix/NER-run.txt` | ✓ | 42/42 |
| 42 old digest lines unchanged | `diff` vs `it3/fix/NER-digest.txt` | ✓ | 42/42; new run has 57 digest lines |
| WARN lines same as it3 | `diff` of WARN lines | ✓ | 20 lines, identical |
| +3.98 pp at 2000 | `matched.py` (sha256 `93e4894c…7314`) on my output with refs → `audit/matched2000.txt`; `cmp` vs executor's equal | ✓ | Annex KO 39.02, Foundry 43.00 |
| +3.88 pp at 4000 | `matched.py` on executor `NER-run4000.txt` with `it3/fix/NER-run4000.txt` refs → `audit/matched4000.txt`; `cmp` equal | ✓ (recomputed, sim not re-run) | I did not re-run the 4000-run sim |
| 15 rows differ from Annex twins only in area/seed/`expect` | `audit/pairs.py`: all 20 pairs, recursive compare with `expect` stripped | ✓ | DIFF list empty for all 20 |
| rows 0–40 unchanged, only `runs[41]` trailing comma | `git diff 454ed39..d26a0c3 -- sim.json`: 1 removed line (`runs[41]`), 1 changed-comma, 15 added | ✓ | `git diff --check` clean; CRLF consistent (317/317 lines) |
| Only `sim.json`, `README.md` touched; no play change | `git diff --name-only 454ed39 d26a0c3` | ✓ | no `ExpeditionFramework/*.json` change |
| README matched table, "20 Annex rows, 5 random, 7 weak (11–51%)", Foundry 7 rows / 36.4%, Annex 39.1% | recomputed from run outputs | ✓ | 4000: Foundry pre-twin mean 36.37, Annex 39.07; 5 random; weak KO 11.4–51.0 |
| README "0.1 (day-14 random) to 8.6 (handmade careful)" | `matched4000.txt` | ✓ | |
| Seed-range renaming (2001–2016 memory rows, 2017–2019 Sump set pieces) | seeds list of `sim.json` | ✓ | runs[23..38] = 2001..2016; runs[39..41] = 2017..2019 |
| "Last 15 rows … one twin of each Annex row seeded 2002 to 2016" | seeds | ✓ | 11 seeded twins + 4 plain (handmade/knife × 2) |
| Trailers/commit form | `git log` | ✓ | `d26a0c3` typed `test(sim):`, `Projex:` trailer present, body present; `be469ec` doc-only |

---

## Pairing validity

All 20 pairs verified structurally (above). Per row:

- Plain rows (1↔2, 5↔42, 6↔8, 7↔9, 11↔43, 15↔44, 16↔18, 17↔19, 21↔45): seeds Annex 1029/1030 vs Foundry 1091/1092, same kit/bot/runs; no `expect` anywhere. Sound.
- Memory rows (24↔46, 25↔47, 27–30↔48–51): Annex `memory.expect` dropped; start/carry identical. Rival turf exists in both areas (`areas.json` vars `rival_turf: 1` at `ne_annex` and `ne_foundry`). Sound.
- Intel/game rows (31↔52, 32↔53): Annex top-level `expect` dropped.
- `days`/rep rows (35↔54, 37↔55, 38↔56): both `expect` levels dropped.

**Dropped `expect` blocks.** The Annex rows keep every one of theirs, so no test the Annex had was lost; the question is whether a Foundry copy would be meaningful. Probe (scratch pack, all seeds +10000, each Annex expectation copied onto its twin): 5 twins fail (6 checks), all area design:

| Twin | Copied check | Result in Foundry |
|---|---|---|
| `runs[46]` (ledger start) | ledger mins | pass |
| `runs[47]` (rival carry) | rival_met/fled/beaten/won/last/soft | pass |
| `runs[49]` | rival_beaten ≥1, rival_soft 1 | pass |
| `runs[51]` | rep_gain_security ≤200 | pass |
| `runs[52]` | intel word checks | pass |
| `runs[56]` | rep_week 0, gain_lower/security 150–200 | pass |
| `runs[48]` | rep_last_area 2; rep_gain_upper 0 | FAIL: got 3; got 200 (Foundry turf is upper) |
| `runs[50]` | rep_gain_security ≥1 | FAIL: got 0 |
| `runs[53]` | intel.word_security ≥1 | FAIL: got 0 (Foundry `word_security` pool is `[]`) |
| `runs[54]` | rep_exact.upper_level 0 | FAIL: got 3219 |
| `runs[55]` | rep_gain_upper 0 | FAIL: got 200 |

Reading: omitting `expect` was right for a measurement patch, because the five failing checks are Annex-turf assertions and a blanket copy would have broken `run`. The six passing ones are free regression guards for Foundry (ledger, rival, rep, intel) that nothing else in the Foundry covers (only `runs[26]` rival and `runs[36]` upper rep exist). Fix is optional (F3 below). Evidence is one seed set only.

**-80 security patrol asymmetry (32↔53).** Source: `areas.json` `word_security` pool is `["patrol"]` at `ne_annex`, `[]` at `ne_foundry` (and Sump); the card is `"when": "game.rep.security <= -50"`, chance 50, scheduled by `kit.json` when `intel(word_security) > 0`. So at −80 the Annex can schedule a hunting patrol the Foundry cannot. Keeping it is sound: (a) it is area content, the same player state answered by each area; (b) it handicaps the Foundry's gap (extra Annex pressure), so it works against the gate, not for it; (c) it is not material: pair 32↔53 gap is +3.7 (2000) / +4.1 (4000) against the set mean +3.98 / +3.88; removing the pair leaves the mean at ~3.99 (2000). Comparing 32 with 31 (same set-up at +80): KO rises +1.3/+0.7 in the Annex and +0.6/+1.1 in the Foundry, so the patrol shows no visible differential. The patch doc names the asymmetry; that is adequate.

**Foundry-only `runs[26]`, `runs[36]`.** Both belong outside the set. `runs[26]`: smg greedy, rival start met1/spared1/last2 + carry; no Annex row has that config (Annex `runs[28]` is pack_baton careful with that start). `runs[36]`: smg greedy `days` with no `game` day; Annex `runs[35]` is random + day 6 (twin is `runs[54]`). Pairing them would need new Annex rows, contrary to "no row without a partner"; excluding them is correct and does not bias the gate in either direction (they are Foundry rows with no counterpart).

---

## Statistical honesty

Margin over the bar ~0.9 pp. Probe (scratch, never touched the pack): all 57 rows reseeded by +10000 and +20000 at 2000 runs (Annex rows reseeded too, so the whole matched set varies):

| Seed set | Runs/row | matched KO gap | min pair gap | negative pairs |
|---|---|---|---|---|
| committed | 2000 | +3.98 | +0.2 | 0 |
| committed | 4000 | +3.88 | +0.1 | 0 |
| +10000 | 2000 | +4.08 | +0.7 | 0 |
| +20000 | 2000 | +4.06 | +0.9 | 0 |

Spread across four draws: 3.88–4.08 (0.20 pp). Committed seeds are not a lucky draw (they are the two lowest of the four). Leave-out sensitivity on the committed 4000 table: dropping the largest gap (+8.6) gives 3.63; dropping the top three (8.6, 6.1, 6.0) gives 3.35; still above the bar.

"Every pair favours the Foundry": true at 2000 (min +0.2) and 4000 (min +0.1), and in both probes. But single-row sampling error is ~1.5 pp at 2000 runs (two proportions near 40%), so the sign of the smallest gaps (day-14 random row +0.1/+0.2, `runs[1]↔2`) is not itself evidence; it holds for the set because gaps are large elsewhere. Also the gap is not uniform: the five random-player pairs average about +2.0 (4000), below the bar taken alone; the gate passes on the Annex's own mix (7 weak-kit, 8 SMG/shotgun rows gaps +3 to +6). "Matched" is conditional on the Annex mix, which is what the human decision asked for.

Not done: no 4000-run re-run of my own; no probe with Foundry seeds only. Single-seed-set probes are two, not a sampling distribution.

---

## Documentation Audit

README new subsection and Testing edits: accurate against recomputed numbers (above). Seed-range renaming correct. Minor: (a) README states 4000-run figures and the command default, but not how the pairing is formed, so the table cannot be regenerated from the repo; (b) "Per pair it knocks out more in all 20" lacks a noise qualifier; (c) the Foundry handmade/knife rows now exist but the balance table above still has no Foundry handmade line (not wrong, just not extended).

## Source Hygiene

**Scope:** Diff only (`454ed39..d26a0c3`, `.projex` excluded). Files: `sim.json` (JSON, no comments possible), `README.md` (prose, out of scope).

| Rule | Location (symbol) | Quote | Severity |
|---|---|---|---|
| n/a | none | none | none |

**Rule 6 gaps:** none (no source comments added; the by-design asymmetry is promoted to the patch doc only, see below).
**Rule 6 vacuity:** none.
**Rationale promotion:** README "Foundry against the Annex" promotes why area means over unequal mixes mislead. The `runs[32]`/`runs[53]` patrol asymmetry and the rep/rival "same meaning in both areas" reasoning exist only in the patch doc; low risk since no code depends on it, and `sim.json` cannot carry comments. Informational.
**Commit composition** (informational): 2 landed commits checked — typed subject where required 1/1 (`test(sim):`) | type matches diff 1/1 | `Projex:` trailer 1/1 on the one non-`.projex` commit. **Violations:** None.
**Trailer survival on master:** 7 of the 28 commits on `master` (all it has) carry a `Projex:` trailer — channel alive.

---

## Gap Analysis

**Promised but not delivered:** none.
**Undocumented issues:** F1–F4 below.
**Unhandled edge cases:** none found; `runs[41]` comma handled; JSON parses; lint clean.

---

## Findings

### Critical
- none

### Significant
- none

### Minor (fix-forward; none blocks accept)
- **F1 Reproducibility** (Low): `matched.py` (pair list, `SAME_EXCEPT`, gate) is scratch-only, pinned by sha256 in the patch doc. README numbers cannot be regenerated from a clean checkout. → Add one README sentence stating the rule (each Annex row's twin has the same kit, bot, runs, memory start/carry, `days`, `intel`, `game`) and either list the 20 `runs[a]`/`runs[f]` pairs or ship the script beside `sim.json`.
- **F2 README wording** (Low): "knocks out more in all 20" reads as 20 independent wins. → Append "(the smallest gaps, 0.1 to 1, are within sampling noise)". Optionally also note the random-player rows gap ~2.
- **F3 Optional Foundry `expect`s** (Low): copy the Annex `expect` onto `runs[46]`, `[47]`, `[49]`, `[51]`, `[52]`, `[56]` (verified passing at +10000 seeds in the probe; re-verify at committed seeds before landing since the rows' exit status changes). Add Foundry-correct checks for `runs[48]`/`[54]`/`[55]` (rep_last_area 3, rep_gain_upper ≥1) only if wanted; `runs[36]` already covers Foundry upper rep.
- **F4 Patch doc** (Info): patch claims "all outputs byte-identical to the dry run"; confirmed. Its "Not checked" line is honest. No change needed.

### Positive
- Byte-identical outputs across planner, executor and auditor; old rows/digests untouched.
- Pairing is mechanically enforced (`matched.py` dies on structural mismatch), and I re-derived it independently.
- Margin survives reseeding of the whole matched set and leave-out of the top gaps.
- Patch doc states its one by-design asymmetry and its own unchecked items.

---

## Recommendations

**Immediate:** apply F1 and F2 (README, a one-commit patch). **Future:** F3 if Foundry regression coverage is wanted. **Process:** when a gate script decides a README claim, ship it or quote its pairing rule in the shipped doc.

---

## Final Verdict

**Status:** Accept with Conditions

**Overall Assessment:** Completeness High | Correctness High | Quality High | Value High

**Conditions:**
- [ ] F1: README states the pairing rule or the pair list (reproducibility)
- [ ] F2: README qualifies per-pair "all 20" with the noise caveat

**Sign-off:** Yes — gates reproduced exactly (lint 0/0 strict, +3.98 pp at 2000 runs, +3.88 at 4000 recomputed, bar +3.0), pairs structurally identical, margin robust across four seed draws (3.88 to 4.08).

**Not checked:** a 4000-run sim re-run (recomputed from executor output only); EfSim ran against EF `main` HEAD `fde196b` without rebuilding, same as the executor; in-game behaviour (only sim); correctness of the Annex/Foundry area design itself.

Evidence: scratch `sprint/it4/audit/` (`lint.txt`, `run2000.txt`, `matched2000.txt`, `matched4000.txt`, `pairs.txt`, `p10000.txt`/`m10000.txt`, `p20000.txt`/`m20000.txt`, `probe10000/`, `probe20000/`).
