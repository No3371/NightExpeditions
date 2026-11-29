# Patch: HUD Padding — Enemy Range and Armor Keep Their Gap

> **Status:** Complete
> **Author:** Claude Opus 5.5 (agent)
> **Parent:** User
> **Directive:** "patch-projex the range and status of enemies are not padded"
> **Source Plan:** Direct
> **Result:** Success
> **Repos:** NightExpeditions (this doc) | ExpeditionFramework | ButcherHunt — all commits carry `Projex: 2611292158-hud-padding`
> **Related Projex:** 2611291649-per-enemy-distance-walkthrough.md (made range per enemy; padded keys older, from the 0.1.0 port)

---

## Summary

Enemy line `ne_status_enemy` = `{0} {1} {2}/{3}{4}{5}`; optional armor `{4}` and range `{5}` carry their own gap as
leading spaces (`ne_status_armor,  armor {0}`, `ne_status_far,  at range`). Game's `ModLoader.ParseCsvValue` does
`raw.Trim()` before unquoting → every bare leading space dropped → in game the line reads `12/20armor 1close`. Same
loss on log lines: tells (`  ! …`), found items (`  + …`), `ne_drop_nothing`, ButcherHunt's `bh_tell_two_blows`.

Fix: wrap those values in quotes (`ne_status_far,"  at range"`) — trim runs first, then quotes come off, so the spaces
inside survive. EF lint warned on any quoted value ("the game removes them"), so it would have flagged the fix and
never flagged the bug; lint now warns on bare edge spaces and accepts quotes that keep spaces.

Not a column problem: game fonts are proportional (western font + Noto Sans SC/JP/KR, per `TMP_FontAsset` fields in the
decompile), HUD has no width/column/tab-stop feature, and nothing tries to line pieces up across rows. A TMP `<pos=>`
tab stop was rejected: names vary widely (`The Butcher` vs `ポンプ室の番人` vs long English names), `<pos>` never pushes
text right, so a long name would overprint the next column in a narrow panel. Fixed-gap separation reads cleanly in en,
ja, zh with any name length.

---

## Changes

### NightExpeditions — Localization

**Files:** `Localization/en.csv` | `Localization/ja.csv` | `Localization/zh.csv`
**Change Type:** Modified
**What Changed:** 10 keys per locale quoted, text unchanged:
- HUD: `ne_status_far` | `ne_status_close` | `ne_status_armor` | `ne_status_plating`
- Log: `ne_found_item` | `ne_found_credits` | `ne_tell_heavy` | `ne_tell_aim` | `ne_tell_help` | `ne_drop_nothing`

**Why:** HUD keys = the reported bug. Log keys = same defect, authored indent never shown; new lint flags them, and
restoring the written indent beats deleting it. NightExpeditions squash on `master`.

### ButcherHunt — Localization

**Files:** `Localization/en.csv` | `ja.csv` | `zh.csv`
**Change Type:** Modified
**What Changed:** `bh_tell_two_blows` quoted (log tell indent). Butcher's HUD row is NE's line (hunt areas extend
`night_expeditions:night_base`), so it is fixed by the NE change. ButcherHunt `main` `10445fe`.

### ExpeditionFramework — lint + docs

**Files:** `tools/EfSim/Lint.cs` | `tests/Sim/Program.cs` | `docs/text.md` | `docs/testing.md` | `docs/areas.md` | `CHANGELOG.md`
**Change Type:** Modified
**What Changed:**
- `Lint.ParseCsvValue(raw, out quoted, out spaced)`: `spaced` = non-empty value lost edge spaces outside quotes;
  `quoted` now false when the quotes hold edge spaces. `ReadCsv` collects both; `Lint.Run` warns
  `KEY starts or ends with spaces, which the game trims; …`.
- `TestCsvSpaces`: bare leading / trailing spaces trimmed + reported | quoted spaces kept, not reported | quotes that
  only vanish still reported | `"""x"""` not reported | empty value not reported.
