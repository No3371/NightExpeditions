# Walkthrough: Combat consumables for Night Expeditions

> **Execution Date:** 2026-11-27
> **Completed By:** Claude Opus 5.5 (execute-projex, worktree mode; audit-fixes patch; close-projex subagent, depth 1)
> **Source Plan:** 2611270222-combat-consumables-plan.md
> **Parent:** 2611270222-combat-consumables-plan.md
> **Duration:** ~57 min execution (02:33–03:30), audit 03:45, patch 04:01, close 04:14
> **Result:** Success
> **Related Projex:** 2611270153-combat-consumables-eval.md | 2611270222-combat-consumables-log.md | 2611270345-combat-consumables-execution-audit.md | 2611270401-combat-consumables-audit-fixes-patch.md | 2611270226-combat-consumable-gaps-plan.md (EF repo, separate EF-scope plan for gaps G1–G3, awaiting human approval; not touched here)

---

## Summary

Nine base-game drugs and injectors the player already owns are usable on a night through a new `consumables` kit (`ExpeditionFramework/consumables.json`): buffs, a gamble, an enemy debuff, a knockout save, a cleanse, a resist and a regen, each consuming one item. Shared hooks in NE's own `hurt`, crit, hit, bleeding and sickness rules are digest-neutral: baseline rows 0–56 stay byte-identical. en/jp/zh text, three doser sim rows inside the 40–95% KO band at 4000 runs, docs and player text shipped. No EF change, nothing built or installed. Execution audit: Verified, Accept with Conditions; condition 1 (painkiller line) met by the patch, condition 2 (landing commit ends with Co-Authored-By) met by the squash message.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| SC1 Nine actions, one per item family, consume 1, all offered | Complete | 9 ids in `expect.offered`; ef-sim `all checks passed` |
| SC2 Baseline rows 0–56 byte-identical | Complete | `matched.py` 57/57 table + 57/57 digest |
| SC3 Lint identical to baseline | Complete | `0 error(s), 31 warning(s)`, diff exit 0 |
| SC4 Doser rows 57–59 clean, tally invariants | Complete (with test-depth caveat) | every drug rule picked; surges/crashes/ko_saves in bounds; once-a-night salts guard not exercised (see Issues) |
| SC5 Balance band 40–95% of twin KO at 4000 | Complete | 0.457 / 0.677 / 0.732 after one tuning round; gate PASS |
| SC6 rumour_keys / zoh_members unchanged | Complete | diffs exit 0 |
| SC7 Docs + plain player text | Complete | `docs/consumables.md` new + 5 docs; 4 overstated lines fixed by patch; jp/zh native read still pending |
| SC8 Exact file set, no EF/install/version | Complete | 17 Key Files exactly; Mods listing unchanged |

---

## Execution Detail

### Step 1: Bootstrap pinned ef-sim and capture baseline

**Planned:** `git archive` EF `main` into scratch, build ef-sim, capture lint/run/rumour/zoh/Mods baselines.
**Actual:** EF `main` = `d3b87048084d27f637832f5b99a7a79bf9e5a32a`; archived into session scratch `cc/ef-pin`; build 0 warnings/0 errors. Captured `base-lint.txt`, `base-2000.txt` (108.6 s), `base-rk.txt`, `base-zm.txt`, `base-mods.txt`.
**Deviation:** scratch subfolder `cc/` instead of `<s>/ef-pin` (keeps clear of other sessions). No effect.
**Files Changed (ACTUAL):** none (commit `50c95a0`, log only).
**Verification:** V0 ✓ — lint last line `lint night_expeditions: 0 error(s), 31 warning(s)`; 57 digest lines; base-mods non-empty.

### Step 2: Digest-neutral shared edits and the new statuses

