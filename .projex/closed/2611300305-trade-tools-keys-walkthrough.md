# Walkthrough: Trade tools are keys: what the shopkeepers carry opens rooms

> **Execution Date:** 2026-11-30
> **Completed By:** Claude Opus 5.5 (execute-projex subagent; closed by close-projex subagent)
> **Source Plan:** 2611300305-trade-tools-keys-plan.md
> **Parent:** 2611300305-trade-tools-keys-plan.md
> **Log:** 2611300305-trade-tools-keys-log.md
> **Review:** 2611300320-trade-tools-keys-review.md (pre-execution, Revise; its two must-fixes applied in execution)
> **Duration:** ~40 min execution (03:35–04:15); close afterwards (rebase on `master` d0e10af, checks re-run on the final tree)
> **Result:** Success (deterministic checks all pass; in-game J3 not run: no game launch)

---

## Summary

Nine items the game's non-gunsmith starts carry now open rooms, read from the bag only: the chemist's `chem_scanner`
(`#assay`) and the water merchant's test strips (`#water_test`) read the Sump's rot water and the cooler; the fence's
`med_keycard` / `eng_keycard` / `cmd_keycard` open the cooler's staff tray and the Foundry vent's panel (`cmd_keycard`
also joins `#keycard`); `marking_pen` / `labeler_blue` (`#marker`) make the way home 1 easier; `nutrifruit` is food;
seeds are a stranger's gift; a `rat` is a standoff decoy. Six trade kits and 17 sim rows (`82–98`) measure them.
Rows `0–81` are byte-identical to base (table, digest, tally); lint stays at 0 errors / 30 warnings; the matched gate
holds at +3.27 pp. NE pack data and docs only; no EF, no C#.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| C1 tags in `rules.json` | Complete | V1 `7`; keycard, food, marked, home_dc lines |
| C2 rooms: choices, hints, `home_dc`, `head_home` info | Complete (deterministic) | V2 `5` / `4` / `1`; J3 in game pending |
| C3 19 text keys × en/ja/zh, placeholders equal | Complete | V7; decoy lines rewritten (dead-rat decision) |
| C4 gate: rows `0–81` identical, matched PASS | Complete | re-run at close: 82/82 ×2, +3.27 pp PASS, tally identical |
| C5 sim kits, rows, offered ids | Complete (widened) | 6 kits, 17 rows `82–98` (plan: 5 kits, 15 rows); 5 offered ids offered |
| C6 lint unchanged | Complete | 0 errors, 30 warnings, output identical to base |
| C7 ButcherHunt, rumour keys | Complete | BH lint 0/0, digests identical; `rumour_keys.py` exit 0 |
| C8 docs | Complete | `docs/rules.md` Trade tools, README bullet, `docs/testing.md` rows `82–98`, `docs/balance.md` Trade kits |
| C9 builds, ScanCheck | Complete | plain and `-p:SelfTests=true` 0 errors; ScanCheck 0 / 0 / none on both |

---

## Execution Detail

> Derived from `git diff master..projex/2611300305-trade-tools-keys` (after the rebase onto `master` d0e10af) and the
> execution log. Line numbers are on the branch tip.

### Step 1: Worktree, ef-sim, base outputs

**Planned:** confirm patrol bf11eac on `master`; worktree; ef-sim from EF `main`; base run/lint/digests.
**Actual:** as planned. EF `main` 01caa08 (only `.projex` commits after 4906d91). Base hashes equal the plan's
(`82 82 e0b97f285e102b70 72e5885c5a534198`); base lint 0 / 30; EF `tests/Sim` `All checks passed`.
**Deviation:** none.
**Files Changed:** none (scratch).

### Step 2: `rules.json` tags and `home_dc`

**Planned:** 7 new tags, `#keycard` + `cmd_keycard`, `#food` + `nutrifruit`, 12 ids on `tool`, `val.marked`, `home_dc - val.marked`.
**Actual:** as planned; the trade-tag comment's last sentence reworded for the dead-rat decision.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/rules.json` | Modified | Yes | `:8-24` keycard/food widened with comments, trade-tag comment, 7 tags; `:36-38` `tool` + 12 ids; `:97-100` `val.marked` + rationale (rejected: a mark-the-way button at the entrance); `:103` `home_dc` |

**Verification:** V1 `7`; 4 lines.

### Step 3: `events.json` and `kit.json`

