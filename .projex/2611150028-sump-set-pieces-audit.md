# Audit: sump set pieces

> **Status:** Complete (Accept with fixes)
> **Author:** Claude Sonnet 5.5 (audit)
> **Sprint:** 2611142200-night-set-pieces-sprint.md — iteration 3
> **Parent:** 2611150016-sump-set-pieces-patch.md
> **Related Projex:** 2611142358-sump-set-pieces-plan.md | 2611142022-night-set-pieces-proposal.md | 2611142322-fights-tally-patch.md | 2611142229-intel-cap-areas-patch.md

---

## Audit Summary

**Audit Date:** 2026-11-15 | **Subject:** patch `2611150016-sump-set-pieces-patch.md` (code `51fbba2`, doc `b110d6d`), sprint base `c1739d5`, EF `6f6b6b0` (clean, `--no-build`).

**Claim:** Sump gets one set piece (dry ledge | rising water | rat warren) on about 1 night in 3, floors 2-4 only, no map hint; `enter_floor` factored into `forecast_room`/`hot_room`/`floor_tail` with Annex/Foundry byte-identical; all bands met; nothing tuned.

**Verdict:** Verified. The data does what the patch says and every number reproduces. Findings are small: one text/mechanic mismatch, one stale README table, some doc/comment gaps.

**Assessment:** Completeness: High | Correctness: High | Quality: High | Value: High

**Top Issues:**
1. Dry ledge on floor 4 (1 in 3 ledge nights) is followed by the boss room, which never reads `run.next_mod`: the +2 is wasted and `ne_sump_ledge_echo` ("the next stretch heard you coming") is false.
2. README `## Balance against the original` Sump rows are stale (handmade pushing KO 20 → ~23, clear 63.5 → ~62).
3. In play, with map cards on, a set piece shows on ~1 night in 4, not 1 in 3 (forecast takes the room). Documented in README/patch, not quantified.

---

## Claims vs Evidence

| Claim | Evidence | Status | Notes |
|---|---|---|---|
| 7 files = plan's `planned/` byte for byte | `cmp` of worktree vs `plan-dryrun/planned/` for rules, areas, kit, en, zh, sim, README | ✓ | all 7 same |
| Scope is exactly 7 files | `git diff --name-only c1739d5..HEAD -- . ':!.projex'` | ✓ | no other code touched |
| `lint --strict` 0/0 | own run, `audit/lint.txt` | ✓ | `cmp` identical to `NER-lint.txt` |
| `run --digest --tally` exit 0, "all checks passed" x1 | own run, `audit/run-digest-tally.txt` | ✓ | `cmp` identical to `NER-run-digest-tally.txt` (also run/digest/tally splits) |
| Annex/Foundry rows + digests unchanged | own `bands.py` over it2 vs my run: digest lines of all 27 non-Sump rows equal; every one of the 12 old Sump digests changed (expected: `set_at` draws RNG) | ✓ | tally Annex/Foundry deltas +0.0% |
| Sump rows within bands, max 3.8 | own recompute: max abs delta 3.8 (`runs[13]` cleared), all others <= 1.2 cleared / 2.5 KO | ✓ | one 3-5 pp flag, explained |
| Area mean ±1.5 | Sump cleared 52.51 → 52.13 (-0.38), KO 24.31 → 24.54 (+0.23); Annex, Foundry unchanged | ✓ | |
| Tally ±5%, loot never > +5% | fights -0.4%, kills -0.2%, found_items -0.7%, credits -1.7% | ✓ | none above 0 for loot |
| Pinned rows: warren KO ≤ +5 / finds ≤ +1.5; ledge/flood KO ≤ +3 | KO +1.4 / +2.0 / -0.8; warren finds +0.63 (vs `runs[3]` base 8.01) | ✓ | |
| `runs[13]` 3.8 is half noise | `NER-run4000.txt` vs it1: cleared 63.6 → 61.9 (-1.7), KO 20.1 → 22.8 (+2.7) | ⚠ | numbers true; reading see Finding 4 |
| Floor 1 never a set piece | own probe, 9000 runs: `run.depth == 1` at a set piece 0.00 | ✓ | layout slot 1 is a plain `floor` (set_at 2..4) |
| ~1 in 3 | own probe, 6000 unpinned runs: ledge 0.11, flood 0.11, warren 0.10 = 0.32; math 3/9 | ✓ | weights 6:1:1:1 |
| `run.rooms` / HUD "of N" unchanged | own probe: tally of `run.rooms` = 5.00 | ✓ | |
| Pinned row plays only its piece | executor probe `sp_pin`/`sp_kind`; own probe pinned ledge `k1` 0.97, `k2`/`k3` 0.00 | ✓ | |
| No map hint | static: no intel slot, no text, no pool/scene name reaches the HUD (`ne_room_header` is depth and `run.rooms`; `ne_panel_title` likewise) | ✓ | in-game HUD not run (see Not checked) |

