# Audit: Combat consumables execution

> **Status:** Complete
> **Author:** Claude Opus 5.5 (audit subagent, depth 1)
> **Parent:** 2611270222-combat-consumables-log.md
> **Related Projex:** 2611270222-combat-consumables-plan.md | 2611270222-combat-consumables-log.md | 2611270153-combat-consumables-eval.md | 2611270226-combat-consumable-gaps-plan.md (EF repo, Ready, awaiting human approval) | 2611270401-combat-consumables-audit-fixes-patch.md | 2611270222-combat-consumables-walkthrough.md
> **Audit Date:** 2026-11-27 | **Auditor:** Claude Opus 5.5 | **Work Period:** 2026-11-27 02:33–03:30
> **Subject:** branch `projex/2611270222-combat-consumables` (`feat/combat-consumables`..`dd45ec8`, 8 commits, 17 non-projex files) in the stacked execution worktree

---

## Audit Summary

**Claim:** 9 base-game drugs/injectors usable on an NE night via a new `consumables` kit, 11 statuses, digest-neutral hooks in `hurt`/crit/hit/bleed/sick; en/jp/zh text; 3 doser sim rows inside a 40–95% KO band; docs + player text; no EF change, nothing installed.

**Verdict:** Verified

**Assessment:** Completeness: High | Correctness: High | Quality: High | Value: High

**Top Issues:**
1. Player text overstates after Step 6 tuning: `ne_numb_soak` "The pills swallow most of it" while a painkiller now removes 1 point (en/jp/zh) — Significant (user constraint: player text states current behaviour).
2. Two info lines claim more wash-out than the code does: white stim "Washes out other drugs" leaves Wired; cleanser "clears sickness and drugs" leaves Wired/High/Surge — Minor.
3. Once-a-night smelling-salts guard is never exercised by the sim (kits carry 1 salt; V6 bound is a per-row mean) — Minor test gap.

---

## Claims vs Evidence

All deterministic claims re-run independently by this audit with the executor's pinned ef-sim (`<scratch>/cc/ef-pin`, built from EF `d3b87048`; EF `main` still `d3b87048` at audit time). Outputs in `<scratch>/audit-cc/`.

| Claim | Evidence | Status | Notes |
|---|---|---|---|
| All 7 steps Success | log + 8 commits `50c95a0`…`dd45ec8` | ✓ | One commit per step + completion commit |
| 57 baseline rows byte-identical | `matched.py sim.json r2000 base-2000 base-2000` → `existing table rows identical: 57/57`, `existing digest lines identical: 57/57` | ✓ | Audit's own 2000-run output also byte-identical to executor's `final.txt` (diff exit 0) → sim deterministic, executor captures trustworthy |
| Lint matches baseline | `diff base-lint.txt lint.txt` exit 0; `0 error(s), 31 warning(s)` | ✓ | |
| `all checks passed`, 9 ids offered | r2000: count 1; `expect.offered` holds the 9 ids | ✓ | |
| Every drug rule picked (V5) | `grep -cE 'bots\.doser(_p)?\[[0-6]\] never picked'` → 0 | ✓ | Remaining doser WARNs (`[10]`,`[11]`,`[15]`…) are the copied careful/greedy rules that never fire for careful/greedy either |
| Tally invariants (V6) | 57/58/59 surges 0.58/0.78/0.94, crashes 0.43/0.34/0.43, ko_saves 0.05/0.17/0.25 | ✓ | Bound `ko_saves <= 1` is a mean — see Testing |
| Band 40–95% at 4000 | audit's own 4000-run: KO 3.7/8.1 (0.457), 15.1/22.3 (0.677), 29.0/39.6 (0.732); gate +3.98 PASS | ✓ | Matches `docs/balance.md` table exactly, clear % included. Note `cc/r4000.txt` is the pre-tuning run (2.0/12.8/24.2), consistent with log |
| Doser bots = 7 drug rules + verbatim twin bot; kits = twin kit + DOSES; twin seeds | parsed `sim.json`: `doser[7:]==careful`, `doser_p[7:]==greedy`, item lists equal, credits 60/60, seeds 999/1092/1091 match rows 3/8/18 | ✓ | Pairing is real |
| rumour_keys / zoh_members unchanged | diff vs base exit 0 (both) | ✓ | |
| 17 files changed, nothing else | `git diff --stat`: 17 non-projex + log + plan | ✓ | No `loot.json`, `manifest.xml`, `src/`, `tools/`, version, `art-reference/`, `workshop/screenshots/` |
| Nothing installed | `Mods/NightExpeditions` listing diff vs `base-mods.txt` exit 0 | ✓ | No NE build run |
| EF untouched | EF `main` `d3b8704`; ef-sim built from `git archive` export | ✓ | EF dirt (`workshop/description.bbcode`, 3 untracked `.projex`) belongs to the other orchestrator |
| CSVs line-aligned | all three 1024 lines; `ne_dose_regen` / `ne_numb_soak` / `ne_action_*_info` on same line numbers | ✓ | |
| Consume on use | every action `uses: { select: "#TAG", each: false, consume: 1 }` | ✓ | Same pattern as shipped `antitoxin` |
| Commits end with Co-Authored-By | 6 step commits end with `Projex:` after Co-Authored-By | ⚠ | Informational; ephemeral, squash replaces them |