**Planned:** `hit_mod` in `shot_mod`/`melee_mod`; `hurt` gains `blow` + Numb soak + Alert save; Clean guard on `start_bleeding`; Immune half bleed tick; 11 statuses; crit sites read `player.crit`; `blow: 1` on `enemy_attack`; tainted water skips `sick` while Immune; 17 en keys.
**Actual:** as planned (commit `75271c2`). Edited by byte-exact Python replacers (CRLF kept).
**Deviation:** none.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/rules.json` | Modified | Yes | 74, 76: `player.hit_mod` in `values.shot_mod` / `melee_mod`; 90–112: `effects.hurt` comment + `blow` param, `run.hurt_n`, `ne_numb_soak`, Alert save (`run.ko_saves`), damage reads `run.hurt_n`; `start_bleeding` Clean guard; 725–728: bleeding tick Immune skip (`run.bleed_rest`); 742–770: 11 statuses (wired, numb, high, bad_trip, surge, crash, alert, clean, immune, mending with `run.mend_left` budget, choking) |
| `ExpeditionFramework/combat.json` | Modified | Yes | 31, 39, 66, 69: player crit `run.natural + player.crit >= 20`; 123: `enemy_attack` hurt `"blow": 1`; enemy crit (2 sites) untouched |
| `ExpeditionFramework/events.json` | Modified | Yes | 833–839: tainted `wade` failure → `ne_immune_no_sick` while Immune |
| `Localization/en.csv` | Modified | Yes | block header + 17 keys appended at 972+ |

**Verification:** V1 ✓ byte-identical 2000-run; V1b ✓ 0 errors (jp/zh missing-key warnings expected until Step 4); V14 ✓ 4/2/1/2; V15 ✓ 1 (the `hurt` damage line).

### Step 3: `consumables.json`, wiring, English text

**Planned:** new file with 9 tags + `tool`, `crash_check`, `dose_bad_trip`, kit `consumables` (9 actions + `turn_start`/`room_enter`/`combat_end` hooks); include + debug kit; kit on template + 10 HUD parts; 35 en keys.
**Actual:** as planned (commit `dffe055`).
**Deviation:** none.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/consumables.json` | Created | Yes | 204 lines: `item_tags` (stimulant, smelling_salts, painkiller, dream_dust, nightmare_dust, adrenal, cleanser, immune_booster, regen_injector, tool); effects `crash_check`, `dose_bad_trip`; kit `consumables`: take_stimulant, take_painkiller, snort_dream, inject_adrenal, crack_salts, throw_nightmare, inject_cleanser, inject_immune, inject_regen; each `uses: { select: "#TAG", each: false, consume: 1 }` |
| `ExpeditionFramework/main.json` | Modified | Yes | 3: include `consumables.json`; 6–8: nine ids in `debug_kit` |
| `ExpeditionFramework/areas.json` | Modified | Yes | 101: template `kits` adds `consumables`; 207–217: 10 HUD status parts |
| `Localization/en.csv` | Modified | Yes | 35 keys (9 labels, 9 infos, 17 dose lines) |

**Verification:** V1 ✓ byte-identical; V1b ✓; V16 ✓ 1/1/1.

### Step 4: Japanese and Chinese text

**Planned:** same block, keys, order and placeholders in jp/zh.
**Actual:** as planned (commit `e57914a`). HUD names 2–4 CJK chars.
**Deviation:** block header comment reads `# Combat consumables: drugs and injectors from the shop. HUD names, then what happens when they act` in all three files (comment only).

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `Localization/jp.csv` | Modified | Yes | 972–1024: 52 keys + header |
| `Localization/zh.csv` | Modified | Yes | 972–1024: 52 keys + header |

**Verification:** V2 ✓ lint diff vs baseline exit 0; V17 ✓ all 1024 lines, aligned.

### Step 5: Sim kits, bots and rows

**Planned:** kits `hm-dose`/`smg-dose`, bots `doser`/`doser_p`, rows 57–59 with twin seeds, 9 offered ids, 3 tally names.
**Actual:** as planned (commit `0e00d16`); one missing comma fixed before validation.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `sim.json` | Modified | Yes | 102–137: two kits; 221–288: two bots (7 DRUG rules + verbatim `careful` / `greedy`); 405–418: rows 57–59 (seeds 999/1092/1091), `expect.offered` +9, tally +`surges`/`crashes`/`ko_saves` |

**Verification:** V3 ✓; V4 ✓ 57/57 + 57/57, gate +4.02 PASS; V5 ✓ 0; V6 ✓; V13 ✓ 9. Preview: row 57 too strong (0.27 of twin).

### Step 6: Balance at 4000 runs and tuning

