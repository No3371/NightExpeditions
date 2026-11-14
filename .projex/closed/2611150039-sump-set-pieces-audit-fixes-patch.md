# Patch: Sump set pieces audit fixes

> **Status:** Complete
> **Sprint:** 2611142200-night-set-pieces-sprint.md — iteration 3
> **Author:** Claude Sonnet 5.5 (patch executor)
> **Parent:** 2611150028-sump-set-pieces-audit.md
> **Directive:** Apply the audit's findings 1-7 (verdict Accept with fixes) to the Sump set pieces
> **Source Plan:** Direct (audit findings)
> **Related Projex:** 2611150016-sump-set-pieces-patch.md | 2611142358-sump-set-pieces-plan.md | 2611142022-night-set-pieces-proposal.md
> **Result:** Success

---

## Summary

Seven audit findings applied in one code commit (`85bc2e4`, EF `6f6b6b0`, `--no-build`, one sim at a time). The dry ledge on the last floor before the boss is now a plain rest. The fix moves no RNG and no table or tally number: the 2000-run table, the tally and the 4000-run table are byte-identical to the pre-fix iteration-3 output; only 13 of 15 Sump digest lines changed (the leftover `run.next_mod` is gone from the final state). All bands pass. Annex and Foundry rows and digest lines are identical. Deferred as told: the shared forecast-gate effect (the later slices).

## Changes

### `ExpeditionFramework/areas.json` (findings 1, 5)

- `sump_ledge`: the echo `say` and the `run.next_mod` set sit in `{ "if": { "when": "run.depth < run.floors", ... } }`. On the last floor (depth 4 of 4) the ledge stays the alarm cut and one search. Comment says why: the boss room never rolls the table.
- `sump_warren` comment: why it calls `muster`/`engage` instead of `room_fight`/`meet_fight` (no Kade turf roll, no comeback fight; safe only because the Sump has no `rival_turf`; the Annex and Foundry set pieces must go through them, not copy it), and that there is no `enemy_turn` after the `engage`, so the player acts first.

### `ExpeditionFramework/rules.json` (finding 7)

- `room_table`: the `cond` inside the roll re-indented two spaces (whitespace only; digest-neutral). The comment no longer says the last room in between leaves `run.next_mod` set; only a forecast room does.

### `Localization/zh.csv` (finding 7)

- `ne_sump_ledge_echo`: `前面那一段里等着的东西已经听到你来了` → `前面等着的东西已经听见你来了`. Same key, one line; CRLF and no BOM kept.

### `README.md` (findings 2, 3, 6)

- `## Set pieces`: the ledge is a plain rest on the last floor; with map cards in play a little less than one night in three gets a set piece.
- `## Testing`: `run_end` writes `memory.ne_sim_set_piece` as 0, so a save carries one extra number under the pack's memory.
- `## Balance against the original`, Sump rows from the 4000-run table, rounded to 0.5 (careful KO, careful clear, pushing KO, pushing clear):

| Row | README before | 4000-run table | README now |
|---|---|---|---|
| Sump, SMG | 2, 92.5, 2.5, 97 | 1.5, 92.4, 1.9, 97.3 | 1.5, 92.5, 2, 97.5 |
| Sump, handmade | 6.5, 42.5, 20, 63.5 | 7.3, 41.9, 22.8, 61.9 | 7.5, 42, 23, 62 |

- Verdict line: "somewhat easier than the original" → handmade "clears more often than the original (42 and 62 against 36 and 58), with about the same knock-outs" (original handmade: 9 | 36 | 23 | 58). Annex and Foundry rows untouched (their 4000-run values equal the iteration-1 table).

## Verification

Commands from the closed plan's Step 2 (lint, run with digest and tally, `bands.py` from a copy, `--runs 4000`); outputs in `sprint/it3/fix/` of the scratch folder.