**Planned:** `take_stim` `tested` text cases; standoff `decoy`; stranger `seeds`; vent hint + `eng_card`; cooler hint,
`test` select, `med_card`; tainted `test_water`; `head_home` marked info.
**Actual:** as planned; the decoy comment reworded (a rat thrown wide, live or dead). Choice JSON is the plan's.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/events.json` | Modified | Yes | `:41-44` `take_stim` `tested` cases; `:282-295` standoff `decoy` (sneak +5, consume 1, not vs all-machine); `:543-555` stranger `seeds` (DC 8); `:1046` vent hint `#cutter`/`#eng_card`; `:1080-1090` vent `eng_card`; `:1100` cooler hint; `:1105` cooler `test` select `#scanner`/`#assay`; `:1108-1113` cooler `med_card`; `:1159-1168` tainted `test_water` (`#assay` first, then one strip) |
| `ExpeditionFramework/kit.json` | Modified | Yes | `:233` `head_home` `info` `ne_action_home_marked` when marked |

**Verification:** V2 `5`; `4`; `1`.

### Step 4: Text (en, ja, zh)

**Planned:** 20-line block (header + 19 keys) appended to each CSV, verbatim.
**Actual:** appended; the four decoy keys (`ne_action_decoy`, `_info`, `ne_decoy_ok`, `ne_decoy_fail`) rewritten in
all three locales for a rat thrown wide (holds for a live or dead rat). The other 15 keys verbatim.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `Localization/en.csv` | Modified | Yes | `:1253-1272` +20 |
| `Localization/ja.csv` | Modified | Yes | `:1253-1272` +20 |
| `Localization/zh.csv` | Modified | Yes | `:1253-1272` +20 |

**Verification:** V7: 1252 → 1272 lines each; same 19 keys, same order; `{0}` counts equal; no duplicates, no padded
values; CRLF, no BOM.

### Step 5: `sim.json`

**Planned:** 5 kits (`water`, `ranch`, `chem`, `fence`, `farm`); `careful`/`greedy` standoff and event rules widened;
15 rows `82–96`; 5 offered ids.
**Actual:** as planned, plus kit `chem-dust` (`chem` + 2 `dream_dust`) and base rows `97` (Sump, careful, 999) and
`98` (Foundry, careful, 1092), no `game` pins — new scope from the T2/T3 reviews, so their twins have a dose kit.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `sim.json` | Modified | Yes (+ `chem-dust`) | `:190-256` 6 kits; `:273`, `:279` careful rules; `:357`, `:363` greedy rules; `:655-672` 17 rows; `:684-685` offered ids |

**Verification:** parses; 99 rows, 22 kits.

### Step 6: Prove against the probe

**Planned:** V3–V6, V8 against base.
**Actual:** all pass. Rows `0–96` table hash `dd72fe1bf9a54ec8` = the probe's (no behaviour moved); digest moves vs the
probe (`439cc46017ceb67f` vs `7967535c7b9fff5b`) only because the decoy text was rewritten. Run WARN lines 58 → 56
(`bots.careful[10]`, `bots.greedy[10]` "never picked" gone: the `ranch` kit feeds rats), as the plan predicted.
**Deviation:** none beyond the text rewrite. Committed together with Steps 2–5 (`feat(rooms)`): the gate proof needs
every data edit together.

### Step 7: Docs

**Planned:** `docs/rules.md` Trade tools; README bullet; `docs/testing.md` rows + note; `docs/balance.md` Trade kits.
**Actual:** as planned with review fixes: fence rounds given as 2 (one per `heavy_pistol_ammo`), not 8; the rancher's
gain split (cleaver ≈ +4, nutrifruit/decoy ≈ +2–4 each, overlapping); `chem-dust` rows and their reading; `#decoy`
row says "Throw it wide" and that a dead rat works the same; spent strips still count.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `docs/rules.md` | Modified | Yes | `:178-197` `## Trade tools` table + "not keys (yet)" |
| `README.md` | Modified | Yes | `:55-56` "Before you go" bullet → `docs/rules.md#trade-tools` |
| `docs/testing.md` | Modified | Yes | `:45` rows `82–98`; `:82-94` "Trade kits" row note |
| `docs/balance.md` | Modified | Yes | `:335-379` `## Trade kits` (17 rows beside twins, reading) |

**Verification:** V9 all found.

### Step 8: Builds, ScanCheck

**Planned:** V10, V11; commit; clean `bin/`/`obj/`.
**Actual:** builds and ScanCheck ran after the data edits, before the docs (no code depends on docs). Both builds
0 errors; ScanCheck 0 / 0 / none on plain and SelfTests installs. `bin/`, `obj/` removed from the worktree.

---

## Complete Change Log

> **Derived from:** `git diff --stat master..projex/2611300305-trade-tools-keys` (after rebase onto d0e10af).

