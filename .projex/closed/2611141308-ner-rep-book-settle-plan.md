# NER Reputation Settle → One `rep_book` Shared Effect

> **Status:** Complete
> **Author:** Claude Opus 5.5 (plan step)
> **Parent:** 2611140500-authoring-language-text-params-hit-context-proposal.md
> **Source:** 2611140500-authoring-language-text-params-hit-context-proposal.md (EF `.projex/`; accepted 2026-11-14, § C1 NER result, § Balance-Proof Bar, Open Questions "Missing-sign lines")
> **Related Projex:** 2611140627-text-params-and-sim-digest-walkthrough.md (EF; C1 + `--digest` landed, digest baseline `digest2`) | 2611140627-text-params-and-sim-digest-plan.md (EF) | 2611140800-text-params-audit-fixes-patch.md (EF; digest widened) | 2611140152-ef-ner-next-steps-proposal.md (NER; track C origin) | 2611140220-ner-rep-week-intel-sim-rows-walkthrough.md (NER; rep/week rows this proof leans on)
> **Worktree:** Yes
> **Log:** 2611141308-ner-rep-book-settle-log.md
> **Completed:** 2026-11-14
> **Walkthrough:** 2611141353-ner-rep-book-settle-walkthrough.md
> **Baseline:** EF `main` @ `2bf64dc` (C1 text params + `ef-sim run --digest`), NER `master` @ `1277ab0`. Proof files in the orchestrator's session scratchpad (`<S>` below; absolute path supplied by the orchestrator, not recorded here): `<S>/c-proof/base/NER-lint.txt`, `<S>/c-proof/base/NER-run.txt`, `<S>/c-proof/digest2/NER-digest-base.txt`.

---

## Summary

Fold NER's five per-faction reputation settle blocks (`kit.json` `run_end`, 39 lines) into five one-line calls of a new text-param shared effect `rep_book` (`rules.json`, beside `rep_settle`). Every faction then books both signs, so the "missing sign is silently dropped" trap is gone; the two text lines no night can show yet (`ne_rep_down_upper`, `ne_rep_up_revolution`) are added to `en.csv`/`zh.csv` with the human-approved drafted wording. Pure refactor: accepted only on identical lint, byte-identical `run` stdout and identical `--digest` lines vs baseline. No noise-band fallback.

**Scope:** NER data only: `ExpeditionFramework/kit.json`, `ExpeditionFramework/rules.json`, `Localization/en.csv`, `Localization/zh.csv`, `README.md`. No EF change, no C2 (`run.soft`), no `sim.json` change.
**Estimated Changes:** 5 files; 1 shared effect added, 5 settle blocks replaced, 1 week-reset line added, 2 loc lines × 2 files, 1 README sentence.

**Pre-checked (planning probe, scratch copy of NER `1277ab0` + these exact edits, EF `2bf64dc`):** lint `--strict` 0/0, `run` byte-identical, digest identical; intermediate lint states as stated per step (Notes § Planning probe).

---

## Objective

### Problem / Gap / Need
- `kit.json` `run_end` (`:242-280`) repeats the settle 5× (`rep_settle` call + per-faction gain/loss tail). Upper has a gain tail only, revolution a loss tail only; comment `:269-271` warns a new source of the missing sign "needs its own block, or it is dropped". Root cause (faction / var / text key are compile-time literals) is fixed in EF by C1 text params (`2bf64dc`).
- Each block differs only in `n`, `home` and four literals (faction id, `memory.rep_gain_<short>`, `ne_rep_up_<short>` / `ne_rep_down_<short>`, `game.rep.<faction>`).

