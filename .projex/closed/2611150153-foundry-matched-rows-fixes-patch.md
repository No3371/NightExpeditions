# Patch: Foundry matched rows fixes

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (patch executor)
> **Sprint:** 2611142200-night-set-pieces-sprint.md — iteration 4
> **Parent:** 2611150141-foundry-matched-rows-patch-audit.md
> **Related Projex:** 2611150141-foundry-matched-rows-patch-audit.md | 2611150127-foundry-matched-rows-patch.md | 2611150100-foundry-matched-rows-plan.md | 2611142200-night-set-pieces-sprint.md
> **Directive:** Apply audit findings F1 (reproducible pairing), F2 (noise caveat) and F3 (Foundry regression expects)
> **Source Plan:** Direct (audit fixes)
> **Result:** Success

---

## Summary

The audit accepted the Foundry twins with three Low fixes. All three are in: the pairing is now reproducible from the repo (README rule, the 20 pairs, and `tools/matched.py`), the README no longer reads "all 20" as 20 independent wins, and six Foundry twins carry their Annex `expect` blocks. No play changed: the 2000-run output is byte-identical to the iteration-4 output.

---

## Changes

### F1: reproducible pairing

**Files:** `tools/matched.py` (Created), `README.md` (Modified)
**What Changed:**
- `tools/matched.py` is the pinned comparison script from the plan dry run (sha256 of the shipped file `0ebfe0e7…cb02`: LF to CRLF, and the usage comment now says `python tools/matched.py`; no code change). Its pair list, structural check and gate are unchanged.
- README Testing: the pairing rule (each twin is its Annex row with area, seed and `expect` changed), the 20 `runs[Annex]`/`runs[Foundry]` pairs, what the script checks and exits on, the run command, and Python 3 as the requirement.

**Why:** the numbers in the README could not be regenerated from a clean checkout. The script is in `tools/`, not beside `sim.json`: the pack root holds data the build installs from, and a maintainer tool does not belong there; the build only copies `ExpeditionFramework/*.json`, `Localization/*.csv`, `Textures/Items/*.png` and the dll/manifest, so `tools/` is never installed. The script's pair list names rows by position, which the README says. Source hygiene: no projex ids, plan or sprint words in the file (grepped).

### F2: noise caveat

**File:** `README.md` (Modified), "Foundry against the Annex"
**What Changed:** after "Per pair it knocks out more in all 20, by 0.1 … to 8.6", added that the smallest gaps, about 0.1 to 1 point, are within sampling noise (about 1.5 points per row at 2000 runs), that "all 20" is not 20 independent wins, and that the matched mean is the measure, which held at +3.9 to +4.1 across the committed seeds at 2000 and 4000 runs and the audit's two reseeds.
**Why:** the audit's reseed probe (+3.98, +3.88 committed; +4.08, +4.06 reseeded) supports the range; its smallest pair gaps (+0.1 to +0.9) sit inside single-row noise.

### F3: Foundry regression expects

**File:** `sim.json` (Modified), `runs[46]`, `[47]`, `[49]`, `[51]`, `[52]`, `[56]`
**What Changed:** each gets the `expect` block of its Annex row verbatim (`runs[24]`, `[25]`, `[28]`, `[30]`, `[31]`, `[38]`), in the Annex row's layout. Memory expects stay under `memory.expect`; `runs[52]` has the top-level one. A structural check in the edit script confirmed each twin equals its Annex row except area, seed and `expect`.
**Left out:** `runs[48]`, `[50]`, `[53]`, `[54]`, `[55]`. The audit's probe showed their Annex expectations fail in the Foundry by area design (last area, upper-level turf, empty `word_security` pool), so they stay without. README says so.
**Why:** free guards on ledger, rival, reputation and intel in the Foundry that nothing else there covers.

---

## Verification

**Method:** EfSim from the ExpeditionFramework main checkout at `492d5cc`, `--no-build -c Release` (binary not rebuilt since Nov 14, as in previous runs), one run at a time, on this worktree's pack. Outputs in `<scratch>/sprint/it4/fix/`.

**Result:**
```
lint --strict:            "lint night_expeditions_reborn: 0 error(s), 0 warning(s)" exit 0; cmp vs it4/NER-lint.txt equal
run --runs 2000 --digest --tally: exit 0, "ef-sim night_expeditions_reborn: all checks passed"
                          (packing 6 case(s) 0 failed, loot 2 case(s) 0 failed)
cmp fix/NER-run2000.txt it4/NER-run2000.txt: identical (whole file, so all 57 table rows,
                          57 digest lines, WARN lines and tally are byte-identical)
tools/matched.py sim.json fix/NER-run2000.txt <it3 refs table+digest>  -> cmp vs it4/matched2000.txt equal (exit 0, 42/42 + 42/42, +3.98 PASS)
tools/matched.py sim.json it4/NER-run4000.txt <it3 4000 ref>           -> cmp vs it4/matched4000.txt equal (exit 0, +3.88 PASS)
tools/matched.py sim.json it4/NER-run4000.txt (no refs)                -> exit 0
```
Committed seeds: all six new expects pass at the committed seeds (the run above), so none was dropped.

Expect liveness: on a scratch copy with `runs[46]`'s `ledger_mercy` minimum raised to 99999, `run` exits 1 with `FAIL runs[46]: memory.ledger_mercy should be at least 99999, got 10`, so the added block is evaluated.

**Status:** PASS

**Not checked:** the 4000-run sim was not re-run; the 4000-run script check reuses the iteration-4 `NER-run4000.txt`, which predates the six expects (they do not change play, and the 2000-run output proves it). Liveness was shown for `runs[46]` only, not each of the six. The README prose was not judged beyond reading it back. The EfSim binary is older than EF `492d5cc`; the source change there is game-only and byte-identical parity for NER was reported by the caller, not re-derived here.

---

## Commits

| Commit | Subject |
|---|---|
| `dacdf87` | test(sim): ship the Foundry-against-Annex comparison script |
| `2d6127f` | test(sim): check six Foundry twins with their Annex expectations |
| `505963a` | docs(readme): state the Foundry pairing rule and the noise caveat |

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|---|---|---|
| 2611150141-foundry-matched-rows-patch-audit.md | Parent audit | F1, F2, F3 applied; F4 needed no change |
| 2611150127-foundry-matched-rows-patch.md | Audited patch | none (its closed record stays as written) |
| 2611142200-night-set-pieces-sprint.md | Parent sprint | none by this executor (orchestrator updates) |

---

## Notes

- Optional audit extras not done: Foundry-correct checks for `runs[48]`, `[54]`, `[55]` (e.g. rep_last_area 3, rep_gain_upper at least 1), and the note that the five random-player pairs average about +2.0.
- The audit also noted the balance table has no Foundry handmade line; not extended.