### Files Modified
| File | Changes | Lines (+/−) | In Plan? |
|------|---------|-------------|----------|
| `ExpeditionFramework/rules.json` | 7 tags, 2 widened, `tool` ids, `val.marked`, `home_dc` | +25 / −4 | Yes |
| `ExpeditionFramework/events.json` | 5 choices, 2 hints, cooler select, `take_stim` text | +61 / −4 | Yes |
| `ExpeditionFramework/kit.json` | `head_home` info | +1 | Yes |
| `Localization/en.csv`, `ja.csv`, `zh.csv` | 19 keys + header each | +20 each | Yes |
| `sim.json` | 6 kits, 4 bot rules, 17 rows, 5 offered ids | +91 / −6 | Yes (+ `chem-dust`) |
| `README.md` | Trade tools bullet | +2 | Yes |
| `docs/rules.md` | Trade tools section | +20 | Yes |
| `docs/testing.md` | rows line, kit note | +14 | Yes |
| `docs/balance.md` | Trade kits section | +45 | Yes |
| `.projex/2611300305-trade-tools-keys-plan.md` | status, Log, header counts, A5, Risks, J3 line | (projex) | — |

### Files Created
| File | Purpose | In Plan? |
|------|---------|----------|
| `.projex/closed/2611300305-trade-tools-keys-log.md` | execution log | Yes |
| `.projex/closed/2611300305-trade-tools-keys-walkthrough.md` | this record | Yes |

### Files Deleted / Planned But Not Changed
None.

---

## Success Criteria Verification

Re-run at close on the final tree (branch rebased onto `master` d0e10af; `master`'s new commits are `.projex` docs
only, so pack data equals the execution's). ef-sim built from EF `main` 01caa08 (before the `game.start` reads squash
f144b15 landed; NE reads no `game.start` yet, so the result does not depend on it). Base = `master` d0e10af archived;
final = the branch tip archived. All in the close's own scratch.

```
EF tests/Sim:      All checks passed
V3  base:          ef-sim night_expeditions: all checks passed
V3  final:         ef-sim night_expeditions: all checks passed
V4  base:          82 82 e0b97f285e102b70 72e5885c5a534198
V4  final:         99 99 d6e90d256550a1fc be0958a5514c87f3   (rows 0-96: dd72fe1bf9a54ec8 = probe table)
V5  matched.py:    existing table rows identical: 82/82
                   existing digest lines identical: 82/82
                   gate: matched Foundry KO - Annex KO = +3.27 pp, bar +3.0: PASS   (exit 0)
V5b tally:         runs[0]-runs[81] lines identical 82/82
run WARN:          58 -> 56 (gone: bots.careful[10], bots.greedy[10] "never picked an option"; none new)
V6  lint:          lint night_expeditions: 0 error(s), 30 warning(s)   (0 lines differ from base)
    lint --strict: same output as base; exit 1 on both (strict fails on the 30 existing warnings)
V8  ButcherHunt:   lint butcher_hunt: 0 error(s), 0 warning(s); ef-sim butcher_hunt: all checks passed;
                   25 digest lines; whole run output 0 lines differ (this NE vs base NE)
V10 rumour_keys:   missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0   (exit 0)
V11 NE build:      Release 0 warnings 0 errors; -p:SelfTests=true 0 warnings 0 errors (scratch InstallDir)
    ScanCheck:     plain   HARD FLAGS: 0 | PENDING: 0 | CAPABILITIES: none
                   SelfTests HARD FLAGS: 0 | PENDING: 0 | CAPABILITIES: none
```

Not re-run: EF release builds and EF sample-pack digests: no EF file changed and the EF sample packs read nothing
from NE.

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| C1 | V1 | Pass | log Step 2 |
| C2 | V2, V3 | Pass | log Step 3; `all checks passed` at close |
| C3 | V7 | Pass | log Step 4 |
| C4 | V3, V4, V5, V5b | Pass | close re-run above |
| C5 | V3 | Pass | 99 rows, offered ids offered |
| C6 | V6 | Pass | close re-run above |
| C7 | V8, V10 | Pass | close re-run above |
| C8 | V9 | Pass | log Step 7 |
| C9 | V11 | Pass | close re-run above |
| J1 text voice | reading | Pass (executor) | decoy lines rewritten natively; rest the plan's, reviewed pre-execution |
| J2 Source Hygiene | reading + grep | Pass | no projex ids/labels in added lines; `val.marked` and tag comments name the rejected alternative |
| J3 in game | play | Not run | left for the user (see below) |

**Overall:** 9/9 deterministic criteria pass; J3 pending.

### Safety target (reported, not tuned: judged after T2 + T3)

