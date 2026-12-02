# Walkthrough: Nerve — steady yourself before a roll, and the next one keeps the better of two dice

> **Execution Date:** 2026-12-02
> **Completed By:** Claude Opus 5.5 (execute-projex / close-projex subagent, orchestrated)
> **Source Plan:** 2611291818-steady-nerve-plan.md
> **Parent:** 2611291818-steady-nerve-plan.md
> **Log:** 2611291818-steady-nerve-log.md
> **Duration:** ~50 min (23:12 → 00:01 local; three 4000-run sims ~10 min each)
> **Result:** Success

---

## Summary

NE gained Nerve: 1 point a night, *Steel yourself* (free) gives the status `steadied` (STEELED), and the next of 21 get-away / entry / search checks rolls two d20s and keeps the better (`"adv": "val.steady"` + `after: unsteady`); *Have a smoke* gives +1 once a night. Buttons now show dice (`"odds": "dice"` on `night_base`). Identity held exactly: rows 0-155 table lines and digests byte-identical at 4000 and 2000 runs, gate unchanged (+3.65 / +3.81), ButcherHunt's 25 digests unchanged. Steadier rows keep 84-92% of their twins' knockouts (band 70-97%): no tuning.

---

## Objectives Completion

| Objective | Status | Notes |
|---|---|---|
| Nerve pool, *Steel yourself*, STEELED status, HUD (C1, C2) | Complete | `run.nerve` set in night kit `run_start` (not an area var: A7) |
| Edge on exactly 21 checks, spent only by them (C3) | Complete | 21 `adv` / 21 `unsteady`; V8 holds |
| *Have a smoke* (C4) | Complete | once a night, quiet rooms |
| Text en/ja/zh (C5) | Complete | ja/zh drafts for the user |
| Identity of every pre-existing row (C6) | Complete | 156/156 tables + digests, 4000 and 2000 |
| Steadier bots, rows, tallies (C7) | Complete | rows 156-161 |
| balance.md § Nerve, matched.py info block (C8) | Complete | steadier gap +4.0 / +6.7 |
| ButcherHunt unchanged (C9) | Complete | 25 digests identical |
| Docs (C10) | Complete | incl. "Nerve never applies to Deal, Buy them out or selling." |
| Dice odds (C11) | Complete | byte-identical proof run |

---

## Execution Detail