### Success Criteria
- [ ] SC1 `kit.json` `run_end` settles through exactly 5 `rep_book` calls, in today's order (lower, black, security, upper, revolution); no direct `rep_settle` call remains in `kit.json`.
- [ ] SC2 `rules.json` defines `rep_book` (`$faction`, `$short`, `n`, `home`) whose body is `rep_settle` + gain branch + loss branch, both branches for every faction.
- [ ] SC3 `ne_rep_down_upper` and `ne_rep_up_revolution` exist in `en.csv` and `zh.csv` with the approved wording, beside the other `ne_rep_` lines (10 `ne_rep_` keys per file).
- [ ] SC4 Week reset also clears `memory.rep_gain_revolution`.
- [ ] SC5 `ef-sim lint <NER> --strict` output identical to `<S>/c-proof/base/NER-lint.txt` (0 error(s), 0 warning(s)).
- [ ] SC6 `ef-sim run <NER>` stdout byte-identical to `<S>/c-proof/base/NER-run.txt`.
- [ ] SC7 `ef-sim run <NER> --digest` `digest` lines identical to `<S>/c-proof/digest2/NER-digest-base.txt` (39 lines).
- [ ] SC8 The bar can see this refactor go wrong: a one-word wrong-faction mutation of the refactored pack changes the digest.
- [ ] SC9 README save-variable list names `memory.rep_gain_revolution`; nothing else in README changes.
- [ ] SC10 Only the 5 scoped files change (plus this plan's projex docs); NER csproj never built (no `bin/`/`obj/` in the worktree); untracked idea docs in NER `.projex/` untouched.

### Out of Scope
- C2 hit context / `run.soft` (`combat.json`, `enemies.json`) — own EF plan + NER patch later.
- C3 `event.*` resets (`events.json`).
- `rival_outcome` / `claimant` enum plumbing in `rules.json` (proposal "list only").
- Any balance change; any `sim.json` row; any EF code/doc change; Showcase/Starter (no EF change → unaffected).
- The `rep_settle` body and its comment (`rules.json:360-388`) — untouched.
- Untracked idea/eval docs in NER `.projex/` (stale; never edit, stage or commit).

---

## Context

### Current State
- `rules.json:370-388` `rep_settle` (params `n`, `home`, `spent`, `cur`; numeric-only → compile-once path): sets `run.rep_out = 0`; if `arg.n != 0`, rolls `dice(1,100)` vs chance, then `dice(1,51)` for amount; `rep_out = clamp(arg.n * (74 + d) / 100, -150, 150)`; a positive result is capped by `arg.cur` and `200 - arg.spent`. `arg.spent` is read only for `arg.n > 0` (chance term) and `rep_out > 0` (cap).
- `kit.json:235-241` week reset (`game.day / 7 != memory.rep_week`): sets `rep_week`, clears `rep_gain_lower|black|security|upper`.
- `kit.json:242-280` five blocks:

| # | faction | short | n | home | spent | tails |
|---|---|---|---|---|---|---|
| 1 | `lower_level` | lower | `25 * run.ledger_mercy - 25 * run.rep_robbed` | `run.turf_lower ? 15 : 0` | `memory.rep_gain_lower` | gain + loss |
| 2 | `black_market` | black | `25 * run.rep_paid - (run.peddler_robbed ? 100 : 0)` | `run.rep_peddler ? 20 : 0` | `memory.rep_gain_black` | gain + loss |
| 3 | `security` | security | `run.turf_security ? (run.cleared ? 50 : 0) + (run.subdued > 0 && run.kills_human == 0 ? 25 : 0) - (run.ledger_noise >= 12 ? 75 : 0) : 0` | `run.turf_security ? 15 : 0` | `memory.rep_gain_security` | gain + loss |
| 4 | `upper_level` | upper | `run.turf_upper && run.cleared ? 50 : 0` | `run.turf_upper ? 15 : 0` | `memory.rep_gain_upper` | gain only |
| 5 | `revolution` | revolution | `run.cleared && run.rep_rev_boss ? -50 : 0` | `run.turf_upper ? 15 : 0` | literal `0` | loss only |

  Gain tail: `add memory.rep_gain_<short> += run.rep_out`, then `reputation` (`faction`, `value_x100: run.rep_out`, `night_log: ne_rep_up_<short>`, args `["run.$rep"]`). Loss tail: `reputation` with `ne_rep_down_<short>`. Comments: `:250-251` (black: paid, not debts), `:260` (security clean work), `:269-271` (sign trap).
- `kit.json:281` `memory.rep_last_area = run.area_no` after all settles.
- EF C1 (`docs/packs.md` § Text parameters): `$NAME` param, default `""` = required; `{arg.$NAME}` filled into body string values at load, per call site; value `[a-z0-9_]+`; lint checks the filled faction/var/key per call; an uncalled text-param effect warns.
- `Localization/en.csv:881-889`, `zh.csv:881-889`: header comment + 8 `ne_rep_` lines (CRLF; zh UTF-8 without BOM). Lint (`tools/EfSim/Lint.cs` `ParityProblems`) checks every csv against `en.csv` for keys and placeholders.
- `README.md:104-156` "The city hears": player-facing rules (unchanged by this plan) + save variables `:154-156`.

### Why identical output holds (balance-neutral by construction)
1. **Same effect order, same RNG draws.** Each `rep_book` call runs `rep_settle` (unchanged; all `dice` live there) then its gain `if`, then its loss `if` — the order of today's blocks. `rep_book` args `n`/`home` are evaluated at the call, exactly when today's `rep_settle` args are; nothing runs in between. Calls stay in order lower → black → security → upper → revolution, after the week reset and before `rep_last_area`.
2. **New branches can't fire.** `sign(run.rep_out) ∈ {0, sign(n)}` (`clamp(n * (74+d) / 100)` with `74+d > 0`; the cap only lowers a positive value toward 0). Upper `n ∈ {0, 50}` → loss branch never true; revolution `n ∈ {0, -50}` → gain branch never true. The two new `if` conditions read `run.rep_out` only (no side effects, no RNG).
3. **Revolution `spent`** goes from literal `0` to `memory.rep_gain_revolution`. `rep_settle` reads `spent` only when `n > 0` or `rep_out > 0`; revolution has neither. The var is never written non-zero (its only `add` is in the unreachable gain branch). The digest records end memory with 0 ≡ absent, so the added week-reset `set … 0` is invisible.
4. **New text keys** are compiled (per call site) but never rendered, so night-log output is unchanged; they must exist or lint fails (`missing text`).

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/rules.json` | Shared effects (`rep_settle` at `:370-388`) | Add `rep_book` after `rep_settle` |
| `ExpeditionFramework/kit.json` | `run_end` hook: week reset + settle | Reset +1 line; 39-line settle → 5 `rep_book` calls + kept comments |
| `Localization/en.csv` | English text | +2 lines after `ne_rep_up_upper` |
| `Localization/zh.csv` | Chinese text (parity-checked) | +2 lines, same place |
| `README.md` | Design record | Save-variable sentence `:154-156` names `memory.rep_gain_revolution` |

### Dependencies
- **Requires:** EF `main` @ `2bf64dc` (C1 text params + `--digest`, plus audit-fix patch) — merged. Baselines captured at EF `2bf64dc` / NER `1277ab0`.
- **Blocks:** EF C2 hit-context plan proves against this plan's resulting NER (its own baseline after this lands).

### Constraints
- Never build NER's (or EF's game) csproj — it installs into the live game. Only `dotnet build|run` naming `tools/EfSim`.
- Run every gate from the EF checkout (`main` @ `2bf64dc`, `src/` and `tools/` clean); EF is a separate repo and is not modified.
- Bar is strict (human, 2026-11-14 "Accept it"): identical lint, byte-identical `run` stdout, identical digest lines. No noise band, no re-baselining. If identity cannot be reached while keeping effect order and RNG use, **stop and escalate** (see Rollback / Notes) — never loosen the bar.
- Source hygiene (SKILL.md § Source Hygiene): JSON comments name no projex doc; present tense; rationale names the rejected alternative.
- Untracked NER `.projex/` idea docs: never touched.
- CSV files keep CRLF; `zh.csv` stays UTF-8 without BOM.

### Assumptions
- A1 Baseline files still reproduce at EF `2bf64dc` / NER `1277ab0` from the worktree path (step 0 proves; ef-sim output contains no pack path, pack id comes from `manifest.xml` `<ID>`).
- A2 `run.$rep` in a `rep_book` body is not treated as a text-param placeholder (only `{arg.$…}` / `arg.$…` are) — planning probe lint 0/0 confirms.
- A3 `rep_book`'s nested call into numeric `rep_settle` evaluates `rep_settle` args in `rep_book`'s scope with the same values (planning probe digest; step 5 proves).

### Impact Analysis
- **Direct:** `kit.json` `run_end`, `rules.json` effects, two csv files, README.
- **Adjacent:** `sim.json` rows reading `rep_gain_*`, `rep_week`, `rep_last_area`, reputation (2005, 2007, 2008, 2011, 2013–2016) — unchanged expectations, must still pass (part of `run` stdout check lines).
- **Downstream:** in-game reputation via the same `reputation` builtin; night-log lines unchanged. EF C2 plan baselines on the post-plan NER.

---

## Implementation

### Overview
Step 0 proves the baseline in the fresh worktree. Steps 1–4 edit data; lint passes only after step 3 (by design: step 1 leaves `rep_book` uncalled → 1 warning; step 2 adds two keys not yet in csv → 2 errors). Step 5 runs the full bar plus a mutation probe. All gate commands run from the EF checkout with these shell variables (Git Bash):

```bash
cd <EF checkout>                       # ../ExpeditionFramework relative to the NER repo root
S="<orchestrator session scratchpad>"  # absolute; holds c-proof/
W="<NER work-root>"                    # the worktree path projex-worktree reported
O="$S/c-proof/rep-book"; mkdir -p "$O"
SIM="dotnet run -c Release --no-build --project tools/EfSim --"
```

Compare with `cmp` (bytewise; CRLF-safe). Extract digest lines with `grep -aU` (Git Bash `grep` strips CR without `-U`).

### Step 0: Preflight + Baseline Reproduction

**Objective:** Prove the baselines still hold at the current commits, from the worktree path, before any edit.
**Confidence:** High
**Depends on:** None

**Files:** none (scratch only).

**Changes:**

```bash
git -C <EF checkout> rev-parse --short HEAD          # expect 2bf64dc
git -C <EF checkout> status --porcelain -- src tools # expect empty
git -C "$W" rev-parse --short HEAD                   # expect 1277ab0 (or the plan-commit child of 1277ab0 with no data diff)
git -C "$W" diff --name-only 1277ab0 HEAD -- ExpeditionFramework Localization README.md sim.json manifest.xml  # expect empty
dotnet build -c Release tools/EfSim                  # EfSim only
$SIM lint "$W" --strict > "$O/s0-lint.txt";  cmp "$O/s0-lint.txt" "$S/c-proof/base/NER-lint.txt" && echo "S0 lint ok"
$SIM run  "$W"          > "$O/s0-run.txt";   cmp "$O/s0-run.txt"  "$S/c-proof/base/NER-run.txt"  && echo "S0 run ok"
$SIM run  "$W" --digest > "$O/s0-d.txt"
grep -aU '^digest ' "$O/s0-d.txt" > "$O/s0-digest.txt"; cmp "$O/s0-digest.txt" "$S/c-proof/digest2/NER-digest-base.txt" && echo "S0 digest ok"
```

**Rationale:** The worktree is a new path; a baseline that reproduces there rules out path or environment drift before the refactor is judged.

**Verification:** V0a, V0b, V0c, V0d.

**If this fails:** Do not edit. Baseline drift is not this plan's to fix: set Status `Blocked`, record which file differs (`cmp` first byte + `diff` of the differing lines) and hand back to the orchestrator. Never re-baseline from the worktree.

---

### Step 1: Add `rep_book` to `rules.json`

**Objective:** One shared effect that settles and books one faction, both signs.
**Confidence:** High (probe-linted)
**Depends on:** Step 0

**Files:**
- `ExpeditionFramework/rules.json`

**Changes:** insert directly after the `rep_settle` entry's closing `},` (`:388`), before the blank line and the `spare` comment (`:390`). Indentation as surrounding entries (4 spaces for the key).

```jsonc
// Before (rules.json:385-390):
          ] } }
        ] } }
      ]
    },

    // What someone who gave up hands over to walk away. The surrendered enemy is self.

