# Audit: Enemy Attacks and Fight Sounds

> **Status:** Complete
> **Author:** Claude Opus 5.5 (audit-projex subagent of orchestrator)
> **Parent:** 2611220215-enemy-attacks-and-fight-sounds-plan.md
> **Related Projex:** 2611220215-enemy-attacks-and-fight-sounds-log.md | 2611220040-enemy-attacks-and-tag-vocabulary-walkthrough.md (EF)
> **Audit Date:** 2026-11-22 | **Work Period:** 2026-11-22 02:36 to 03:17
> **Subject:** branch `projex/2611220215-enemy-attacks-and-fight-sounds` (`master` 1e3cfbe .. 5205a77, worktree `.projexwt/2611220215-enemy-attacks-and-fight-sounds`) plus gitignored `Sounds/` and `sfx/index.txt` in the main checkout

---

## Audit Summary

**Claim:** All 23 NE enemies get EF `attacks` (tags, own hit/miss keys, own sound fields where the tag rule is wrong); NE intents pick them (`#heavy`, `#single_shot`); one pack-side tag rule (`enemy_hit_sound` / `enemy_miss_sound`) gives every enemy hit and miss a sound; the player's non-attack hurt plays `combat_impact` instead of stock `debris_impact2`; revolvers get their own reload; 7 new oggs, credits, index, docs; full suite green.

**Verdict:** Verified (with minor issues)

**Assessment:** Completeness: High | Correctness: High | Quality: High | Value: High