---

## Objective Verification

### Obj 1: Obtainability (brief step 1)
**Evidence:** eval § A1; decompile spot-check (`game-all.cs`): all 9 ids present; `nightmare_dust` via `NightmareDust()` + `ChemFinisherRecipe.SetCompositionStreetStandard` (crafted). EF `main.json` tags `bandage_item`/`hemostatic_bandage_item`/`salve` `medicine` + `stops_bleeding` → dropping them is correct. Turquoise stim kept as anchor only.
**Verification:** ✓ Verified

### Obj 2: Effects fit EF model, consume on use
**Evidence:** `consumables.json`, `rules.json` statuses, EF source/docs.
- `intent` without `who` → `target` (EF `Builtins` → `Who(c, "who", "target")`) ✓ (A6)
- `check` `fail_at`: natural ≤ fail_at always fails (EF effects.md) → doc "natural 1–3 always fails" ✓
- `heal` sets `run.healed` ✓; status `stats` add to owner incl. enemies (`self.attack` in `enemy_attack` mod) ✓
- `NextRoom` ticks room statuses **before** `EnterRoom` → `room_enter` `crash_check` sees an expired surge ✓
- `item_tags` add per item across files (`PackLoader.CompileFile` HashSet) → `consumables.json` `tool` list does not clobber `rules.json` `tool` ✓
- No EF item tag/stat on any dose id (EF `d3b8704` `main.json`) → no heal-button leakage ✓
**Verification:** ✓ Verified

### Obj 3: Baseline neutrality
Every shared edit reduces to the old form at 0 (`hit_mod`, `crit`, `numb`, `alert`, `clean`, `immune`), no new dice draws; confirmed byte-identical at 2000 runs. V15: only player-damage line is `hurt`. `rules.json` `hazard` and events traps call `hurt` without `blow` → Numb correctly ignores them; Alert covers them (as documented).
**Verification:** ✓ Verified

### Obj 4: Balance
Band met at 4000 after one tuning round (Numb 1, Mending 4, cleanser 1d6). Tuning deviation from plan order is justified by the logged trial grid (A–H).
**Verification:** ✓ Verified

### Obj 5: Docs + player text
Present and largely accurate; see Documentation Audit.
**Verification:** ⚠ Partial (wording gaps only)

---

## Code/Implementation Inspection

### `ExpeditionFramework/consumables.json` (new)
**Actual:** 9 tags + `tool`; `crash_check`, `dose_bad_trip`; kit `consumables` with 9 actions and `turn_start` (guarded `self.#player`) / `room_enter` / `combat_end` hooks. Matches plan table except tuned numbers. — Quality: High
**Issues Found:**
- `inject_adrenal` clears `numb`, `high`, `bad_trip` but not `wired`; info text says "Washes out other drugs" — Low/Medium
- `crack_salts`: `alert` is `rooms: 1`, so a salt cracked in a fight that ends without a knockout spends the night's only use; info text doesn't say it lapses on moving on (docs do: "until you move on") — Low
**Undocumented:** none