// After:
          ] } }
        ] } }
      ]
    },

    // One faction's night settle: rep_settle, then the gain, booked into this week's memory.rep_gain_<short>, or the
    // loss, each with its own night log line, ne_rep_up_<short> or ne_rep_down_<short>. Every faction books both signs,
    // even one no night gives today (nothing costs the upper level or pleases the revolution): settle blocks written
    // per faction left the unused sign out, and a new source of it was silently dropped. $faction is the game's faction
    // id; $short names the budget variable and the two text keys.
    "rep_book": {
      "params": { "$faction": "", "$short": "", "n": 0, "home": 0 },
      "do": [
        { "rep_settle": { "n": "arg.n", "home": "arg.home", "spent": "memory.rep_gain_{arg.$short}", "cur": "game.rep.{arg.$faction}" } },
        { "if": { "when": "run.rep_out > 0", "then": [
          { "add": { "var": "memory.rep_gain_{arg.$short}", "value": "run.rep_out" } },
          { "reputation": { "faction": "{arg.$faction}", "value_x100": "run.rep_out", "night_log": { "text": "ne_rep_up_{arg.$short}", "args": ["run.$rep"] } } }
        ] } },
        { "if": { "when": "run.rep_out < 0", "then": [
          { "reputation": { "faction": "{arg.$faction}", "value_x100": "run.rep_out", "night_log": { "text": "ne_rep_down_{arg.$short}", "args": ["run.$rep"] } } }
        ] } }
      ]
    },

    // What someone who gave up hands over to walk away. The surrendered enemy is self.