---

## Objective Verification

### Objective 1: set pieces on floor 2-4, one slot, ~1 in 3, no hint

**Evidence:** `areas.json` `ne_sump` `layout` and `pools.set_pieces`; rooms `sump_plain|ledge|flood|warren`.
**Findings:**
- Layout: `floor` x (`set_at` - 1), one `pool` slot, `floor` x (`floors` - `set_at`), `final`. With `set_at` = 1 + dice(1,3) in 2..4 the total is 4 + 1 final = 5 rooms always (probe `rooms` 5.00). `unique` defaults true, harmless for one slot.
- Weights 6:1:1:1 → 1/3 per night; matches probe. A `vars` expression is evaluated once at run start (EF `docs/areas.md`), so `set_at` cannot drift.
- Map hint: the 3 forecast slots (`word_*`, `boss`, `rooms`) are untouched; none names a set piece. The `rooms` forecast schedules events at depths 1..4 independent of the layout. Not a leak: a forecast landing on the set-piece depth simply shows the forecast event.
**Verification:** ✓. **Issues:** none.

### Objective 2: carry-over rule (forecast / `next_hot` take the room; `late` / `next_quiet` wait)

**Evidence:** the three set-piece `cond` blocks, `forecast_room`, `hot_room`, `room_table`, `enter_final`.
**Findings:**
- `scheduled(run.depth)` → `forecast_room` + `uncast late` (same as the plain floor). `run.next_hot` → `hot_room` + `uncast late`. Only then the scene. `late` and `next_quiet` are neither read nor cleared by a set piece, so the next `room_table` handles them. `enter_final` uncasts `late` and clears `next_hot`, so nothing leaks into the boss room. Matches the patch table.
- `next_hot` cannot occur in the Sump: the only setter is the `door` event, and `door` is in the Annex `events` pool only. That branch is unexercised (the patch says so). `next_quiet` (peddler) and `free_searches` (tainted) are in the Sump pool and behave as stated: a set piece leaves `next_quiet`, `floor_tail` lands `free_searches` unless the warren fight is on.
- A late-cast enemy from the fight before a set piece waits one more floor: a deliberate and documented behaviour change for Sump nights only.
**Verification:** ✓. **Issues:** none.

### Objective 3: `enter_floor` refactor keeps Annex/Foundry identical; `run.next_mod` always cleared

**Evidence:** `rules.json` diff; digests.
**Findings:**
- `enter_floor` order is unchanged (`enter_room`, forecast-or-`room_table`, `uncast late`, floor tail); `hot_room` is the old `next_hot` branch body verbatim. Proof by output: 27/27 Annex+Foundry digest lines equal to iteration 2.
- `run.next_mod`: cleared as the first effect inside the `room_table` roll, so any plain roll spends it. Set only by `sump_ledge`. Left set when a forecast room follows the ledge (by design, spent on the next roll) and when the ledge was floor 4 (Finding 1). Run vars die with the run; it is never read outside `room_table`.
**Verification:** ✓ (Finding 1 is a design edge, not a stale-state bug).

### Objective 4: `kit.json` `ne_sim_set_piece` reset harmless in play

**Evidence:** EF `docs/memory.md` (unset key reads 0; "a write goes into the save straight away"; lint warns on a never-written read); `kit.json` `run_end`.
**Findings:** in play the key is 0 at every read, so `sump_plain` + all three variants are in the pool; the run-end write stores a 0 under the pack's memory (one extra number in the save's mod data, per night, in all areas since `run_end` is the shared kit). No gameplay effect. It does contradict the proposal's "No save or memory format changes", so state it in the README (Finding 6). Without the write lint warns, so the write is the cheaper option.
**Verification:** ✓.

---

## Code/Implementation Inspection

### `areas.json`