### `ExpeditionFramework/rules.json`
**Actual:** `hit_mod` in `shot_mod`/`melee_mod`; `hurt` + `blow`/Numb/Alert; `start_bleeding` Clean guard; Immune half-tick bleed; 11 statuses. Tuned `numb: 1`. — Quality: High
**Issues Found:**
- With Numb and Alert both firing on one blow, `ne_numb_soak` prints the pre-save number ("Only 4 gets through") and the save then lowers it further — Low (cosmetic)
- `run.bleed_rest` set to 0 on every non-immune tick: harmless (no dice), digest unaffected — none

### `combat.json` / `events.json` / `main.json` / `areas.json`
4 player crit sites → `run.natural + player.crit >= 20`; enemy crit untouched (2); `blow: 1` on `enemy_attack`; tainted-water Immune branch; include + debug kit; kit on template + 10 HUD parts. — Quality: High. No issues.

### `sim.json`
2 kits, 2 bots, rows 57–59, 9 offered ids, 3 tally names, house formatting kept. No issues.

**Metrics:** Readability High | Test coverage: every action offered + pressed; crash, save paths hit | Tech debt Low (pack patches that replace `shot_mod`/`melee_mod`/`hurt` must carry the wiring — documented in `docs/extending.md`)

---

## Testing Validation

**Execution:** lint, run --digest --tally (2000), run (4000), matched.py (2000 vs base, 4000 gate), V5, V6, rumour_keys, zoh_members — all pass, all re-run by audit. Deterministic: audit 2000-run output byte-identical to executor's.
**Missing:**
- Once-a-night salts guard (`run.salts_used`) never exercised: DOSES carry 1 `smelling_salt`, so the guard cannot be the reason a second save doesn't happen; V6's `ko_saves <= 1` is a row mean, so it would not catch a per-night repeat either.
- Same shape for `crashes <= surges`: 1 white injector per kit makes it near-tautological.
- Clean blocking bleed/crash/bad trip, Immune blocking sick, and Mending's tick budget have no tally or expect; only exercised indirectly through KO%.
- J3 in-game check left to the user (agents must not install) — expected.
**Quality Issues:** none in what exists.

---

## Documentation Audit

**Completeness:** Complete — `docs/consumables.md` (new), `docs/README.md`, `README.md` (bullet, docs row, Files row), `docs/testing.md`, `docs/balance.md`, `docs/extending.md`, Workshop bullet. Anchors `balance.md#combat-consumables` and `extending.md#making-another-packs-drug-work` resolve.
**Accuracy:** Partial —
- `docs/consumables.md` table numbers match shipped data (Numb 1, Mending 4, cleanser 1d6, Surge +3/crit 18–20, durations, DCs).
- `docs/balance.md` table reproduced exactly by audit's 4000-run.
- en `ne_numb_soak` "swallow most of it" (jp 「大半」, zh 「大半」) — wrong since Numb went 2 → 1.
- en `ne_action_inject_adrenal_info` "Washes out other drugs" — Wired survives.
- en `ne_action_inject_cleanser_info` / `docs/extending.md` row "clears … drugs" — clears Numb, Bad trip, Crash; Wired/High/Surge survive (`docs/consumables.md` lists it exactly).
- en `ne_action_crack_salts_info` "the next blow that would drop you" — the save also covers bleed ticks and traps, and lapses on moving on (both documented in `docs/consumables.md`).
**Quality:** High. `docs/consumables.md` uses more modder identifiers (`player.hit_mod`, `values.shot_mod`, `effects.hurt`) than `melee.md`/`rules.md`, while sitting in README's player docs table; outside the user's named player-text list (localization, README, Workshop) — informational. `docs/testing.md` tally paragraph has one over-long unwrapped line; `docs/balance.md` has a double blank line before the new section — trivial.

---

## Source Hygiene

**Scope:** Diff only (`feat/combat-consumables..dd45ec8`, `:(exclude,glob)**/.projex/**`)

| Rule | Location (symbol) | Quote | Severity |
|---|---|---|---|
| 1–5 | — | No projex ids, minted labels, `file:ln`, changelog, step banners or bare reassurance in added comments (grep of added `//` lines exit 1) | — |