```

**Rationale:** Body copies today's tails verbatim with literals replaced by `{arg.$faction}` / `{arg.$short}`, so each filled call site compiles to today's block (plus the missing-sign branch). `$faction`/`$short` default `""` = required (no bare form). Kept separate from `rep_settle` rather than merged into it: `rep_settle` stays numeric-only on the compile-once path, and its RNG body is untouched.

**Verification:** V1 (intermediate): `$SIM lint "$W" --strict` prints exactly one `WARN …rules.json.effects.rep_book: never called…` and `0 error(s), 1 warning(s)`.

**If this fails:** `git -C "$W" checkout -- ExpeditionFramework/rules.json`; recheck JSON placement (comma after `rep_settle`'s `}`).

---

### Step 2: Fold the five settle blocks in `kit.json`; extend the week reset

**Objective:** Replace `kit.json:242-280` with five `rep_book` calls; reset the revolution budget weekly.
**Confidence:** High (probe-linted)
**Depends on:** Step 1
**Verify-Projex:** Encouraged

**Files:**
- `ExpeditionFramework/kit.json`

**Changes:**

(a) Week reset, `:240`:

```jsonc
// Before:
            { "set": { "var": "memory.rep_gain_upper", "value": 0 } }
          ] } },

// After:
            { "set": { "var": "memory.rep_gain_upper", "value": 0 } },
            { "set": { "var": "memory.rep_gain_revolution", "value": 0 } }
          ] } },