- Docs: text.md § The CSV files (trim-before-unquote, quote to keep a gap) + lint list; testing.md lint list;
  areas.md § HUD (row part gap, in-line padding needs quotes, fonts proportional → no columns) and stale
  `enemies.line` cell ("default line marks a close enemy" → states every enemy's distance, per `7d381f3`).
- CHANGELOG § Changed entry.

**Why:** lint read CSVs exactly as the game does but steered authors away from the only way to keep a gap. No HUD
engine change: EF default HUD (`ef_enemy_line_far` / `_close`) puts its ` - ` separators inside the template, so it
never relied on edge spaces. ExpeditionFramework `main` `11a75c5` (rebased onto `5f3ca96`, loaded-ammo return).

---

## Before / After (two enemies, one with an intent and one with armor)

Rows as `RowText` builds them: painted marker span (`> ` / `  `) + 3-space part gap + line; intent row `"    " + label`.

en before:
```
>    The Butcher [##########] 50/50at range
    set for TWO blows
     The Pump Warden [######....] 12/20armor 1close
    poised to strike
```
en after:
```
>    The Butcher [##########] 50/50  at range
    set for TWO blows
     The Pump Warden [######....] 12/20  armor 1  close
    poised to strike
```
ja before:
```
>    肉屋 [##########] 50/50遠距離
    二連撃の構え
     ポンプ室の番人 [######....] 12/20装甲 1近距離
    攻撃態勢
```
ja after:
```
>    肉屋 [##########] 50/50  遠距離
    二連撃の構え
     ポンプ室の番人 [######....] 12/20  装甲 1  近距離
    攻撃態勢
```

---

## Verification

**Method:** EF tests | lint (strict) on EF samples, NE, ButcherHunt `--with` NE | `ef-sim run --digest` before (main
packs) vs after (worktrees), same patched ef-sim; EF sample digests old ef-sim (main archive) vs new | release builds
with absolute `GameManaged` / `ZohApi` / `ZohApi2`, scratch `InstallDir` | ZF ScanCheck on each install.

**Result:**
```
tests/Sim: All checks passed
lint ef_showcase / ef_starter / sample_area: 0 error(s), 0 warning(s)
lint night_expeditions: 0 error(s), 31 warning(s)   (baseline 31: 27 dialogue-quote + 4 zh placeholder, unchanged; 30 new space warnings on master all cleared)
lint butcher_hunt --with NE: 0 error(s), 0 warning(s)   (master under new lint: 3)
EF samples: digests identical (Showcase 8, Starter 1, SampleArea 4)
NE: 82/82 digests changed, outcome tables + checks identical; ef-sim night_expeditions: all checks passed
BH: 25/25 digests changed, tables identical; ef-sim butcher_hunt: all checks passed
build EF / NE / BH Release: 0 warnings, 0 errors
ScanCheck EF / NE / BH: HARD FLAGS: 0 | PENDING: 0 | CAPABILITIES: none
```
Digest changes = log text only (found items and tells regain their indent; these lines land in nearly every run).

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611291649-per-enemy-distance-walkthrough.md | Range shown per enemy via the padded keys | None needed — keys kept, values quoted |

---

## Notes

- NE has no CHANGELOG file; ButcherHunt's CHANGELOG has only an unreleased `Added` section, so the tell indent is
  part of the first release and gets no `Fixed` entry.
- `RowText` (`src/Game/ExpeditionLocation.cs`) skips its 3-space part gap only when the text so far ends with a space,
  but it tests the painted text (`…</color>`), so the `> ` marker always gets the gap too (`>    Name`). Harmless and
  consistent between focused and unfocused rows; left alone (other agent active in `src/Game`).
- ButcherHunt's `bh_caught` ("CAUGHT OPEN") is a player status; NE's `hud` lists only its own `player.*` flags, so the
  status never shows in the hunt's HUD (only the miss log line does). Follow-up for ButcherHunt if wanted.
- In game: open a fight with two enemies, one armored (Pump Warden / any armor 1 enemy) — line should read
  `12/20  armor 1  close`; Butcher row `50/50  at range`; a tell and "found" lines in the log indented by two spaces.
  Check ja and zh too.