**Planned:** V7 band; tune Surge first, then Numb, then Mending; max 3 rounds; `docs/balance.md` section.
**Actual:** untuned 4000-run failed row 57 only (0.247). 8 scratch trials on a reduced pack copy outside the repo (A–H, log § Data Gathered). Applied trial E (commit `0f6335f`): `numb` stat 2 → 1, `inject_regen` `run.mend_left` 6 → 4, `inject_cleanser` heal `dice(2, 6)` → `dice(1, 6)`; Surge kept at +3.
**Deviation:** tuning order. Trial A showed Surge is not what makes row 57 too safe; Numb + healing are. All values inside the plan's ranges; one tuning round touched the tree.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/rules.json` | Modified | Yes (if tuning) | `numb` stat 1 |
| `ExpeditionFramework/consumables.json` | Modified | Yes (if tuning) | Mending 4 heals; cleanser 1d6 |
| `docs/balance.md` | Modified | Yes | 47–65: § Combat consumables (rows vs twins at 4000, DOSES kit, tuning, baseline rows carry no drugs) |

**Verification:** V7 ✓ `[(57, 3.7, 3, 8.1, 0.457), (58, 15.1, 8, 22.3, 0.677), (59, 29.0, 18, 39.6, 0.732)]`, gate +3.98 PASS; V4 re-run ✓.

### Step 7: Docs and player text

**Planned:** `docs/consumables.md`; index rows; README bullet/rows; Workshop bullet; testing/extending updates.
**Actual:** as planned (commit `f11e2cd`).
**Deviation:** README bullet adds "a choking cloud" so nightmare dust is covered.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `docs/consumables.md` | Created | Yes | 61 lines: timing rules, per-item table (id, tag, where, time, effect, duration, limits), bad trip, hit/crit/Numb/knockout save/crash rules, genuine Immunivax and pure white, bandages/salve stay medicine, no new sources |
| `docs/README.md` | Modified | Yes | 14: Drugs and injectors row |
| `README.md` | Modified | Yes | 35–37: **Drugs help, at a price.** bullet; 81: Documentation row; 114: Files row |
| `workshop/description.bbcode` | Modified | Yes | 22: one `[*]` bullet (no version change) |
| `docs/testing.md` | Modified | Yes | 28: rows `57–59`; 41–46: tally list five → eight |
| `docs/extending.md` | Modified | Yes | 76–99: § Making another pack's drug work; 239–240, 245–248: Where the numbers live rows + patch-must-keep note |