```

(b) Settle, `:242-280` (everything from the lower `rep_settle` line through the revolution loss `] } },`), replaced by (10-space indent as today):

```jsonc
          { "rep_book": { "$faction": "lower_level", "$short": "lower", "n": "25 * run.ledger_mercy - 25 * run.rep_robbed", "home": "run.turf_lower ? 15 : 0" } },
          // Black market gains count what you paid (bribes, smokes), not run.ledger_debts: the ledger also books a debt when a
          // claimant comes for what you stole, and that read as "dealt straight" for being caught.
          { "rep_book": { "$faction": "black_market", "$short": "black", "n": "25 * run.rep_paid - (run.peddler_robbed ? 100 : 0)", "home": "run.rep_peddler ? 20 : 0" } },
          // Security also likes clean work: someone put down and left alive (run.subdued), and nobody killed, adds 25 once a night.
          { "rep_book": { "$faction": "security", "$short": "security", "n": "run.turf_security ? (run.cleared ? 50 : 0) + (run.subdued > 0 && run.kills_human == 0 ? 25 : 0) - (run.ledger_noise >= 12 ? 75 : 0) : 0", "home": "run.turf_security ? 15 : 0" } },
          { "rep_book": { "$faction": "upper_level", "$short": "upper", "n": "run.turf_upper && run.cleared ? 50 : 0", "home": "run.turf_upper ? 15 : 0" } },
          { "rep_book": { "$faction": "revolution", "$short": "revolution", "n": "run.cleared && run.rep_rev_boss ? -50 : 0", "home": "run.turf_upper ? 15 : 0" } },
```

The `memory.rep_last_area` line (`:281`) and the comment block `:231-234` stay as they are. The sign-trap comment (`:269-271`) is deleted: the trap no longer exists, and `rep_book`'s comment states why both signs are always booked.

**Rationale:** `n`/`home` copied character for character from today's calls (table in Context). Order kept. Revolution reset keeps "a new week clears every budget" true now that revolution has a budget var (proposal § C1 NER result); it writes 0, which the digest treats as absent.

**Verification:** V2 (intermediate): `$SIM lint "$W" --strict` errors are exactly `missing text night_expeditions_reborn:ne_rep_down_upper` and `missing text night_expeditions_reborn:ne_rep_up_revolution`, `2 error(s), 0 warning(s)` — proves every call site compiled both branches. V5a–V5d (structure).

**If this fails:** `git -C "$W" checkout -- ExpeditionFramework/kit.json`; diff each `n`/`home` against the Context table.

---

### Step 3: Add the two missing-sign lines to `en.csv` and `zh.csv`

**Objective:** Lines for `ne_rep_down_upper` and `ne_rep_up_revolution`, wording approved via "Agent drafts them".
**Confidence:** High
**Depends on:** Step 2
**Do-Projex:** Encouraged

**Files:**
- `Localization/en.csv`
- `Localization/zh.csv`

**Changes:** insert two lines between `ne_rep_up_upper` (`:888`) and `ne_rep_down_revolution` (`:889`), so each faction's up/down pair sits together. CRLF endings; no BOM added to `zh.csv`.

```csv
// Before (en.csv:888-889):
ne_rep_up_upper,The plant's owners heard who cleared their floor. ({0})
ne_rep_down_revolution,The crews who took the plant heard what you did to theirs. ({0})