**Rule 6 gaps:**
- `consumables.json` → `inject_adrenal` — Wired is deliberately (or accidentally) not washed out — reader cannot tell whether caffeine is exempt by design.
- `consumables.json` → `crack_salts` — `in: "combat"` only, while Alert outlives the fight to room end — why salts can't be cracked before a fight is unstated.
- `consumables.json` → `throw_nightmare` — DC `target.#boss ? 11 : 6` mirrors `flashbang`'s boss DC 11; the tie is unstated (Low).

**Rule 6 vacuity:** none — rationale comments name the rejected alternative (`medicine` tag, turn-taking free doses, room-only Mending limit, unguarded dust spam, every-fight salts) or the constraint (no status-expiry hook, `hurt` the only damage path, dice in `n`).

**Rationale promotion:** no walkthrough yet (close pending). Tuning rationale → `docs/balance.md`; design limits (genuine Immunivax, no new sources, bandages stay medicine, patch-must-keep wiring) → `docs/consumables.md` / `docs/extending.md`. Plan-only design deviations (Choking has no damage tick; Mending as a heal budget) — Mending rationale is in its code comment; Choking's dropped tick lives only in the plan. Close should name the promotion target or state "none needed".

**Commit composition** (informational — fix forward, never rewrite history): 8 ephemeral commits — typed subject: n/a (step commits may keep `projex: step …`) | `Projex:` trailer 6/6 file-changing step commits (step 1 and completion are doc-only, exempt).
**Violations:** `75271c2` `dffe055` `e57914a` `0e00d16` `0f6335f` `f11e2cd` — `Projex:` trailer placed after `Co-Authored-By`, so they don't *end* with Co-Authored-By as the user requires. Squash close replaces them; the landing commit must put `Projex:` before `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.

**Trailer survival on `feat/combat-consumables`:** 11/30 recent commits carry `Projex:` — OK (channel alive; the untrailed ones are projex doc commits and pre-convention history).

---

## Gap Analysis

### Promised But Not Delivered
| Promise | Status | Impact |
|---|---|---|
| Player text states current behaviour (SC7/J1) | Partial — 4 lines overstate | Low |
| SC4 "knockout save fires at most once a night" (as `docs/testing.md` describes rows 57–59) | Partial — not testable with 1 salt per kit | Low |
| Plan's Related Projex cross-ref to EF gap plan | Stale — plan says "not yet authored"; `2611270226-combat-consumable-gaps-plan.md` exists (EF repo, Ready) | Low |

### Undocumented Issues
| Issue | Severity | Affects |
|---|---|---|
| Numb-soak line shows pre-Alert number when both fire | Low | players (log text) |
| A salt cracked in a fight that ends without a knockout spends the once-a-night use | Low | players (design, info text silent) |

### Unhandled Edge Cases
- Night ends while `run.crash_due` = 1 → no crash. Harmless.
- `retreat` doesn't tick room statuses → a surge can outlast its room count when backing out. EF behaviour; harmless.
- Other packs' damage bypasses Numb/Alert (EF gap G3) — documented.

---

## Quality Assessment

### Completeness: High
**Strengths:** all 9 items, all hooks, three locales, sim rows, five docs, Workshop/README.
**Gaps:** salts guard test; wording.

### Correctness: High
**Works:** consume on use ✓ | baseline neutral ✓ | crash scheduling ✓ (EF ordering checked) | knockout save ✓ | tags additive ✓ | intent target ✓
**Bugs:** none functional. Text inaccuracies — Low/Medium.

### Code Quality: High
**Positive:** one file owns the actions; re-dose guards; comments name rejected alternatives; `hurt` comment carries the dice-in-`n` trap.
**Concerns:** three Rule 6 gaps above.
**Tech Debt:** patch-compat burden on `shot_mod`/`melee_mod`/`hurt` — Low, documented.

### Value Delivered: High
**Intended:** in-fight buffs, cures, gambles from owned items, consumed on use, baseline untouched.
**Actual:** delivered; full dose kit keeps 46–73% of twin KOs, raises clears ~9–10 pp.
**Impact:** User: Positive.