Sump careful clear / KO: water 15.6/15.7, ranch 25.7/14.9, chem 16.3/16.2, fence 13.0/2.2, farm 16.3/15.2, chem-dust
16.3/16.2, against knife `[10]` 17.6/15.5 and handmade `[3]` 47.4/9.1. No trade kit passes its twin's ceiling; none
reaches the handmade floor. Sump greedy: 33.5–59.1 clear (fence highest) vs knife 38.2, handmade 67.2. Foundry careful:
3.3–7.1 clear, 21–24% KO, knife-level.

---

## Deviations from Plan

### Deviation 1: dead rat as `#decoy`
- **Planned:** decoy text for a live rat let go.
- **Actual:** text, the tag comment and the event comment written for a rat thrown wide; holds live or dead. Plan A5.
- **Reason:** review must-fix 1 (a dead `rat` keeps its id; EF cannot filter it); orchestrator picked option (b).
- **Impact:** new-row digests move vs the probe; tables identical; rows `0–81` untouched.

### Deviation 2: fence rounds in `docs/balance.md`
- **Planned:** "8 rounds". **Actual:** 2 (one per `heavy_pistol_ammo`). **Reason:** review must-fix 2.

### Deviation 3: `chem-dust` kit and rows `97`/`98`
- **Planned:** 5 kits, 15 rows. **Actual:** 6 kits, 17 rows. **Reason:** T2/T3 reviews asked for a dose-carrying chemist
  kit for their twins. Under `careful` it plays exactly as `chem` (no dose rule).

### Deviation 4: commit grouping
- Steps 2–6 in one commit, docs in a second, then the projex completion commit. The base-branch start commit 0b87153
  lacks the `Co-Authored-By` line; it was already on `master` and is left as is.

---

## Issues Encountered

- A `Monitor` wait matched `error(s)` in the lint line and ended early; re-armed with a stricter pattern. Low.
- `ef-sim lint --strict` exits 1 on base and branch alike (the 30 existing warnings); identical output. Not a regression.

---

## Key Insights

**Rationale promoted:** `docs/rules.md` § Trade tools (what each tool opens, dead-rat behaviour, spent strips) and
`docs/testing.md` trade-kit note (kit facts, why no Annex rows, bot order) — the load-bearing parts of the plan's
Settled decisions.

### Lessons Learned

1. **Unreachable ids keep rows still** — tags added only to items no existing kit carries cannot move existing rows;
   the table hash proves it before any digest is compared.
2. **Digest vs table** — a digest hashes log text, so a text-only change moves digests while the table stays
   identical; compare both to tell behaviour from wording.

### Gotchas / Pitfalls

1. **ef-sim stand-in** — finds never reach the bag and game loot tables roll as items named after the table, so a
   keycard or tablet found at night can never show a new button in a sim row; only kits exercise trade tools.
2. **Game ids outlive state** — a dead animal keeps its id; any tag on a live-animal id must hold for the carcass.

---

## Recommendations

### Immediate Follow-ups
- [ ] In game (J3): see below.
- [ ] T2 (trade eye) twins pin `game.start.X` on these kits/rows; report the rancher row first (its gain is not the decoy alone).

### Future Considerations
- Tablets, bottle filling (T4); black lamp (T3); Annex trade rows only as `EXCLUDED` matched entries.

---

## Related Projex Updates

| Document | Update |
|----------|--------|
| 2611300305-trade-tools-keys-plan.md | Complete; Walkthrough, Log links; moved to `closed/` |
| 2611300305-trade-tools-keys-log.md | Complete; moved to `closed/` |
| 2611300320-trade-tools-keys-review.md | Complete; resolved by this execution; moved to `closed/` |
| 2611291852-trades-after-dark-imagine.md | stays open (T2, T3 pending); T1 entry links this walkthrough |
| 2611300304-trade-eye-first-three-plan.md, 2611300304-trade-eye-other-six-plan.md, 2611300304-trade-deal-plan.md | not edited; they close on their own cycle and reference the plan by filename |

---

## Appendix

### In-game checks left for the user (J3)
- Chemist start, Sump tainted water room: "Read the water" shows with the `chem_scanner`, and no check is rolled.
- Water merchant start, same room: the strip choice spends one strip from its box (A1).
- Rancher start: the `kitchen_cleaver` passes packing (reads as `#weapon`); the standoff offers the rat decoy.

### References
- Squash commit on `master`: see `git log --grep "Projex: 2611300305-trade-tools-keys"`.
- Branch commits squashed: `feat(rooms): the shopkeepers' own kit opens rooms` | `docs(trades): trade tools, trade
  kits and their sim rows` | `projex: complete trade-tools-keys`.