// After:
ne_rep_up_upper,The plant's owners heard who cleared their floor. ({0})
ne_rep_down_upper,The plant's owners heard whose side you took on their floor. ({0})
ne_rep_up_revolution,The crews who took the plant heard you did right by theirs. ({0})
ne_rep_down_revolution,The crews who took the plant heard what you did to theirs. ({0})
```

```csv
// Before (zh.csv:888-889):
ne_rep_up_upper,铸造厂的老板们听说了是谁清空了他们的车间。（{0}）
ne_rep_down_revolution,占领铸造厂的工人们听说了你对他们的人做了什么。（{0}）

// After:
ne_rep_up_upper,铸造厂的老板们听说了是谁清空了他们的车间。（{0}）
ne_rep_down_upper,铸造厂的老板们听说了你在他们车间里站在哪一边。（{0}）
ne_rep_up_revolution,占领铸造厂的工人们听说你对他们的人够意思。（{0}）
ne_rep_down_revolution,占领铸造厂的工人们听说了你对他们的人做了什么。（{0}）
```

**Rationale:** Text verbatim from the proposal's Open Questions (human: "Agent drafts them"). No ASCII comma in any value, so no CSV quoting. Lint `missing text` and csv parity (keys + `{0}` placeholder) both demand these.

**Verification:** V3 (lint 0/0 identical), V5e, V5f.

**If this fails:** `git -C "$W" checkout -- Localization/en.csv Localization/zh.csv`; check line endings (`file` reports `CRLF`) and that no BOM appeared (`head -c 3 zh.csv | xxd` starts `23 20` = `# `).

---

### Step 4: README save-variable list

**Objective:** README names the revolution's budget var now that the settle has one.
**Confidence:** High
**Depends on:** Step 2
**Do-Projex:** Encouraged

**Files:**
- `README.md`

**Changes:** `:154-156` (keep line wrapping ≤ 120 chars as the file does):

```markdown
<!-- Before -->
At a standing of 0 nothing here changes a night. Your save keeps the weekly budget in `memory.rep_week`,
`memory.rep_gain_lower`, `memory.rep_gain_black`, `memory.rep_gain_security` and `memory.rep_gain_upper` (gains this
week, in hundredths), and the last night's area in `memory.rep_last_area` (1 Sump, 2 Annex, 3 Foundry).

<!-- After -->
At a standing of 0 nothing here changes a night. Your save keeps the weekly budget in `memory.rep_week`,
`memory.rep_gain_lower`, `memory.rep_gain_black`, `memory.rep_gain_security`, `memory.rep_gain_upper` and
`memory.rep_gain_revolution` (gains this week, in hundredths; the revolution's stays 0, since no night pleases it), and
the last night's area in `memory.rep_last_area` (1 Sump, 2 Annex, 3 Foundry).
```

**Rationale:** The README's player-facing rules (table, chances, budgets, "Each change logs its own night log line") are unchanged by a pure refactor; only the save-variable list gains a name. The README never described the five-block code shape, so nothing else needs editing.

**Verification:** V5g; judgment J1.

**If this fails:** `git -C "$W" checkout -- README.md`.

---

### Step 5: Full Balance-Proof Bar + Mutation Probe

**Objective:** Prove SC5–SC8, SC10 against the committed baselines.
**Confidence:** High (see Notes § Planning probe)
**Depends on:** Steps 1–4 committed in the worktree
**Verify-Projex:** Encouraged

**Files:** none (scratch only).

**Changes:**

```bash
$SIM lint "$W" --strict > "$O/lint.txt"; cmp "$O/lint.txt" "$S/c-proof/base/NER-lint.txt" && echo "lint ok"
$SIM run  "$W"          > "$O/run.txt";  cmp "$O/run.txt"  "$S/c-proof/base/NER-run.txt"  && echo "run ok"
$SIM run  "$W" --digest > "$O/d.txt"
grep -aU '^digest ' "$O/d.txt" > "$O/digest.txt"
cmp "$O/digest.txt" "$S/c-proof/digest2/NER-digest-base.txt" && echo "digest ok"
grep -aUv '^digest ' "$O/d.txt" | cmp - "$O/run.txt" && echo "digest run == plain run"
# Mutation probe: scratch copy of the committed worktree, lower call booked to the wrong faction.
M="$O/mut"; rm -rf "$M"; mkdir -p "$M"; git -C "$W" archive HEAD | tar -x -C "$M"
sed -i 's/"\$faction": "lower_level"/"$faction": "upper_level"/' "$M/ExpeditionFramework/kit.json"
grep -c '"\$faction": "upper_level"' "$M/ExpeditionFramework/kit.json"   # expect 2
$SIM run "$M" --digest | grep -aU '^digest ' > "$O/mut-digest.txt"
cmp -s "$O/mut-digest.txt" "$S/c-proof/digest2/NER-digest-base.txt" && echo "MUTATION NOT DETECTED" || echo "mutation: digest differs"
rm -rf "$M"
```