### Step 0: Bind and reference run
**Planned:** bind A1-A7; reference run, G0, W0, BH base.
**Actual:** ef-sim built from `git archive` of EF `main` 1730fb9 into scratch. G0 +3.65 (4000), +3.81 (2000); W0 = 4; BH 25 digests. A1 confirmed from EF source/tests (no per-run log dump exists, so the `Luck:` count could not run). A2: 42 button-level die checks (plan said 41), all 21 present, none with `adv`. A3: none had `after`. A5: only an event's own choice closes it. A6: 156 rows, twin indexes 3/6/8/16/18 valid, **11** `first_except` lists. **A7 false**: an area's `vars` replace a template's whole `vars` (EF packs.md) → fallback taken.
**Deviation:** A7 fallback (plan's own); 42 vs 41 checks (count only).
**Files Changed:** log only.
**Verification:** `matched.py` exit 0 on base.

### Step 0b: Dice on the buttons
**Planned:** `"odds": "dice"` on `night_base`; fix `{n}%` die labels; prove identity.
**Actual:** `areas.json:144` `"odds": "dice"` with comment. The three `{n}%` texts named in the plan are an orphan key, a removed key and a price: no text change. Proof run on a snapshot: base vs odds run byte-identical (NE and BH).
**Deviation:** none in effect (text change not needed).
**Files Changed:** `ExpeditionFramework/areas.json` (+3).
**Verification:** V9 empty diffs; lint 0 errors, 4 warnings.

### Step 1: Nerve, Steel yourself, Have a smoke
**Planned:** status, value, effect; `steady`, `calm`; `vars.nerve`; 2 HUD parts in `night_base`.
**Actual:** `rules.json`: value `steady` (:245), effect `unsteady` (:1157), status `steadied` (:1191). `kit.json`: `steady` (:257), `calm` (:270), `run_start` sets `run.nerve` 1 (:324). `areas.json` `night_area` HUD: `ne_status_nerve` (:272), `ne_status_steadied` (:287).
**Deviation:** `run.nerve` in `run_start`; HUD parts in `night_area` (where NE's HUD lives).
**Files Changed:** rules.json (+20/-1), kit.json (Step 1 share), areas.json (+3).
**Verification:** lint: only the 9 Step 3 missing-text errors; status persistence confirmed in EF source (expires only via set `rooms`/`turns` or `clear_status`).

### Step 2: The edge on 21 checks
**Planned:** `adv` + `after: unsteady` on 21; two rule comments.
**Actual:** position-tracking script edit; comments above `flee` (combat.json:400) and the standoff's `bribe` (events.json:270).
**Deviation:** none.
**Files Changed:** combat.json (+15/-6), events.json (+51/-32), kit.json (`search`, `head_home`).
**Verification:** V2 21/21 (3/16/2 each).

### Step 3: Text
**Actual:** comment line + 9 keys appended at lines 1361-1370 of en/ja/zh.
**Verification:** lint 0 errors / 4 warnings; rumour_keys and zoh_members pass (zoh_members needs the ZohFramework path passed from a worktree).

### Step 4: Sim players, rows, identity guards
**Actual:** `random_never` (sim.json:3); 11 `first_except` lists + `steady`, `calm`; bots `steadier` (:640), `steadier_p` (:673); kit `smg-smokes` (:35); rows 156-161; tally + 3; `expect.offered` + 2.
**Deviation:** 11 lists (the `wary` bot from tight rooms included).
**Verification:** 20-run smoke: loads; nerve tallies only in new rows.

### Step 5: Identity and measurement
**Actual:** `matched.py`: rows 157/159 in `EXCLUDED` (:27), `INFO_PAIRS` (:42) and the steadier gap block; tally parser stops at `checks:` (:90) — it crashed on `--checks` output (exit 1, `KeyError`). Runs on a snapshot: 4000 with `--checks`, 2000, BH.
**Deviation:** the parser fix and the `EXCLUDED` entries (needed for the plan's own V4 command and row layout).
**Verification:** V4 156/156 + 156/156, gate +3.65 (4000) / +3.81 (2000), exit 0; V5; V6; V8; band 84-92%.

### Step 6: Docs
**Actual:** rules.md § Nerve (:85) + one wording fix ("odds shown on the button"); balance.md § Nerve (:649); testing.md (requirements, rows 156-161, steadier/guards bullet, tally 34, EXCLUDED twelve, steadier gap bullet); extending.md "Nerve (optional)" (:449); README bullet (:40).
**Deviation:** rules.md wording fix; extending.md uses the real cross-pack forms (`val.night_expeditions.steady`, `run.nerve` in `run_start`).
**Verification:** V7; builds plain and SelfTests 0 errors (with `-p:GameManaged` from a worktree, `InstallDir` in scratch).

---

## Complete Change Log

> **Derived from:** `git diff --stat master...projex/2611291818-steady-nerve` (17 files, +512/-67 before this close commit).

### Files Modified
| File | Changes | In Plan? |
|---|---|---|
| `ExpeditionFramework/areas.json` | `odds`, 2 HUD parts | Yes (HUD moved to `night_area`) |
| `ExpeditionFramework/rules.json` | `steady` value, `unsteady` effect, `steadied` status | Yes |
| `ExpeditionFramework/kit.json` | `steady`, `calm`, `run_start` Nerve, edge on `search`/`head_home` | Yes |
| `ExpeditionFramework/combat.json` | edge on `read_boss`, `fall_back`, `flee`; rule comment | Yes |
| `ExpeditionFramework/events.json` | edge on 16 checks; rule comment | Yes |
| `Localization/{en,ja,zh}.csv` | 9 keys + comment line each | Yes |
| `sim.json` | guards, 2 bots, kit, 6 rows, tallies, expect | Yes |
| `tools/matched.py` | EXCLUDED 157/159, INFO_PAIRS block, `--checks`-safe tally parse | Yes (+ parse fix) |
| `docs/rules.md`, `docs/balance.md`, `docs/testing.md`, `docs/extending.md`, `README.md` | Nerve docs | Yes (+ rules.md wording fix) |

### Planned But Not Changed
| File | Planned Change | Why Not Done |
|---|---|---|
| `Localization/*.csv` (percent labels) | die-check labels from `{n}%` to `odds` | none of the named keys is a die-check label any more |
| `night_base` `vars` | `nerve` | template `vars` are replaced by every area's own |

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|---|---|---|---|
| C1 | lint; HUD parts; `run_start` | Pass | log Step 1 (pool via `run_start`, deviation) |
| C2 | lint; `steady` definition | Pass | `turn: false`, two info lines |
| C3 | V2, V8 | Pass | 21/21; used ≤ steadies, gap 0.24-0.42 |
| C4 | lint; tally `calms` 1.00 in row 161 only | Pass | Step 5 |
| C5 | lint parity, V3 | Pass | 0 errors, 4 = W0 |
| C6 | V4 at 4000 and 2000 | Pass | 156/156 table + digest; gate = G0 |
| C7 | tallies, offered | Pass | nerve tallies only rows 156-161 |
| C8 | V5, balance.md | Pass | steadier gap block; § Nerve |
| C9 | V6 | Pass | BH diff empty |
| C10 | V7 | Pass | counts in log Step 6 |
| C11 | V9 | Pass | odds run byte-identical |

**Overall:** 11/11.

---

## Deviations from Plan

1. **Nerve pool set in `run_start`**, not `vars.nerve` on `night_base` (A7 false; plan's fallback). Same value; add-ons read it the same way.
2. **HUD parts in `night_area`**, not `night_base` (NE's HUD rows live there).
3. **11 `first_except` lists** (plan: 9, 10 with `trader`): `wary` added by tight rooms.
4. **`matched.py`**: rows 157/159 had to be `EXCLUDED`; tally parser fixed to stop at the `--checks` block (plan's V4 crashed otherwise).
5. **Docs**: rules.md "percentage shown on the button" → "odds"; extending.md names `val.night_expeditions.steady` and `run.nerve` in `run_start`.
6. **A1's `Luck:` count** not runnable (ef-sim has no log dump); default confirmed from EF source, CHANGELOG and tests.

---

## Issues Encountered

- **Context-mode stubs** large reads and shell outputs (Low): slices, scratch-file redirects, exact-match edits with size/CR checks.
- **CR in a shell command refused** (Low): CSV lines appended from scratch files.
- **`matched.py` + `--checks`** (Medium, fixed in Step 5).
- **Worktree builds** (Low): csproj's relative `GameManaged` path; passed explicitly.

---

## Key Insights

**Rationale promoted:** docs/rules.md § Nerve, docs/balance.md § Nerve (why one point, why free, band), docs/testing.md (identity guards), docs/extending.md (why `run_start` not `vars`); pack comments carry the rejected alternatives.

### Lessons Learned
1. **Snapshot the pack for long sim runs.** Running ef-sim on a scratch copy let later steps be edited while a 10-minute proof ran; the worktree stayed the single source of commits.
2. **Template `vars` do not merge.** Anything per-night that every area needs goes in a kit hook (`run_start`), not a template's `vars`.
3. **Identity guards are three:** `random_never` for the random bot, every `first_except` list for named bots, and no `pick` naming the new ids. Bots whose rules pick nothing raise a problem rather than fall back, so only `first_except` can see a new option.

### Gotchas / Pitfalls
- `matched.py` treated any `runs[i]` line after the tally header as tally: `--checks` output broke it (fixed).
- `zoh_members.py` and the csproj both resolve siblings relative to the main checkout; from `.projexwt` pass paths explicitly.

---

## Recommendations

### Immediate Follow-ups (human)
- [ ] Review ja / zh drafts (9 keys, `Localization/ja.csv` / `zh.csv` lines 1362-1370).
- [ ] In-game: *Steel yourself* reads as a choice; STEELED in the status row; steadied buttons read "N+ on either of 2d20"; every die button shows dice; the log's two-dice note.
- [ ] Next in queue: 2611291759-margin-tiers-plan.md (its Step 0 re-references from this merge; rows now 162, steadier rows 156-161 move with it).

### Future Considerations
- 2611291818-hidden-percent-rolls-as-visible-checks-memo.md stays open (luck rule into Nerve, `hazard` edge).
- Unused key `ne_event_peddler_haggle` in all three CSVs (orphan; harmless).

---

## Related Projex Updates

| Document | Update |
|---|---|
| 2611291818-steady-nerve-plan.md | Complete; Completed, Walkthrough, Log links; moved to closed/ |
| 2611291818-steady-nerve-log.md | Complete; moved to closed/ |
| 2611291759-margin-tiers-plan.md | Dependent plan, not complete: walkthrough link added to Related Projex |
| 2611291818-hidden-percent-rolls-as-visible-checks-memo.md | Still open (follow-ups): walkthrough link added |

---

## Appendix

### Commits (ephemeral branch)
```
35a27d6 projex: step 0 - bind and reference run
bed3922 projex: step 0b - dice odds on the buttons
3507e01 projex: step 1 - nerve, steel yourself, have a smoke
d70d7de projex: step 2 - the edge on 21 checks
3124157 projex: step 3 - nerve texts in en, ja, zh
bcdef75 projex: step 4 - steadier bots, rows and identity guards
bd4acf5 projex: step 5 - identity proof and steadier gap
c117cd9 projex: step 6 - nerve docs
e03bc50 projex: complete steady-nerve
```

### Test Output (4000 runs/row)
```
existing table rows identical: 156/156
existing digest lines identical: 156/156
gate: matched Foundry KO - Annex KO = +3.65 pp, bar +3.0: PASS
steadier set (information) (2 pairs): Annex cleared 45.10 KO 22.75 | Foundry cleared 37.60 KO 28.10 | gap cleared -7.50 KO +5.35
```