**Claimed/Actual:** four rooms, Sump `vars.set_at`, `layout`, `pools.set_pieces`; Template layout untouched (diff confirms).
**Issues Found:**
- Ledge text/mechanic mismatch on floor 4 — Severity: Low (Finding 1).
- The `scheduled`/`next_hot` gate `cond` is copied three times; the Annex and Foundry slices (6 more rooms) will copy it again — Severity: Low (Finding 7).
- Warren calls `muster`, `run.close 1`, `engage {won}`, `describe_foes` directly: it skips `room_fight` (Kade's 25% chance, `rival_turf` areas) and `meet_fight` (`comeback`). Correct for the Sump (not rival turf) — Severity: Low, undocumented (Finding 5).
**Undocumented:** warren has no `enemy_turn` after `engage` (unlike `ne_jumped`/ambush), so the player acts first; the line "They pour out at you all at once" reads harsher than the mechanic. Fine for "a sure fight, no standoff", worth one clause in the comment.

### `rules.json`

`hazard` takes `params { harder: 0 }`; default 0 keeps `{ "hazard": {} }` callers identical (digest-proved). `room_table` structure parses and lints; the new wrapper left the inner `cond` entries at their old indentation — cosmetic (Finding 7).

### `kit.json`, `sim.json`, `en.csv`, `zh.csv`, `README.md`

- `sim.json` three pinned rows after `runs[38]` (seeds 2017-2019). Clean.
- Loc: all 5 keys exactly once in each file; CRLF only (920 CRLF, 0 bare LF) in both; UTF-8, no BOM; both end with CRLF. Existing convention (first comma splits, commas allowed in value) honoured.
- zh reads naturally; `蹚` and `——` match existing lines (`ne_event_tainted_*`, 5 existing `——`). One nit: `前面那一段里等着的东西已经听到你来了` is a little clumsy; `前面等着的东西已经听见你来了` is tighter. Not blocking.
- en: `ne_sump_ledge` repeats the existing `ne_sump_room_quiet_4` line ("A dry ledge above the waterline.") — acceptable (it even helps the surprise) but can read as a repeat.
- README: `## Set pieces` accurate against the data (checked claim by claim); "The next eight use the row keys…" is correct (rows `runs[31]`..`[38]`, ahead of the new last three). `## Balance against the original` is stale (Finding 2).

---

## Testing Validation

**Execution:** own `lint --strict` and `run --digest --tally` identical to the executor's files; exit 0, "all checks passed" x1.
**Own probe** (scratch copy in `audit/pack`, `audit/pack2`, never in the worktree): `audit/probe-out.txt` — depth of the set piece (d1 0.00, d2 .11 d3 .11 d4 .10 per variant-sum .32), `run.rooms` 5.00, `nm_wasted` (next_mod unspent at the boss room) 0.03 unpinned and 0.22 on the pinned ledge row. Intel row `runs[0]` of `pack2` (random bot, rep 150): `any` 0.22, `lost` 0.09 (forecast took the set-piece room).
**Missing coverage:** no row exercises `run.next_hot` in the Sump (cannot occur) or the ledge-then-forecast carry of `next_mod` (executor's `nm_used` 0.67 on the ledge row is the only evidence).

---

## Source Hygiene

**Scope:** diff only, `c1739d5..51fbba2 -- . ':(exclude,glob)**/.projex/**'` (JSON comments in `areas.json`, `rules.json`, `kit.json`; `sim.json` and CSV carry none).

| Rule | Location (symbol) | Quote | Severity |
|------|-------------------|-------|----------|
| 3 (near-miss) | `ne_sump` → `layout` comment | "A set piece in a pool on every floor was the other way: it allows two or more on one night." | Low (names the rejected alternative and its consequence, so rule 6 is met; the past tense is the only blemish) |

No rule 1, 2, 4 or 5 findings: no projex id, filename or minted label (`PU`, `A`, `finding`) in any comment; no `file:ln`; no step banners; no unattached "deliberate". "the pinned rows at the end of sim.json" is a positional pointer to a shipped file, fine.

**Rule 6 gaps** (non-obvious change, no rationale comment):
- `sump_warren` → the effect list — no `room_fight`/`meet_fight`/`enemy_turn`: skips Kade's roll and the comeback; safe only because the Sump has no `rival_turf` — a reader copying the warren to the Annex/Foundry needs that.
- `sump_ledge` → `run.next_mod` set with no note that it is wasted when the next room is the final room.

**Rule 6 vacuity:** none; the `enter_floor`, `room_table`, `hazard`, `sump_plain` weight and kit.json comments each name the alternative, constraint or trap.

**Rationale promotion:** carry-over and odds are in README `## Set pieces`; the memory key's purpose in README `## Testing`. Nothing load-bearing is only in the plan.

**Commit composition** (informational): 1 landed code commit — typed subject (`feat(sump): …`) 1/1 | type matches diff 1/1 | `Projex:` trailer 1/1 (`2611150016-sump-set-pieces-patch`); body present, `Co-Authored-By` present. Doc commits `91dcb0d`, `b110d6d` exempt. **Violations:** None.

**Trailer survival on `master`:** 7/28 recent commits carry `Projex:` (the rest are doc/sprint commits, exempt); sprint branch tip 6/30. Channel alive.

---

## Gap Analysis

### Promised But Not Delivered
None. Every plan objective is present; the human tick boxes are left unticked as designed.

### Undocumented Issues
| Issue | Severity | Affects |
|---|---|---|
| Ledge on floor 4: +2 unused, echo line false | Low | ~3.7% of nights (1/9 ledge x 1/3 at set_at 4), Sump |
| README Balance table Sump rows stale | Low | README readers |
| Real frequency ~1 in 4 with map tips (0.22 vs 0.31 draw) | Info | design expectation |
| Memory key persists (value 0) in saves; proposal said no memory change | Info | save data |
| Warren skips `room_fight`/`meet_fight` | Low | future Annex/Foundry reuse |

### Unhandled Edge Cases
- Ledge at floor 4 (above). A forecast room right after the ledge leaves `next_mod` for the roll after it: acceptable, documented.
- The warren's `won` also fires when the rats are removed by flight/surrender (last active enemy removed ends the fight as a win in EF), so the hoard is granted without a kill. Same as every other "won" in the pack; consistent.

---

## Quality Assessment

### Completeness: High
**Strengths:** all seven files, pinned rows, loc, README; probe, 4000-run table and carry-over table in the doc. **Gaps:** README balance table.

### Correctness: High
**Works:** floor-1 exclusion Yes | frequency Yes | carry-over Yes | Annex/Foundry isolation Yes | `next_mod` clear Yes. **Bugs:** Finding 1 (Low).

### Code Quality: High
**Positive:** shared effects instead of copies; `params` default keeps old callers. **Concerns:** 3x gate `cond`; cosmetic indentation. **Tech Debt:** Low.

### Value Delivered: High
**Intended:** Sump nights feel different without moving balance. **Actual:** area means -0.4/+0.2, loot -0.7%/-1.7%, never up; per-variant rows show real differences (warren: fights 2.95 vs 2.47, credits 73.5 vs 104.9 on the same bot).

---

## Open Findings

### Undocumented Discoveries
- Warren pinned row: cleared 25.2% vs 42.4%, extracted 95.1% vs 93.3%, KO -0.8: the careful bot leaves after the sure fight; KO stays inside the band, cleared is not banded per variant.
- `runs[13]`: KO +2.5 (2000) / +2.7 (4000) are the stable movement, 0.3 under the ±3 band; the cleared drop (-3.8 → -1.7) is mostly noise. The executor's "half noise" is right for cleared and silent that KO is the real, near-edge one. A future derive that trims the warren (searches 2 → 1) addresses exactly that.

### Impact Analysis
- Downstream: Annex/Foundry slices will repeat the gate `cond` and, if their set pieces are fights, will need the `room_fight`/`rival_turf` decision made explicit.
- Risks: none to saves or Annex/Foundry. Likelihood of in-game surprise: Low.

### Improvements
- Make the final-floor ledge honest (Finding 1); factor the gate if more than ~2 areas get set pieces.

---

## Stakeholder Impact

| Stakeholder | Promised | Reality | Impact |
|---|---|---|---|
| Player | surprise variety, no hint, bands unchanged | as promised; ~1 in 4 with map tips | Positive |
| Human (sign-off) | sheet with deltas | in the patch doc; boxes unticked | Neutral (awaits sign-off) |
| Annex/Foundry | unchanged | 27/27 digests identical | Neutral |

---

## Findings

### Critical (Must Address)
None.

### Significant (Should Address)
None.

### Minor (Fix in a later patch)
1. **Ledge on the last floor** — `sump_ledge` sets `run.next_mod` 2 and says the next stretch heard you; at `set_at` 4 the next room is the boss (probe: `nm_wasted` 0.22 on the pinned row). → Fix: in `sump_ledge`, wrap the `ne_sump_ledge_echo` line and the `next_mod` set in `{ "if": { "when": "run.depth < run.floors", "then": [ … ] } }`; a floor-4 ledge then ends as a plain rest (alarm -2, 1 search). Re-run bands (ledge KO moves slightly down; Sump KO mean stays well inside ±1.5). Alternative: keep it and let `enter_final` add `run.next_mod` to `run.alarm`, but that changes the boss mood for one variant, so prefer the first.
2. **README Balance table** — Sump rows were measured before set pieces. → Fix: from `NER-run4000.txt` (rounded to 0.5): Sump SMG careful KO 1.5, clear 92.5; pushing KO 2, clear 97.5 (97.3); Sump handmade careful KO 7.5, clear 42 (41.9); pushing KO 23 (22.8), clear 62 (61.9). Annex and Foundry rows unchanged. Check the sentence "The Sump with a handmade gun is somewhat easier than the original": still true on clears, equal on pushing KO (22.8 vs 23), so word it "easier on clears".
3. **State the effective rate** — README `## Set pieces` says "About one night in three"; with a map card tip the measured rate is ~0.22-0.25. → Fix: add "a little less when the map shows a tip for that floor".
4. **Note the real runs[13] movement** — add one line to the patch's 3-5 pp explanation (or the sign-off sheet) that KO +2.7 at 4000 is the stable movement, 0.3 below the band, so the human sees the margin.
5. **Warren comment** — add a clause to the `sump_warren` comment: it calls `muster`/`engage` directly, skipping `room_fight` (the rival's 25% on `rival_turf` areas) and `meet_fight`'s comeback, which is safe only because the Sump has no `rival_turf`; the player acts first (no `enemy_turn`).
6. **README memory note** — the `## Testing` sentence says the key "exists for ef-sim only"; add that `run_end` writes it as 0, so the save's mod data holds one extra number (the proposal said no memory change).
7. **Cosmetics** — re-indent the `cond` inside `room_table`'s roll one level; optionally factor the three identical gate `cond`s (forecast / `next_hot`) into one shared effect before the Annex and Foundry slices; optional zh nit on `ne_sump_ledge_echo`.

### Positive
- Byte-for-byte plan execution; every output reproduced by an independent run.
- Annex/Foundry isolation proved by digest; floor-1 exclusion and `run.rooms` verified by an independent probe.
- The honest unexercised-branch note (`next_hot` in the Sump) and the probe-based carry-over table.

---

## Recommendations

**Immediate:** none blocking; accept the iteration.
**Future:** one small patch for Findings 1-3, 5-6 (data + README, re-run lint and bands; the Sump rows move only through Finding 1, and only on the ledge). Findings 4 and 7 are doc/cosmetic.
**Process:** a plan for the Annex/Foundry set pieces should decide the shared gate effect first.

**Not checked:** in-game HUD and room-name display (EF C# not read; the data shows no set-piece name in any text the HUD uses); `--runs 4000` was not rerun (executor's file cmp'd identical to the planner's dry run, and its it1 baseline compared); whether the first 2000 runs of a 4000-run row share the 2000-run stream (affects only the noise reading in Findings 4); no game session.

---

## Final Verdict

**Status:** Accept with fixes

**Overall Assessment:**
- Completeness: High
- Correctness: High
- Quality: High
- Value: High

**Conditions:**
- [ ] Human balance sign-off (the patch's three boxes; unticked)
- [ ] A later patch for Minor findings 1, 2, 3, 5, 6 (not blocking the sprint's next iteration)

**Sign-off:** Yes — correct, reproducible, in band, isolated; fixes are polish.

**Own gate numbers:** lint `--strict` exit 0, 0 errors 0 warnings; `run --digest --tally` exit 0, "all checks passed" x1, output byte-identical to the executor's; Sump max row delta 3.8 pp (`runs[13]` cleared, 3-5 flag, explained); area mean Sump cleared -0.38 / KO +0.23, Annex and Foundry +0.00; tally fights -0.4%, kills -0.2%, found_items -0.7%, credits -1.7%; Annex+Foundry digest lines 27/27 identical; pinned rows KO +1.4 / +2.0 / -0.8, warren finds +0.63. Evidence: `<scratch>/sprint/it3/audit/` (`lint.txt`, `run-digest-tally.txt`, `bands.py`, `probe.py`, `probe-out.txt`, `code.diff`).