**Verification:** V9 ✓; V10 ✓ (grep exit 1); V11 ✓ 17 files; V12 ✓ nothing installed (EF status non-empty: other orchestrator's work, see Issues).

### Post-plan: audit-fixes patch (2611270401-combat-consumables-audit-fixes-patch.md)

**Actual:** commit `6f777b6`. Text and comments only, no behaviour change.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `Localization/en.csv`, `jp.csv`, `zh.csv` | Modified | No (audit) | 984 `ne_numb_soak` "take the edge off"; 997 white stim "Washes out painkillers and dust"; 999 salts "until you move on, the next thing that would drop you"; 1003 cleanser lists the five things it clears |
| `docs/extending.md`, `docs/consumables.md` | Modified | No (audit) | cleanser row; salts row covers bleed ticks and traps |
| `ExpeditionFramework/consumables.json` | Modified | No (audit) | rationale comments: `inject_adrenal` keeps Wired (antidote has nothing to undo in a stimulant); `crack_salts` fights only; `throw_nightmare` boss DC 11 = flashbang |
| `docs/testing.md`, `docs/balance.md` | Modified | No (audit) | rewrap; double blank line removed |

**Verification:** lint identical; 57/57 + 57/57, gate +4.02 PASS; rows 57–59 digests changed (night-log text hashed), KO/clear/tally unchanged.

---

## Complete Change Log

> **Derived from:** `git diff --stat feat/combat-consumables..projex/2611270222-combat-consumables` — 21 files, +1148 / −26 before this close commit.

### Files Created
| File | Purpose | Lines | In Plan? |
|------|---------|-------|----------|
| `ExpeditionFramework/consumables.json` | the nine dose actions, tags, crash scheduling | 204 | Yes |
| `docs/consumables.md` | mechanics page for drugs and injectors | 61 | Yes |

### Files Modified
| File | Changes | Lines Affected | In Plan? |
|------|---------|----------------|----------|
| `ExpeditionFramework/rules.json` | hit_mod, hurt (blow/Numb/Alert), Clean/Immune guards, 11 statuses | 74, 76, 90–112, 725–728, 742–770 (+55/−6) | Yes |
| `ExpeditionFramework/combat.json` | player crit reads `player.crit`; `blow: 1` | 31, 39, 66, 69, 123 (+5/−5) | Yes |
| `ExpeditionFramework/events.json` | Immune blocks tainted-water sickness | 833–839 (+7/−4) | Yes |
| `ExpeditionFramework/main.json` | include + debug kit | 3, 6–8 (+4/−2) | Yes |
| `ExpeditionFramework/areas.json` | kit on template; 10 HUD parts | 101, 207–217 (+12/−2) | Yes |
| `Localization/en.csv` / `jp.csv` / `zh.csv` | 52 keys + header each | 972–1024 (+53 each) | Yes |
| `sim.json` | 2 kits, 2 bots, rows 57–59, offered, tally | 102–137, 221–288, 405–418 (+112/−3) | Yes |
| `README.md` | bullet, Documentation row, Files row | 35–37, 81, 114 (+5) | Yes |
| `docs/README.md` | index row | 14 (+1) | Yes |
| `docs/balance.md` | § Combat consumables | 47–65 (+19) | Yes |
| `docs/extending.md` | § Making another pack's drug work; number rows; patch note | 76–99, 239–240, 245–248 (+30) | Yes |
| `docs/testing.md` | rows 57–59; tally list | 28, 41–46 (+7/−3) | Yes |
| `workshop/description.bbcode` | one bullet | 22 (+1) | Yes |

### Files Deleted
None.

### Planned But Not Changed
None — all 17 Key Files changed; no `loot.json`, `manifest.xml`, `src/`, `tools/`, version string, `art-reference/`, `workshop/screenshots/`.

---

## Success Criteria Verification

Close re-ran the deterministic suite on the final tree (`b9b5dc7`) because EF `main` moved during the session from `d3b8704` to `415477f981c2ac594dc9d86019d490d623bad720` (plan § Risks). The two new EF commits touch only `workshop/` text files (`b6fc9c6`, `415477f`), and a fresh ef-sim built from a `git archive` of `415477f` (read-only on EF) gives the same results.

### SC1: nine actions offered, consumed

**Verification Method:** V3, V13; `uses.consume: 1` on every action (audit).
**Evidence:**
```
grep -c '^ef-sim night_expeditions: all checks passed$' c-2000.txt → 1   (run exit 0, 152 s)
V13 → 9
```
**Result:** PASS (in-game J3 still open)

### SC2: baseline untouched

**Verification Method:** V4 against new pin.
**Evidence:**
```
existing table rows identical: 57/57
existing digest lines identical: 57/57
gate: matched Foundry KO - Annex KO = +4.02 pp, bar +3.0: PASS
diff p-2000.txt (patch run, pin d3b8704) c-2000.txt (pin 415477f) → exit 0
```
**Result:** PASS

### SC3: lint identical

**Evidence:** `diff base-lint.txt c-lint.txt` exit 0; last line `lint night_expeditions: 0 error(s), 31 warning(s)`.
**Result:** PASS

### SC4: doser rows clean, tally invariants

**Evidence:**
```
runs[57] ne_sump    hm-dose  doser   2000 ... surges 0.58 crashes 0.43 ko_saves 0.05
runs[58] ne_foundry smg-dose doser   2000 ... surges 0.78 crashes 0.34 ko_saves 0.17
runs[59] ne_foundry smg-dose doser_p 2000 ... surges 0.94 crashes 0.43 ko_saves 0.25
V5 (bots.doser(_p)[0-6] never picked) → 0
```
**Result:** PASS as written. Caveat: each kit carries one `smelling_salt` (`sim.json` 111, 129), so `ko_saves <= 1` cannot catch a broken once-a-night guard, and `crashes <= surges` is near-tautological with one white injector.

### SC5: balance band at 4000

**Evidence:** executor V7 after tuning and the audit's independent 4000-run: 57 3.7/8.1 (0.457) | 58 15.1/22.3 (0.677) | 59 29.0/39.6 (0.732); gate +3.98 PASS. Patch and close changed no numbers (2000-run KO/clear/tally unchanged).
**Result:** PASS

### SC6: rumour_keys / zoh_members

**Evidence:** `diff base-rk.txt c-rk.txt` exit 0; `diff base-zm.txt c-zm.txt` exit 0.
**Result:** PASS

### SC7: docs and player text

**Evidence:** V10 grep exit 1 (no jargon in added en/README/Workshop lines); audit found 4 overstated lines, fixed in `6f777b6`; `docs/consumables.md` numbers match shipped data (audit).
**Result:** PASS (J2 native jp/zh read pending; see Issues for one dev-doc overstatement)

### SC8: file set, no EF/install

**Evidence:** `git diff --name-only` (excluding `.projex`) = the 17 Key Files; `diff base-mods.txt c-mods.txt` exit 0 (Mods/NightExpeditions unchanged); no NE build run; EF touched only by read-only `rev-parse`/`log`/`diff`/`archive`.
**Result:** PASS

### Acceptance Criteria Summary

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| SC1 | V3, V13 | Pass | all checks passed; 9 |
| SC2 | V4 | Pass | 57/57 + 57/57, gate PASS |
| SC3 | V2 | Pass | lint diff exit 0 |
| SC4 | V5, V6 | Pass (caveat) | invariants hold; salts guard unexercised |
| SC5 | V7 | Pass | 0.457/0.677/0.732 |
| SC6 | V9 | Pass | diffs exit 0 |
| SC7 | V10, J1, J4 | Pass | J2 pending |
| SC8 | V11, V12 | Pass | 17 files; Mods unchanged |

**Overall:** 8/8 criteria passed; J2 (native jp/zh) and J3 (in game) remain human checks.

---

## Deviations from Plan

### Deviation 1: Step 6 tuning order
- **Planned:** lower Surge first, then Numb, then Mending.
- **Actual:** Numb 2 → 1, Mending 6 → 4 heals, cleanser 2d6 → 1d6; Surge kept +3.
- **Reason:** trial A (Surge 3 → 2) left row 57 at 0.247; healing and Numb drive row 57's safety.
- **Impact:** band met in one round; white stim stays the "strong stim".
- **Recommendation:** none; values are in the plan's ranges.

### Deviation 2: scratch layout
- **Planned:** `<s>/ef-pin`. **Actual:** `<s>/cc/ef-pin`. **Reason:** shared scratch dir. **Impact:** none.

### Deviation 3: CSV header wording and README bullet
- **Planned:** bare `# Combat consumables`; README example wording. **Actual:** descriptive header comment; bullet adds "a choking cloud". **Impact:** comment/text only.

### Deviation 4: post-plan text fixes (patch)
- **Planned:** player text right first time. **Actual:** after tuning, 4 lines overstated (painkiller "swallow most", white stim/cleanser "drugs", salts scope); fixed by 2611270401-combat-consumables-audit-fixes-patch.md. **Impact:** rows 57–59 digests changed (log text), numbers did not.
- **Recommendation:** after a tuning step, re-read player lines that quantify the tuned effect.

---

## Issues Encountered

### Issue 1: REPL file reader intercepted on large files
- **Description:** a context-mode hook replaces `file().text()`/large tool output with a stub.
- **Severity:** Low. **Resolution:** byte-exact Python replacers (fail on 0 or >1 matches, keep CRLF); close read documents in 50-line slices. **Prevention:** slice reads; scripted edits.

### Issue 2: EF checkout dirty, EF `main` moved
- **Description:** EF had the other orchestrator's `workshop/description.bbcode` edit and untracked `.projex` files during execution; EF `main` later moved to `415477f` (workshop text only).
- **Severity:** Low. **Resolution:** not caused here; close rebuilt ef-sim from `415477f` and re-ran V2/V3/V4/V9 — identical. **Prevention:** pinned `git archive` exports, as planned.

### Issue 3: `close-precheck` could not run
- **Description:** `.sh`: `cannot resolve plan repository identity` (drive-letter path from `--git-common-dir`); `.ps1` on the base plan: looks for `2611270222-combat-consumables-plan-log.md` (base copy has no `Log:` line yet); `.ps1` on the worktree plan: cannot parse the log's annotated relative `Repo Root` header.
- **Severity:** Low (precheck is advisory). **Resolution:** gates checked by hand: base tracked status empty; worktree `status --porcelain --ignored=matching` empty; branch `projex/2611270222-combat-consumables` at `b9b5dc7`; base `feat/combat-consumables` checked out at the repo root. **Prevention:** log `Repo Root` header as a bare path; precheck fixes are projex-tool scope.

### Issue 4: step-commit trailer order
- **Description:** 6 step commits put `Projex:` after `Co-Authored-By`. **Resolution:** squash replaces them; landing message puts `Projex:` above the final `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>` line (audit condition 2).

### Open items re-verified at close (still open)
- **Once-a-night salts guard untested:** `sim.json` kits carry one `smelling_salt` each (111, 129). `docs/testing.md` row `57–59` says the rows check "that the knockout save fires at most once a night" — overstated until a row carries two salts.
- **`ne_numb_soak` shows the pre-save number:** `rules.json` `effects.hurt`: the soak `say` (99) prints `run.hurt_n` before the Alert clamp (100–101) lowers it. Cosmetic; only when painkiller and salts act on one blow.
- **`green_injector` (NE `#antitoxin`) obtainability:** 20 decompile hits, all in ship, space-event, station-room or crew layers (`CreateDeserterCombatMedicLoadout`, `SpaceDrugShipTrigger`, `TraderFactory.CreateTrader/CreateDoctor` via `TradeSheet`, `RoomFactory.CreateMedicalStorageRoom`, `SpaceCargoPodTrigger.FillCargoPod`, `DropDirectory` infirmary/crew-quarter drops, `TestCoinEventTrigger`, `GetDefaultCharacters`). No store client/supplier source found; consistent with eval F3. Out of this plan's scope.
- **jp/zh text:** agent-read only; needs a native reader (J2).
- **In-game checks:** need an install agents may not do (J3, below).

---

## Key Insights

**Rationale promoted:** `docs/balance.md` (tuning and the band), `docs/consumables.md` (genuine Immunivax/pure white, bandages stay medicine, no new sources, timing rules), `docs/extending.md` (tags, patch-must-keep wiring); design rationale in `consumables.json`/`rules.json` comments. Not promoted: why Choking has no damage tick (plan only: would add kills to non-lethal nights and a second player-facing damage path) — follow-up.

### Lessons Learned

1. **Re-read quantified text after tuning**
   - Context: Numb 2 → 1 left "swallow most of it" in three locales.
   - Insight: tuning steps change truth of player text.
   - Application: add a text sweep to any tuning step's verification.

2. **Test a limit with more than one of the item**
   - Context: once-a-night salts with one salt per kit.
   - Insight: a guard cannot be proven by a kit that runs out first; row means hide per-night repeats.
   - Application: a 2-salt row or a per-run `expect` max.

### Pattern Discoveries

1. **Digest-neutral hook insertion**
   - Observed in: Steps 2–3.
   - Description: new stats default 0, no new dice, so a byte-identical 2000-run digest proves the hook inert.
   - Reuse potential: any NE rule change that should not move baseline rows.

2. **Paired-seed twin rows**
   - Observed in: rows 57–59 vs 3/8/18.
   - Description: same seed, same bot behind extra rules, kit = twin kit + additions → isolates the feature's effect.
   - Reuse potential: balance bands for any new item family.

3. **Reduced-pack scratch tuning**
   - Observed in: Step 6.
   - Description: a pack copy outside the repo with `sim.json` cut to the relevant rows reproduces full-run rows exactly and runs fast.

### Gotchas / Pitfalls

1. **Status expiry has no hook** — the white-stim crash polls `run.crash_due` at player `turn_start`, `combat_end`, `room_enter` (EF gap G2).
2. **Turns-only statuses survive into the next fight** — fight effects carry `rooms` too.
3. **`hurt` reads `arg.n` several times** — callers must pass a variable or constant, never dice.
4. **Digest hashes night-log text** — a wording change moves the digests of rows that print it, with no balance change.

### Technical Insights

- `item_tags` merge per item across files, so `consumables.json`'s `tool` list does not clobber `rules.json`'s.
- EF ticks room statuses before `EnterRoom`, so `room_enter` sees an expired surge.
- `intent` without `who` defaults to `target` (EF `Builtins`).

---

## Recommendations

### Immediate Follow-ups
- [ ] In-game checks (J3) with the debug kit, on an install the user makes — see list below.
- [ ] Native jp/zh read of the 52 new lines (J2), incl. HUD name length.
- [ ] Sim: one row or kit with two smelling salts (or a per-run `ko_saves` max) to prove the once-a-night guard; until then reword `docs/testing.md` row `57–59`.
- [ ] Optional: move the `ne_numb_soak` `say` after the Alert clamp in `effects.hurt` (re-run V4; rows 57–59 digests may move).
- [ ] Decide on 2611270226-combat-consumable-gaps-plan.md (EF repo, awaiting approval).

### In-game checks still needed (J3)
1. Each of the 9 buttons appears where documented (rooms/standoff/fights; salts and nightmare dust in fights only) under the right group, and using it removes one item.
2. HUD shows each status name (WIRED, SURGING, CRASHING, NUMB, HIGH, BAD TRIP, ALERT, CLEAN, IMMUNE, MENDING) and clears it when it ends; jp/zh names fit the HUD row.
3. White stim: surge, then a crash once it ends (next turn, fight end or new room); not re-usable while surging/crashing; blocked crash under Clean.
4. Smelling salts: once a night; a knockout blow, bleed tick or trap leaves 1 health; Alert lapses on moving on.
5. Painkiller soak line and number on a blow; Numb does not dull bleed ticks or traps.
6. Nightmare dust: humans/animals only (no button on machines); hit, miss and blowback lines; boss harder.
7. Dream dust: once a room; each of the four outcomes appears over several tries.
8. Cleanser stops bleeding and blocks new bleeding for a few rooms; Immunivax blocks tainted-water sickness and slows bleeding; mender heals over rooms up to 4 times.
9. Free doses do not end the turn; injectors that heal do.
10. Whether `green_injector` (antitoxin button) ever reaches the player in normal play.

### Future Considerations
- EF G1 (item condition reads), G2 (status-expiry hook replaces `crash_due` polling), G3 (knockout floor for other packs' damage).
- Real players carry fewer doses than the DOSES kit; balance in play is likely weaker, not stronger.

### Plan Improvements
- Put a text re-read in the tuning step's verification.
- Size test kits so every limit (once a night, once a room) can be hit twice.
- Record the log's `Repo Root` as a bare path so `close-precheck` can parse it.

---

## Related Projex Updates

### Documents to Update
| Document | Update Needed |
|----------|---------------|
| 2611270222-combat-consumables-plan.md | Complete; Walkthrough + Log links; Related Projex names 2611270226-combat-consumable-gaps-plan.md → closed/ |
| 2611270222-combat-consumables-log.md | already Complete → closed/ |
| 2611270153-combat-consumables-eval.md | resolved by this plan → Complete, closed/ |
| 2611270345-combat-consumables-execution-audit.md | conditions met (patch + squash message) → closed/ |
| 2611270401-combat-consumables-audit-fixes-patch.md | born closed; already in closed/ |
| 2611270226-combat-consumable-gaps-plan.md | EF repo, not touched (awaiting human approval) |

### New Projex Suggested
| Type | Description |
|------|-------------|
| Patch | 2-salt sim row + `docs/testing.md` row wording; optional `ne_numb_soak` order fix |
| Patch | Choking's no-damage-tick rationale into `docs/consumables.md` or a `rules.json` comment |
| Eval | `green_injector` obtainability in normal play vs NE `#antitoxin` |

---

## Appendix

### Commits squashed (`feat/combat-consumables..projex/2611270222-combat-consumables`)
```
50c95a0 projex: step 1 - pin ef-sim and capture baseline
75271c2 projex: step 2 - drug statuses and digest-neutral hooks
dffe055 projex: step 3 - consumables kit, wiring and English text
e57914a projex: step 4 - Japanese and Chinese drug text
0e00d16 projex: step 5 - doser sim kits, bots and rows
0f6335f projex: step 6 - tune drug numbers to the balance band
f11e2cd projex: step 7 - document drugs and injectors
dd45ec8 projex: complete combat-consumables
6f777b6 fix(consumables): make drug text match what the doses do
b9b5dc7 projex(patch): add patch doc - combat-consumables-audit-fixes
```

### Close-time check output (ef-sim pinned to EF 415477f)
```
lint: exit 0; diff base-lint.txt → exit 0; lint night_expeditions: 0 error(s), 31 warning(s)
run --digest --tally (2000/row): exit 0, 152 s; all checks passed: 1; diff vs patch run p-2000.txt → exit 0
matched.py: 57/57 table, 57/57 digest, gate +4.02 pp PASS (exit 0)
rumour_keys diff → 0 | zoh_members diff → 0 | Mods listing diff → 0
V10 grep exit 1 | V11 17 files | V14 4/2/1/2 | V15 1 | V17 1024 × 3
```

### References
- Execution log, audit and patch above; base `feat/combat-consumables` (`e28752f` before close).