**Rationale:** Bar items 1–3 of the accepted Balance-Proof Bar for NER (item 4, Showcase/Starter + `tests/Sim`, guards EF engine changes; this plan changes no EF code). The mutation shows the bar is sensitive to the failure the table alone misses (proposal § Balance-Proof Bar: wrong faction, right amount). Runtime ≈ 8 min (two NER runs + one mutant).

**Verification:** V3, V4a, V4b, V4c, V6, V7, V8.

**If this fails:** see Rollback § Escalation. A diff in lint/run/digest is a bug in steps 1–3 until proven otherwise: diff the refactored call sites against the Context table, check `$short`/`$faction` spellings (lint catches unknown faction/var/key, not a swapped valid one). If the only way to identity changes effect order or RNG use, stop and escalate.

---

## Verification Plan

> Commands run from the EF checkout with `S`, `W`, `O`, `SIM` as in Implementation § Overview.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V0a | Step 0 | `git -C <EF> rev-parse --short HEAD`; `git -C <EF> status --porcelain -- src tools` | `2bf64dc`; empty | proving against the wrong engine |
| V0b | Step 0, A1 | Step 0 lint `cmp` | `S0 lint ok` | lint baseline drift |
| V0c | Step 0, A1 | Step 0 run `cmp` | `S0 run ok` | run baseline drift / path dependence |
| V0d | Step 0, A1 | Step 0 digest `cmp` | `S0 digest ok` | digest baseline drift |
| V1 | Step 1 | `$SIM lint "$W" --strict` | exactly 1 WARN line matching `rules\.json\.effects\.rep_book: never called`; last line `lint night_expeditions_reborn: 0 error(s), 1 warning(s)` | malformed `rep_book` (would add errors) |
| V2 | Step 2, SC2 | `$SIM lint "$W" --strict` | exactly `ERROR missing text night_expeditions_reborn:ne_rep_down_upper` and `ERROR missing text night_expeditions_reborn:ne_rep_up_revolution`; last line `… 2 error(s), 0 warning(s)` | bad faction/var/key at a call site; branch not compiled |
| V3 | SC3, SC5 | Step 5 lint `cmp` | `lint ok` (`0 error(s), 0 warning(s)`) | missing key, csv parity/placeholder note |
| V4a | SC6 | Step 5 run `cmp` | `run ok` | table/WARN/check-line change (sim rows, RNG shift in carried rows) |
| V4b | SC7 | Step 5 digest `cmp` | `digest ok`; `wc -l < "$O/digest.txt"` = 39 | wrong faction/amount/budget/night-log text, RNG order |
| V4c | SC7 | Step 5 `digest run == plain run` | printed | digest run perturbing the table |
| V5a | SC1 | `grep -c '"rep_book"' "$W/ExpeditionFramework/kit.json"` | `5` | missing/duplicated call |
| V5b | SC1 | `grep -c '"rep_settle"' "$W/ExpeditionFramework/kit.json"` | `0` | leftover direct settle |
| V5c | SC1 | `grep -o '"\$short": "[a-z]*"' "$W/ExpeditionFramework/kit.json" \| tr '\n' ' '` | `"$short": "lower" "$short": "black" "$short": "security" "$short": "upper" "$short": "revolution" ` | order changed |
| V5d | SC4 | `grep -c 'memory.rep_gain_revolution", "value": 0' "$W/ExpeditionFramework/kit.json"` | `1` | reset line missing |
| V5e | SC3 | `grep -c '^ne_rep_' "$W/Localization/en.csv"`; same for `zh.csv` | `10`; `10` | line missing in one file |
| V5f | SC3 | `grep -n '^ne_rep_\(up\|down\)_\(upper\|revolution\)' "$W/Localization/en.csv" \| cut -d, -f1` | `888:ne_rep_up_upper` `889:ne_rep_down_upper` `890:ne_rep_up_revolution` `891:ne_rep_down_revolution` (same for zh) | wrong placement |
| V5g | SC9 | `grep -c 'memory.rep_gain_revolution' "$W/README.md"` | `1` | README not updated |
| V6 | SC8 | Step 5 mutation probe | `grep -c` prints `2`; then `mutation: digest differs` | a bar blind to wrong-faction booking |
| V7 | SC10 | `git -C "$W" diff --name-only 1277ab0 HEAD \| grep -v '^\.projex/'` | exactly `ExpeditionFramework/kit.json` `ExpeditionFramework/rules.json` `Localization/en.csv` `Localization/zh.csv` `README.md` | scope creep (`sim.json`, `combat.json`, …) |
| V8 | SC10 | `test ! -e "$W/bin" && test ! -e "$W/obj" && echo clean`; `git -C <NER repo-root> status --porcelain -- .projex` | `clean`; the same 5 `??` idea/eval docs as before execution, no `M`/`D` | csproj built; idea docs touched |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 README sentence reads naturally and claims nothing new about play | SC9, Step 4 | prose quality |
| J2 New JSON comments follow Source Hygiene (no projex refs, present tense, rationale names the rejected per-faction blocks) | Step 1, 2 | rule application to prose |
| J3 Every `dotnet` command in the execution log names `tools/EfSim` only | SC10 | log review; V8 only sees default `bin/`/`obj/` output dirs |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| SC1 five calls, order kept | V5a, V5b, V5c | 5 / 0 / order lower→revolution |
| SC2 `rep_book` both branches | V1, V2 | 1 warning then exactly the 2 missing-text errors |
| SC3 two lines, both csv | V3, V5e, V5f | lint 0/0; 10 keys; lines 888–891 |
| SC4 revolution weekly reset | V5d | 1 |
| SC5 lint identical | V3 | `lint ok` |
| SC6 run byte-identical | V4a | `run ok` |
| SC7 digest identical | V4b, V4c | `digest ok`, 39 lines, digest run == plain |
| SC8 bar sees wrong faction | V6 | `mutation: digest differs` |
| SC9 README | V5g, J1 | 1 match; reads right |
| SC10 scope + no csproj + idea docs | V7, V8, J3 | 5 files; clean; docs untouched |