- `lint --strict`: `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`, exit 0, `cmp`-identical to the iteration-3 lint.
- `run --digest --tally`: exit 0, `all checks passed` x1; 66 table lines, 42 digest lines.
- `bands.py` against iteration 1 and 2: `RESULT: PASS`, exit 0; `annex/foundry table rows identical: True`, `digest lines identical: True (27 lines)`; its output is `diff`-identical to the pre-fix `NER-bands.txt`.
- Annex and Foundry digest lines: `diff` of the non-`ne_sump` lines against the iteration-3 digest is empty. Table (`NER-run.txt`) and tally (`NER-tally.txt`) are `cmp`-identical to iteration 3.
- `--runs 4000`: exit 0, `cmp`-identical to the pre-fix `NER-run4000.txt`.
- Fix actually reached: 13 of 15 Sump digest lines differ from iteration 3; the 2 that do not are `runs[40]` and `runs[41]`, the pinned rising-water and warren rows, which never play a ledge. Consistent with a ledge on floor 4 no longer leaving `run.next_mod` set (it is a run variable in the digest). Not probed separately: no row asserts the echo line's absence on floor 4.

### Sign-off table (Sump, band deltas against iteration 1; same as before the fix)

| Row | Cleared | KO | Band |
|---|---|---|---|
| `runs[0]` random | 20.9 → 20.2 (-0.7) | 64.7 → 64.6 (-0.1) | ok |
| `runs[3]` handmade careful | 42.4 → 41.7 (-0.7) | 5.8 → 6.7 (+0.9) | ok |
| `runs[4]` smg careful | 92.0 → 92.6 (+0.6) | 1.7 → 1.6 (-0.1) | ok |
| `runs[10]` knife careful | 11.2 → 12.4 (+1.2) | 11.4 → 11.7 (+0.3) | ok |
| `runs[12]` smg-nomed careful | 90.8 → 89.9 (-0.9) | 2.0 → 2.2 (+0.2) | ok |
| `runs[13]` handmade greedy | 64.9 → 61.1 (-3.8) | 19.9 → 22.4 (+2.5) | flag 3-5, see below |
| `runs[14]` smg greedy | 97.2 → 97.6 (+0.4) | 2.1 → 1.8 (-0.3) | ok |
| `runs[20]` knife greedy | 24.4 → 24.7 (+0.3) | 44.9 → 44.9 (0.0) | ok |
| `runs[22]` smg-nomed greedy | 94.7 → 94.4 (-0.3) | 2.9 → 2.9 (0.0) | ok |
| `runs[23]` random | 21.1 → 22.1 (+1.0) | 64.5 → 63.9 (-0.6) | ok |
| `runs[33]` random | 23.0 → 22.0 (-1.0) | 63.9 → 64.2 (+0.3) | ok |
| `runs[34]` handmade careful | 47.5 → 46.9 (-0.6) | 7.9 → 7.6 (-0.3) | ok |

- Area mean: cleared 52.51 → 52.13 (-0.38), KO 24.31 → 24.54 (+0.23). Tally per night: fights -0.4%, kills -0.2% (info), found_items -0.7%, credits -1.7%.
- Pinned rows: ledge cleared 53.4, KO 7.2 (+1.4, cap +3); water 54.8, KO 7.8 (+2.0, cap +3); warren 25.2, KO 5.0 (-0.8, cap +5), finds +0.63.
- **`runs[13]` KO margin (audit finding 4):** the KO rise is the stable movement, not noise: +2.5 at 2000 runs and +2.7 at 4000 (20.1 → 22.8), 0.3 and 0.5 inside the ±3 band, the thinnest margin of any Sump row. The cleared drop is the part that is mostly noise (-3.8 at 2000, -1.7 at 4000). A later trim to the warren (for example 2 hoard searches → 1) would address exactly this row; not done here, since nothing is tuned beyond the findings.
- Annex/Foundry digest lines identical ✓. The human's tick boxes stay unticked.

## Impact on Related Projex

| Document | Relationship | Update Made |
|---|---|---|
| 2611150028-sump-set-pieces-audit.md | Parent | none (findings applied here) |
| 2611150016-sump-set-pieces-patch.md | Audited patch | none; its `runs[13]` note stays as written, the margin lives in this document |

## Notes

- The `{ "if": ... }` effect form is the one `floor_tail` and `combat.json` already use; `run.floors` is 4 in the Sump and the final room is depth 5, so `run.depth < run.floors` is false exactly for the ledge at floor 4.
- The sprint plan expected the fix to move RNG slightly. It did not: the guard draws nothing and the last-floor ledge's +2 never reached a roll. Only the digest moved.
- Not changed, as told: the three copies of the forecast-gate `cond` in the set pieces (to be shared when the Annex and Foundry slices land). The EF working tree's uncommitted `src/` and `docs/` edits were left alone.