**Top Issues:**
1. `docs/rules.md` new Fighting bullet says "the line and sound say which" weapon; for a heavy blow or an aimed shot that hits (the two cases the bullet names) the line is the generic `ne_enemy_heavy_hit` / `ne_enemy_aimed_hit`.
2. An enemy without `attacks` (another pack's, the path `docs/extending.md` documents) now plays `combat_impact` twice per hit: once from `enemy_hit_sound`'s fallback (`attack_sound` runs `else` with no attack) and once from the night kit's `damaged` hook (`!attack.has_hit` holds). On master it played `debris_impact2` once.
3. The `sim.json` reseed (row `runs[28]`, 2006 → 10006) is justified, but `docs/testing.md` still says "The rows seeded 2001 to 2016 test memory…", and a stray empty file `C` was left in the main checkout's root during execution.

---

## Claims vs Evidence

| Claim | Evidence | Status | Notes |
|-------|----------|--------|-------|
| 23 enemies, 46 attacks exactly as § Attack Table | Own independent script (scratch, JSONC parse of `enemies.json`, table parsed from the plan) | ✓ | 46/46 rows: tags, hit/miss keys, extra-field check, resolved hit/miss sound all equal the table |
| Every attack key exists in en/jp/zh | Same script, all three CSVs | ✓ | 0 missing |
| Intents wired (`attack` true, `heavy` `#heavy`, `take_aim` `#single_shot`, `aimed_shot` true) | `combat.json` diff | ✓ | Matches EF docs/combat.md § Attacks syntax |
| `enemy_attack` lines + sounds, fallback kept | `combat.json` diff | ✓ | Hit sound before `hurt`, miss sound before cover clang; `has_hit`/`has_miss` cases after the heavy/aimed/cover cases |
| Rule order = human's rule; nothing without blunt/cut reaches a melee sound | Rule text read; script check | ✓ | Rule text is the EF docs example plus the hammer miss case |
| `damaged` thud swap guarded by `!attack.has_hit` | `kit.json` diff | ⚠ | Correct for NE enemies; doubles for enemies without attacks (Finding S2) |
| Revolver reload via `item_stats` tag | `kit.json`, `rules.json` diff; EF main.json `revolver`, gunsmith.json `gsx_snub_revolver` exist | ✓ | |
| 7 Vorbis files, trims, gain | ffprobe + volumedetect re-run on `Sounds/*.ogg` | ✓ | All vorbis 48 kHz stereo; durations and max volumes equal the log (machine_gun 1.50 s / -2.8 dB, steam_hiss 1.20 s / -0.1 dB, combat_impact -0.8 dB; punch -0.4 dB) |
| 6 CREDITS rows, 6 `[DONE]` lines | Diff; grep + context read of `sfx/index.txt` | ✓ | Each `[DONE]` line sits right after its intent line; steam after the Foundry `[DONE]` |
| Lint 0 errors / 31 warnings, same as baseline | Re-run `lint --strict` | ✓ | `lint night_expeditions: 0 error(s), 31 warning(s)` |
| `run --runs 2000` all checks passed | Re-run | ✓ | exit 0 |
| `matched.py` exit 0 | Re-run `--runs 4000 --digest --tally` + matched.py | ✓ | exit 0 |
| NE builds into scratch InstallDir | Re-built from a `git archive HEAD` copy with `InstallDir` and `GameManaged` overridden | ✓ | 0 errors; `../../Mods` not touched |
| Row 28 already flaky on master; reseed needed | Re-ran row 28 alone at seeds 2006, 3006, 4006, 5006, 6006, 7006, 10006 on `master` and branch copies | ✓ | Exactly the log's result: master fails 3006/4006/5006, branch fails 2006, both pass 10006 |
| Worktree clean | `git status --porcelain --ignored` in worktree | ✓ | Empty |
| No EF change | `git status` in EF | ✓ | Clean, at feec827 |

---

## Objective Verification

### SC1/SC2/SC5: Attacks, keys, sound outcomes

**Evidence:** `ExpeditionFramework/enemies.json`, Localization CSVs, independent checker.
**Findings:** all 46 entries exact; every own-sound override carries a comment naming the tag-rule outcome it replaces and why. **Verification:** ✓ Verified.

### SC3/SC4: Intents and `enemy_attack`

**Evidence:** `combat.json` → `enemy_hit_sound`, `enemy_miss_sound`, `enemy_attack`, intents `attack`/`heavy`/`take_aim`/`aimed_shot`. No other NE caller of `enemy_attack` exists (grep), so every NE attack runs inside an intent with `attack`.
**Verification:** ✓ Verified.

### SC6: Player thud

**Evidence:** `kit.json` → night kit `on.damaged`. EF docs: "With no attack in progress, `else` runs" and `attack.has_hit` reads 0 outside an attack.
**Findings:** right for NE enemies (attack sound plays, thud skipped). For an enemy with no `attacks` the fallback `combat_impact` plays in `enemy_hit_sound` and again in `damaged`. **Verification:** ⚠ Partial (Finding S2).

### SC7: Revolver reload — ✓ Verified.
### SC8: Audio, credits, index — ✓ Verified.
### SC9: Suite — ✓ Verified (all four reproduced).
### SC10: Docs — ⚠ Partial (`docs/rules.md` wording, Finding S1; `docs/extending.md` paragraph is accurate, including the executor's correction of the plan's miss wording).

---

## Code/Implementation Inspection

### `ExpeditionFramework/combat.json`
**Actual:** as planned, verbatim. Quality: High.
**Issues Found:**
- `enemy_hit_sound` fallback case plus the `damaged` hook double the thud for enemies without attacks — Severity: Medium.

### `ExpeditionFramework/kit.json`
**Actual:** as planned. The `damaged` comment ("An enemy's attack plays its own sound … so this thud is for every other hurt") does not cover the no-attacks enemy case it also catches.

### `ExpeditionFramework/rules.json`
**Actual:** two `item_stats` rows; the sentence "revolver picks the cylinder reload sound (kit.json reload)." is appended inside the `non_lethal` paragraph, which is where the plan put it. Readable; low value as a fix.

### `sim.json`
**Undocumented in plan, documented in log:** `runs[28]` seed 2006 → 10006. Its Foundry twin `runs[49]` carries the same `rival_beaten`/`rival_soft` expectation (docs/testing.md § pairs) and may be just as seed-sensitive.

---

## Testing Validation

**Execution:** lint, run, digest + matched.py, build: all pass (re-run by the auditor). Flaky: `runs[28]` (about one seed in four fails on master, reproduced on a 6-seed sample); `runs[49]` unexamined.
**Missing:** no deterministic check of sounds in play (ef-sim has no audio); J1 in-game listen is the human's.
**Quality Issues:** the reseed is seed selection against a coin-flip expectation; the log records it as a follow-up.

---

## Documentation Audit

**Accuracy:** `docs/extending.md` matches the rule (hit/miss outcomes, own fields first, fallback keys, pack-qualified keys). `docs/rules.md` overstates what the line shows (S1). `docs/testing.md` seed-range sentence now off by one row (M2). `README.md` row fine.

---

## Source Hygiene

**Scope:** Diff only (`master...5205a77`, `.projex/` excluded)

| Rule | Location (symbol) | Quote | Severity |
|------|-------------------|-------|----------|
| — | — | No rule 1–5 violations found | — |

Comments added: `combat.json` → `enemy_hit_sound` (names the rejected orders and the silent-miss choice), `enemy_attack` (the hit-sound-before-`hurt` trap: the hook is quiet at 0 hp), `kit.json` → `on.damaged` (rejected: thud on every attack), `enemies.json` → drone `flechette`, lockdown `slug`, welder, slag_bot, crane_operator `hook` (each names the tag-rule sound it overrides). All name the alternative; no projex ids, no line numbers.

**Rule 6 gaps:**
- `sim.json` → `runs[28]` `seed` — a seed picked because the expectation is a per-seed coin flip; nothing in `sim.json` (no comments in that file) or `docs/testing.md` tells the next person who reseeds or adds a roll why 10006. Low; best carried in `docs/testing.md`.

**Rule 6 vacuity:** none.

**Rationale promotion:** the tag→sound rule is promoted to `docs/extending.md`; the sound-before-`hurt` rationale lives in the code comment. Walkthrough not yet written; no unpromoted load-bearing rationale found.

**Commit composition** (informational): 8 branch commits; 6 change files outside `.projex/` (`bea0f55`…`52f656c`) and all 6 carry `Projex: 2611220215-enemy-attacks-and-fight-sounds`; steps 1, 7 and the completion commit are doc-only (exempt). Step subjects use the allowed `projex: step …` form. Typed subject applies to the landing commit at close.
**Violations:** None.

**Trailer survival on `master`:** 6/30 recent commits carry a `Projex:` trailer — OK (non-zero; the untrailered ones are human/content commits and doc-only projex commits).

---

## Gap Analysis

### Promised But Not Delivered
| Promise | Status | Impact |
|---------|--------|--------|
| J1 in-game listen | Pending (human, after merge + normal install) | Medium |

### Undocumented Issues
| Issue | Severity | Affects |
|-------|----------|---------|
| Double `combat_impact` per hit for enemies without `attacks` | Medium | Other packs' enemies on NE behaviors/intents |
| `docs/rules.md` "the line … say which" false for heavy/aimed hits | Medium | Players reading the rules |
| Empty untracked file `C` in the main checkout's root (created 2026-11-22 02:44, during Step 1–2) | Low | Main checkout hygiene |
| `docs/testing.md` "rows seeded 2001 to 2016" | Low | Test docs |

### Unhandled Edge Cases
- Enemy without attacks, hit for the knockout blow: `enemy_hit_sound` plays the thud once, the hook stays quiet (fine); any fix for S2 that moves the fallback into the hook must keep that case audible.

---

## Quality Assessment

### Completeness: High
**Strengths:** every SC met with reproduced evidence; executor caught and fixed the plan's own miss-wording error in `docs/extending.md`.
**Gaps:** J1; S1/S2.

### Correctness: High
**Bugs:** S2 double thud — Severity: Medium (audible, only off the NE-own path).

### Code Quality: High
**Positive:** single rule, two adjacent effects, own-sound overrides only where the text demands; CRLF kept.
**Tech Debt:** duplicated delivery cases across hit/miss rules (plan-acknowledged) — Low.

### Value Delivered: High
Every NE enemy turn now has a sound matching its weapon and line.

---

## Open Findings

### Undocumented Discoveries
- Changes: none beyond the logged reseed; EF untouched; `Sounds/` gained exactly the 7 files; `sfx/index.txt` the 6 lines.
- Problems: stray file `C` (likely a mis-parsed redirect or path in a shell call; it is empty).

### Impact Analysis
- Downstream: other packs reusing NE intents get the fallback lines and sounds; lint in such a pack may warn on `#heavy`/`#single_shot` if none of its enemies on those intents has the tag (EF lint rule) — not exercised here.
- Risks: NE now needs an EF build with `attacks` (plan § Dependencies; release not done) — Likelihood: High if published early.

### Improvements
- Make `runs[28]` (and check `runs[49]`) robust instead of seed-picked (log follow-up).
- Many docs still say "NER" after the rename (25 in `docs/extending.md` on master); this plan's new paragraph follows the house usage, so not a finding against it.

---

## Findings

### Critical (Must Address)
- None.

### Significant (Should Address)
- **S1 `docs/rules.md` § Fighting new bullet** — "the line and sound say which" is false for the heavy and aimed hits it describes (generic lines). → Reword, e.g. "…and the sound says which (and the line, unless it is a heavy blow or aimed shot that lands)" or drop "line". **Patchable before close.**
- **S2 Double thud for enemies without `attacks`** — `combat.json` → `enemy_hit_sound` fallback `{ "do": [ combat_impact ] }` runs with no attack (EF: `else` runs with no attack in progress) and `kit.json` → `on.damaged` plays it again (`!attack.has_hit`). → e.g. guard the rule's fallback with `"when": "attack.has_hit"` (no-attack hits then get the hook's thud, except a knockout blow), or guard the hook with something that is true only outside an enemy turn; update the `damaged` comment accordingly. **Patchable before close** (small data edit + lint/run).

