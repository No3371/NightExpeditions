# Walkthrough: Enemy Attacks and Fight Sounds

> **Execution Date:** 2026-11-22
> **Completed By:** Claude Opus 5.5 (execute-projex, patch-projex and close-projex subagents of orchestrator)
> **Source Plan:** 2611220215-enemy-attacks-and-fight-sounds-plan.md
> **Parent:** 2611220215-enemy-attacks-and-fight-sounds-plan.md
> **Log:** 2611220215-enemy-attacks-and-fight-sounds-log.md
> **Related Projex:** 2611220338-enemy-attacks-and-fight-sounds-audit.md | 2611220401-enemy-attacks-audit-fixes-patch.md | 2611220040-enemy-attacks-and-tag-vocabulary-walkthrough.md (EF)
> **Duration:** execution 02:36 to 03:17 (about 40 min); audit and audit-fixes patch to about 04:10
> **Result:** Success (J1 in-game listen pending, human)

---

## Summary

All 23 Night Expeditions enemies now fight with EF `attacks` (46 attacks, tags read from each enemy's own lines, hit/miss keys reusing the existing `ne_enemy_*_hit_N` / `_miss_N` keys). NE's intents pick them (`heavy` prefers `#heavy`, `take_aim` prefers `#single_shot`), the line shown follows the picked attack, and one pack-side tag rule (`enemy_hit_sound` / `enemy_miss_sound`, built on EF `attack_sound`) gives every enemy hit and miss a sound. The player's other hurts thud with a new combat-impact sound instead of stock `debris_impact2`, revolvers reload with their own sound, and seven new oggs from `sfx/` back it. The audit (Accept with Conditions) found a double thud for enemies without attacks and two doc inaccuracies; the audit-fixes patch fixed them on the branch before close.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| Per-attack definitions for all 23 enemies, lines from existing keys | Complete | 46 attacks, `check_attacks.py` 0 problems; no localization edit |
| Intents pick attacks (`#heavy`, `#single_shot`) | Complete | 4 intents wired |
| Tag-driven enemy sound rule, never a melee sound without `#blunt`/`#cut` | Complete | Rule outcomes equal the plan's Attack Table |
| Player non-attack hit uses combat-impact, not `debris_impact2` | Complete | Guard changed by the patch to `!hit.sounded` |
| Revolver reload sound | Complete | `revolver`, `gsx_snub_revolver` tagged `revolver` in `item_stats` |
| Audio, credits, index | Complete | 7 oggs, 6 CREDITS rows, 6 `[DONE]` lines (gitignored files in the main checkout) |
| Docs | Complete | extending, rules, README; testing.md by the patch |
| Player gun-fire sounds by item, player melee by item tags | Out of scope | Need EF features (see Recommendations) |

---

## Execution Detail

> Derived from `git log master..projex/2611220215-enemy-attacks-and-fight-sounds`, the execution log and the patch doc. Differences from the plan are called out.

### Step 1: Prerequisite, worktree, baseline

**Planned:** Confirm the human's rename is on master, create the worktree, record lint/run/digest/matched baseline.
**Actual:** Rename was on master as `8f599ea`; worktree created by `projex-worktree`. Baseline: lint `0 error(s), 31 warning(s)`, run 2000 `all checks passed`, digest + `tools/matched.py` exit 0. Commit `8516a5b`.
**Deviation:** None.
**Files Changed (ACTUAL):** none (log only).
**Verification:** Baseline equals the plan's recorded numbers.

### Step 2: Sound files, credits, index

**Planned:** Convert 7 sources to `Sounds/*.ogg`, gain-match to `punch.ogg` within 2 dB, trim machine gun and steam, add 6 CREDITS rows and 6 `[DONE]` lines.
**Actual:** All 7 converted in the main checkout (libvorbis q4, 48 kHz stereo). Only combat_impact needed gain (+2.8 dB). machine_gun: onset 0, 1.5 s with fade-out and -3 dB. steam_hiss: cut from 6.9 s for 1.2 s with fades. CREDITS rows before `enter_area.ogg`; index lines with the plan's wording. Commit `bea0f55`.
**Deviation:** steam_hiss starts 0.1 s before the measured loudest window to keep the onset.
**Files Changed (ACTUAL):**
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `CREDITS.md` | Modified | Yes | Lines 38-43: 6 rows |
| `Sounds/{combat_impact,hammer_smash,slash_1,slash_2,machine_gun,revolver_reload,steam_hiss}.ogg` | Created (gitignored, main checkout) | Yes | durations 1.08 / 2.12 / 0.72 / 0.55 / 1.50 / 3.37 / 1.20 s |
| `sfx/index.txt` | Modified (gitignored, main checkout) | Yes | 6 `[DONE]` lines |
**Verification:** V7 (7 vorbis, trims within limits), V8 (6, 6).
**Issues:** A first steam cut with `-ss` as an output option came out silent (fade ran before the trim); redone with input-side seek.

### Step 3: Enemy attacks

**Planned:** An `attacks` block after each enemy's `behavior`, per the Attack Table, one attack per line, own sound fields with a rationale comment.
**Actual:** As planned. Own sounds: drone `flechette` and lockdown `slug` `miss_sound` servo (`drone_wake`, volume 0.5); crane_operator `hook` `miss_sound` whoosh; welder `torch`/`sweep` and slag_bot `dross`/`jet` `sound` steam_hiss. Commit `58a04c3`.
**Deviation:** None.
**Files Changed (ACTUAL):**
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/enemies.json` | Modified | Yes | +97 lines, 23 inserted blocks (4 lines each, 5 where an override comment sits) |
**Verification:** `check_attacks.py` (scratch) `enemies 23 attacks 46 problems 0`; lint warnings identical to baseline. The audit re-checked all 46 independently.

### Step 4: Combat wiring

**Planned:** Shared `enemy_hit_sound` / `enemy_miss_sound` effects; `enemy_attack` shows `{attack.$hit}` / `{attack.$miss}` with the old variants as fallback, plays the hit sound before `hurt` and the miss sound on a miss; 4 intents get `attack`.
**Actual:** As planned (combat.json lines 76-95 effects, 108-126 `enemy_attack`, 484-496 intents). The run then failed on `sim.json` `runs[28]` (Annex, pack_baton, careful, Kade spared: `rival_beaten` / `rival_soft`). Seed scans showed the row fails on about one seed in four on master too; the extra attack-pick roll moved seed 2006 onto a failing draw. Reseeded 2006 → 10006. Commit `fe0c221`.
**Deviation:** `sim.json` line 232 reseed (not in the plan's file list); A5 anticipated per-seed shifts.
**Files Changed (ACTUAL):**
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/combat.json` | Modified | Yes | Lines 76-95: two rule effects + updated `enemy_attack` comment; 111, 114-116, 122, 125: lines and sounds; 484-496: intents |
| `sim.json` | Modified | No | Line 232: `runs[28]` seed 2006 → 10006 |
**Verification:** V5 2/1/1, V6 6; lint unchanged (A1 `#beam` and A3 `pistol_fire` raise nothing); A2 checked in EF docs (`cond` with no match runs nothing); run 2000 passes after reseed.

### Step 5: Player hit sound and revolver reload

**Planned:** `damaged` hook plays `combat_impact` guarded by `!attack.has_hit`; reload `cond` gains an `item.#revolver` branch; `item_stats` tags both revolvers.
**Actual:** As planned (commit `a47d4f8`). The guard was later replaced by the audit-fixes patch (see Step 8).
**Deviation:** None at execution time.
**Files Changed (ACTUAL):**
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/kit.json` | Modified | Yes | Lines 22-26: reload `cond`; 197-201: `damaged` thud + comment |
| `ExpeditionFramework/rules.json` | Modified | Yes | Line 27: comment line; 36-38: two `item_stats` rows |
**Verification:** V5 0/1/1/2; lint unchanged; run passes.

### Step 6: Docs

**Planned:** extending.md example + paragraph, rules.md Fighting bullet, README Sounds row.
**Actual:** As planned (commit `52f656c`), except the sound sentence in extending.md states the outcome per hit and miss.
**Deviation:** Plan's "`blunt` a punch" phrasing would misdescribe misses (they whoosh); executor wrote the accurate version. The audit confirmed the correction.
**Files Changed (ACTUAL):**
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `docs/extending.md` | Modified | Yes | Lines 105-107: `attacks` in the smuggler example; 129-138: attacks paragraph |
| `docs/rules.md` | Modified | Yes | Lines 26-27: Fighting bullet |
| `README.md` | Modified | Yes | Line 95: "and the sounds of a fight" |
**Verification:** V9 1/1/1.

### Step 7: Full suite

**Planned:** V1-V10.
**Actual:** All pass (commit `ac02174`, completion `5205a77`). V10 needed a rerun after a quoting mistake in the shell call (nothing built or installed on the failed attempt). Worktree `bin/`/`obj/` and scratch install removed; `../../Mods` untouched.
**Deviation:** None.

### Step 8 (post-plan): Audit and audit-fixes patch

**Audit** (2611220338, Accept with Conditions): S1 rules.md bullet claimed the line names the weapon for heavy/aimed hits (it is generic); S2 enemies without `attacks` got two `combat_impact` thuds per hit (rule fallback + `damaged` hook); M1 stray empty file `C` in the main checkout root; M2 testing.md still said all rows seed 2001-2016; M3 `runs[28]`/`runs[49]` seed-sensitive (follow-up).
**Patch** (2611220401, commit `b13eb84`, doc `12d70f2`): `hurt` gains a `sounded` param passed as `hit.sounded`; `enemy_attack` calls `hurt` with `sounded: 1`; the `damaged` guard is now `!hit.sounded` with a comment naming the rejected `!attack.has_hit` guard. rules.md and extending.md say when the line is generic; testing.md names the 10006 reseed and why; `C` deleted.
**Files Changed (ACTUAL):** `rules.json` line 86-87 (`hurt`), `combat.json` line 116, `kit.json` lines 197-201, `docs/rules.md`, `docs/extending.md`, `docs/testing.md` lines 17-19.
**Verification:** lint unchanged (0 errors, same 31 warnings), run 2000 passes, digest + matched.py exit 0, `check_attacks.py` 0 problems, build into scratch InstallDir 0 errors.

---

## Complete Change Log

> Derived from `git diff --stat master...projex/2611220215-enemy-attacks-and-fight-sounds`: 14 files, +576 / -14.

### Files Created
| File | Purpose | Lines | In Plan? |
|------|---------|-------|----------|
| `.projex/2611220338-enemy-attacks-and-fight-sounds-audit.md` | Audit | 225 | No (lifecycle) |
| `.projex/closed/2611220401-enemy-attacks-audit-fixes-patch.md` | Patch record | 88 | No (lifecycle) |
| `.projex/2611220215-enemy-attacks-and-fight-sounds-log.md` | Execution log | 92 | Yes |

### Files Modified
| File | Changes | Lines Affected | In Plan? |
|------|---------|----------------|----------|
| `ExpeditionFramework/enemies.json` | 46 attacks | +97 | Yes |
| `ExpeditionFramework/combat.json` | sound rule, `enemy_attack`, intents | +30 / -6 | Yes |
| `ExpeditionFramework/kit.json` | thud guard + sound, revolver reload | +10 / -2 | Yes |
| `ExpeditionFramework/rules.json` | revolver tags, `hurt` `sounded` | +6 / -2 | Yes (`hurt` by patch) |
| `CREDITS.md` | 6 rows | +6 | Yes |
| `docs/extending.md` | attacks example + paragraph | +13 | Yes |
| `docs/rules.md` | Fighting bullet | +2 | Yes |
| `README.md` | Sounds row | 1 | Yes |
| `docs/testing.md` | reseed note | +3 / -1 | No (audit M2) |
| `sim.json` | `runs[28]` seed | 1 | No (Step 4) |
| `.projex/2611220215-enemy-attacks-and-fight-sounds-plan.md` | status, links | header | Yes |

Untracked/gitignored in the main checkout (not in git): 7 `Sounds/*.ogg`, 6 lines in `sfx/index.txt`; stray `C` deleted.

### Files Deleted
None tracked.

### Planned But Not Changed
None.

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| SC1 attacks as Attack Table | V4 `check_attacks.py`; audit re-check | Pass | `enemies 23 attacks 46 problems 0` |
| SC2 keys in en/jp/zh | V4, V2 | Pass | 0 missing; run passes |
| SC3 intents | V5 | Pass | 2 / 1 / 1 |
| SC4 `enemy_attack` lines + sounds | V6, V2 | Pass | 6 matches; run passes |
| SC5 rule outcomes | V4 | Pass (J1 pending) | per-attack outcomes equal table; no melee sound without blunt/cut |
| SC6 player thud | V5 | Pass (J1 pending) | `debris_impact2` 0; guard `!hit.sounded` (patch replaced the planned `!attack.has_hit`, which doubled the thud off the NE path) |
| SC7 revolver reload | V5 | Pass (J1 pending) | `item.#revolver` 1, `"tags": ["revolver"]` 2 |
| SC8 audio, credits, index | V7, V8 | Pass | 7 vorbis; 6, 6 |
| SC9 suite | V1, V2, V3, V10 | Pass | lint `0 error(s), 31 warning(s)`, warning diff empty; `all checks passed`; matched.py exit 0; build 0 errors into scratch InstallDir |
| SC10 docs | V9, audit | Pass | 1 / 1 / 1; S1 wording fixed by patch |

**Overall:** 10/10 deterministic criteria pass. Judgment checks: J2 (pairing vs en.csv) done by the audit; J3 (docs) done by the audit with S1 fixed; J1 (in-game listen) open.

---

## Deviations from Plan

### Deviation 1: `sim.json` `runs[28]` reseeded
- **Planned:** No sim.json change (A5: per-seed numbers may shift).
- **Actual:** Seed 2006 → 10006.
- **Reason:** The row's `rival_beaten` / `rival_soft` expectation fails on roughly one seed in four even on master (master 8 of 26 scanned seeds, branch 5 of 26); the attack-pick roll landed 2006 on a failing draw.
- **Impact:** Expectation unchanged; documented in `docs/testing.md`.
- **Recommendation:** Make the row (and its Foundry twin `runs[49]`) robust (audit M3).

### Deviation 2: thud guard `!hit.sounded` instead of `!attack.has_hit`
- **Planned:** `!attack.has_hit`.
- **Actual:** `hurt` passes `sounded` into the hit map; `enemy_attack` sets it.
- **Reason:** `attack.has_hit` says whether a hit key exists, not whether a sound played; enemies without `attacks` (another pack's) got the fallback thud twice.
- **Impact:** One sound per enemy blow on every path; knockout blow still audible; no dice added, sim unchanged.

### Deviation 3: docs wording
- extending.md states outcomes per hit and miss; rules.md and extending.md say heavy/aimed hits and cover misses use NE's generic lines.

---

## Issues Encountered

### Issue 1: seed-sensitive sim row
- **Severity:** Low. **Resolution:** reseed + doc note. **Prevention:** robust row (M3).

### Issue 2: silent steam cut
- **Severity:** Low. **Resolution:** input-side `-ss`. **Prevention:** seek on the input when a fade follows.

### Issue 3: stray empty `C` in the main checkout
- **Severity:** Low. **Resolution:** deleted by the patch. **Prevention:** `git status` the main checkout too at the end of execution when work happens there.

### Issue 4: context hook stubs whole-file reads
- **Severity:** Low. **Resolution:** edits by small byte-level, CRLF-preserving scripts; reads by line ranges.

---

## Key Insights

**Rationale promoted:** `docs/extending.md` (attack picking, key lookup, tag→sound rule), `docs/rules.md` (Fighting bullet), `docs/testing.md` (why `runs[28]` seeds 10006); in-source rationale comments in `combat.json`, `kit.json`, `rules.json`, `enemies.json`.

### Lessons Learned

1. **Guard on what happened, not on what exists**
   - Context: S2 double thud.
   - Insight: `attack.has_hit` describes the attack's data; the hook needed to know whether a sound already played. EF's `hit` map is the documented channel for facts from a damage's caller to its hooks.
   - Application: pass caller facts through `hit` rather than inferring them in hooks.

2. **Any extra roll can flip a coin-flip sim row**
   - Context: Step 4 run failure.
   - Insight: rows whose expectation holds on only most seeds break whenever the RNG stream shifts; scan seeds on base and branch before assuming a regression.

### Pattern Discoveries

1. **Tag rule plus per-attack override**
   - Observed in: `enemy_hit_sound` / `enemy_miss_sound` + own `sound`/`miss_sound` fields.
   - Description: one ordered `cond` (delivery before damage form) covers most attacks; own sound fields only where the text says the rule is wrong (a miss that fires nothing, flame, a hook that swings past).
   - Reuse potential: player-side sounds by item vocabulary tags once EF item tags land.

### Gotchas / Pitfalls

1. **`attack_sound` `else` runs with no attack in progress** — a fallback there plays for other packs' attack-less enemies too.
2. **The `damaged` hook is quiet at 0 hp** — a blow's sound must play before `hurt` or the knockout blow is silent.
3. **ffmpeg `-ss` after `-i` with `afade`** — the fade runs on untrimmed timestamps.

---

## Recommendations

### Immediate Follow-ups
- [ ] J1: human in-game listen after a normal install (melee slash/whoosh, drone or Lockdown burst and servo spin-down miss, foreman hammer on a missed sledge, welder hiss, bleeding-tick thud, revolver reload); tune volumes if crowded.
- [ ] Audit M3: make `sim.json` `runs[28]` and `runs[49]` robust instead of seed-picked.
- [ ] EF release (version bump) containing `feec827` before publishing NE; NE now needs `attacks`.

### Future Considerations
- EF per-item fire sound → NE maps 9mm / gunshot-33 (tuned down) / 1911 to pistols, fnp90 to `smg`, `gsx_compact_smg` (`sfx/index.txt` entries still open).
- EF item_groups→item_tags plan (+ `#stun`, weapon tags in EF main.json) → NE player melee sounds by vocabulary.
- Revolvers skip the brass-drop sound; per-attack heavy/aimed lines; `pistol_fire` for every enemy gun could get per-attack overrides.
- Many docs still say "NER" after the rename.

### Plan Improvements
- Check a guard's meaning against the paths other packs take (attack-less enemies), not only NE's own.
- Name seed-sensitive sim rows as a known risk when adding RNG rolls.

---

## Related Projex Updates

| Document | Update Needed |
|----------|---------------|
| 2611220215-enemy-attacks-and-fight-sounds-plan.md | Complete; Completed + Walkthrough links; moved to closed/ |
| 2611220215-enemy-attacks-and-fight-sounds-log.md | Status Complete; moved to closed/ |
| 2611220338-enemy-attacks-and-fight-sounds-audit.md | Resolved by this close (J1 and M3 carried here as follow-ups); moved to closed/ |
| 2611220401-enemy-attacks-audit-fixes-patch.md | Born closed; nothing to move |
| 2611220040-enemy-attacks-and-tag-vocabulary-walkthrough.md (EF) | None (closed historical record in another repo) |

---

## Appendix

### Commits on the ephemeral branch
```
12d70f2 projex(patch): add patch doc - enemy-attacks-audit-fixes
b13eb84 fix(combat): one thud per enemy blow, accurate fight docs
5205a77 projex: complete enemy-attacks-and-fight-sounds
ac02174 projex: step 7 - full suite passes
52f656c projex: step 6 - document enemy attacks and fight sounds
a47d4f8 projex: step 5 - combat impact thud and revolver reload
fe0c221 projex: step 4 - intents pick attacks, lines and sounds follow them
58a04c3 projex: step 3 - give every enemy its own attacks
bea0f55 projex: step 2 - credit the seven new fight sounds
8516a5b projex: step 1 - baseline recorded
```