---

## Rollback Plan

Per-step rollback is in each step. Whole plan:

1. Abandon the execution branch with `projex-abandon` (`--worktree`); `master` stays at the plan commit, NER data at `1277ab0` state.
2. Remove `<S>/c-proof/rep-book/` (scratch).

**Escalation (strict bar):** if V4a/V4b differ and the cause is not a transcription slip in steps 1–3, do **not** re-baseline, widen the bar or change `rep_settle`/effect order to force a match. Set Status `Escalated`, record the first differing row (digest line index → `sim.json` row), the diff, and the hypothesis, and hand back to the orchestrator for the human.

---

## Notes

### Planning probe
Scratch copy of NER `1277ab0` (git archive) with steps 1–3 applied by script, against EF `2bf64dc` (EfSim built from the EF checkout): lint stage 1 → `0 error(s), 1 warning(s)` (uncalled `rep_book`); stage 2 → exactly the 2 `missing text` errors; stage 3 → `0 error(s), 0 warning(s)`, exit 0. Run/digest on the stage-3 copy: `run` stdout byte-identical to `c-proof/base/NER-run.txt`; digest lines identical to `c-proof/digest2/NER-digest-base.txt`; digest run minus digest lines == plain. V5a–V5f also pass on that copy. The mutation probe (V6) was not run in planning. The probe was scratch-only; it proves feasibility, and execution must still produce its own evidence.

### Decisions not settled by the proposal
- `rep_book` lives in `rules.json` directly after `rep_settle` (proposal Impact names `rules.json`, not the position).
- Param order `$faction, $short, n, home`; both text params required (`""`), so no bare-form call.
- `$short` = existing suffixes (`lower`, `black`, `security`, `upper`, `revolution`), so every existing key/var name is unchanged.
- Week-reset `rep_gain_revolution` line included (proposal § C1 NER result + Next Steps 2), though the orchestrator scope listed only fold + lines + README: it belongs to the fold (the folded body writes that var) and is digest-invisible.
- Black/security rationale comments kept above their calls; the sign-trap comment replaced by `rep_book`'s own comment.
- New csv lines placed between `ne_rep_up_upper` and `ne_rep_down_revolution` (faction pairs together).
- README: one sentence (save variables); the rest describes play, which does not change.
- Showcase/Starter and `tests/Sim` (bar item 4) not rerun: no EF code changes.
- Added mutation probe V6 (EF walkthrough insight: a proof tool needs its own mutation test).

### Risks
- Swapped-but-valid `$short`/`$faction` (lint can't see it): V4b + V6 catch.
- Worktree under NER folder holds a second `manifest.xml` while it exists: game loads mods via the csproj install, not this folder; worktree removed at close.
- CSV edit tool rewrites line endings or adds BOM: Step 3 check; V3 parity would also flag a broken key.

### Open Questions
None.