### Minor (Nice to Fix)
- **M1 Stray empty untracked file `C` in the main checkout root** → delete it (not the human's; created during execution). **Patchable before close.**
- **M2 `docs/testing.md`** "The rows seeded 2001 to 2016 test memory…" no longer true for `runs[28]` (10006) → one-clause doc fix naming the reseed and why. **Patchable before close.**
- **M3 Reseed robustness** — `runs[28]` expectation is a per-seed coin flip; `runs[49]` shares it → follow-up (not before close).

### Positive
- Independent re-check of all 46 attacks matched the table exactly.
- The deviation claim (master already flaky at row 28) reproduced seed-for-seed.
- Executor corrected the plan's inaccurate miss wording in `docs/extending.md` and logged it.

---

## Recommendations

**Immediate:** patch S1, S2, M1, M2; re-run lint/run.
**Future:** robust rival rows (M3); EF release before publishing NE; J1 listen.
**Process:** run a `git status` of the main checkout (not only the worktree) at the end of execution when work also happens there.

---

## Final Verdict

**Status:** Accept with Conditions

**Overall Assessment:** Completeness High | Correctness High | Quality High | Value High

**Conditions:**
- [x] S1 docs wording fixed — [2611220401-enemy-attacks-audit-fixes-patch.md](2611220401-enemy-attacks-audit-fixes-patch.md)
- [x] S2 double thud fixed (hit.sounded from enemy_attack replaces the attack.has_hit guard) — [2611220401-enemy-attacks-audit-fixes-patch.md](2611220401-enemy-attacks-audit-fixes-patch.md)
- [x] M1 stray `C` removed from the main checkout — [2611220401-enemy-attacks-audit-fixes-patch.md](2611220401-enemy-attacks-audit-fixes-patch.md) (M2 docs/testing.md also fixed there; M3 stays open)
- [ ] J1 in-game listen by the human after merge

**Sign-off:** Yes, conditionally — all claims verified against artifacts; remaining issues are small and data/doc-only.