---

## Open Findings

### Undocumented Discoveries
- Changes: none beyond the 17 Key Files.
- Workarounds: executor edited via byte-exact Python replacers because the REPL file reader is hooked by context-mode (also hit this audit) — acceptable; CRLF preserved, lint/digests prove no damage.

### Impact Analysis
- Downstream: packs replacing NE `shot_mod`/`melee_mod`/`hurt` silently drop drug wiring — documented in `docs/extending.md`.
- Future: Enabled: other packs opt items in by tag. Blocked: none. EF G1–G3 plan would let NE replace `crash_due` polling and read counterfeit Immunivax.
- Risks: balance in real play differs from a full 11-item dose kit (players will usually carry fewer) — Likelihood: Medium, impact benign (weaker, not stronger).

### Improvements
- Could be better: one sim row with 2 salts (or an `expect` max on `ko_saves` per run) would prove the once-a-night guard.
- Missed: none material.

---

## Stakeholder Impact

| Stakeholder | Promised | Reality | Impact |
|---|---|---|---|
| Player | Usable drugs on a night, plain text | Delivered; 4 lines slightly overstate | Positive |
| Pack modder | Tags to opt in; where numbers live | Delivered in `docs/extending.md` | Positive |
| EF orchestrator | EF untouched | Untouched; gap plan left for approval | Neutral |
| User constraints | no install/push/version/jargon; commits end with Co-Authored-By | Met, except trailer order on ephemeral commits | Neutral |

---

## Findings

### Critical (Must Address)
- None.

### Significant (Should Address)
- **`ne_numb_soak` overstates the painkiller** — en "The pills swallow most of it", jp/zh 「大半」; since tuning, Numb removes 1 point per blow; breaks the user's "player text states current behaviour" rule → reword in all three CSVs (e.g. "The pills take the edge off. Only {0} gets through.").

### Minor (Nice to Fix)
- **White stim info "Washes out other drugs"** leaves Wired → say "washes out painkillers and dust" or also clear `wired` (and say why in a comment either way).
- **Cleanser info / `docs/extending.md` row "clears … drugs"** → "clears bleeding, sickness, painkillers, a crash and a bad trip" or similar.
- **Salts info "the next blow that would drop you"** → covers any hurt and lapses on moving on; e.g. "the next hurt that would drop you this room leaves you standing".
- **Salts once-a-night guard untested** → add a row/kit with 2 salts or a per-run `expect`.
- **Rule 6 gaps** (`inject_adrenal` Wired exemption; `crack_salts` combat-only; nightmare boss DC tie) → one-line rationale each.
- **Plan Related Projex stale** → name `2611270226-combat-consumable-gaps-plan.md` in the walkthrough at close.
- **Commit trailer order** (informational) → landing squash ends with Co-Authored-By, `Projex:` above it.
- Cosmetic: numb-soak number before Alert save; `docs/testing.md` unwrapped tally line (154 chars); `docs/balance.md` double blank line.

### Positive
- Baseline neutrality and the 4000-run band reproduced byte-for-byte by an independent re-run.
- Bots/kits proven to differ from twins only by the drugs.
- Deviations (tuning order, header wording, README wording) logged with data.
- EF never touched; gaps written up separately as asked.

---

## Recommendations

**Immediate:** fix `ne_numb_soak` (en/jp/zh) before or at close; optionally the three info-line wordings (lint/V17 alignment must stay; digests unaffected — text only).
**Future:** 2-salt sim row; EF gap plan once approved (status-expiry hook replaces `crash_due` polling).
**Process:** after a tuning step, re-read player lines that quantify the tuned effect.

---

## Final Verdict

**Status:** Accept with Conditions

**Overall Assessment:**
- Completeness: High
- Correctness: High
- Quality: High
- Value: High

**Conditions:**
- [ ] `ne_numb_soak` reworded in en/jp/zh to match Numb 1 (lint diff vs baseline still exit 0; CSVs stay line-aligned)
- [ ] Landing commit ends with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>` (`Projex:` trailer above it)

**Sign-off:** Yes — all functional and deterministic claims verified independently; remaining issues are wording and test-depth, none blocks shipping.
