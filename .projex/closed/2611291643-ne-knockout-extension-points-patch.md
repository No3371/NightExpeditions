# Patch: NE knock-out and end-of-night extension points

> **Status:** Complete
> **Author:** Claude Opus 5.5 (projex patch subagent)
> **Parent:** 2611291637-butcher-hunt-addon-execution-audit.md
> **Directive:** Butcher Hunt audit F2/F3/F4 (NE contract gaps): add-on `kits.bh_hunt.on` copies NE `kit.json` `night.on` rules verbatim — (a) end-of-night wound test, (b) full knock-out cost (major wound + `lose_items` per_cell 10 max 90 + `ne_night_kit_lost`), (c) `knocked_out` cue. Expose as shared NE effects NE's `night` kit calls (as `ready_up`); give F3 (`ne_down_soft_boss` on any soft `#human #boss`) an add-on override; document all + F4 ids (`win_cue`, sounds `search_drawer`/`search_metal`/`knocked_out`, text `ne_night_kit_lost`) in `docs/extending.md`. NE changes minimal, digests unchanged; add-on not edited.
> **Source Plan:** Direct (consumer: 2611291504-butcher-hunt-addon-plan.md, ButcherHunt repo)
> **Related Projex:** 2611291504-addon-extension-points-walkthrough.md | 2611291604-night-base-pack-texts-patch.md
> **Result:** Success

---

## Summary

Re-verified F2/F3/F4 against code: add-on `hunt.json` `kits.bh_hunt.on.knocked_out` = NE's two sounds verbatim; `run_end` full-KO branch = NE's `wound major` + `lose_items` verbatim; non-KO branch = NE's wound test verbatim. NE `combat.json` `fighting.on.defeated` says `ne_down_soft_boss` for any `hit.soft && #human && #boss`, no opt-out.

Fix: three shared effects in `kit.json` `effects` (beside `ready_up`), called by NE's own `night` kit; one opt-in enemy tag in `combat.json`. Docs in `docs/extending.md` § An area of your own.

| Name | Call shape | Does |
|---|---|---|
| `night_expeditions:knocked_out_cue` | `{ "night_expeditions:knocked_out_cue": {} }` in `knocked_out` | `debris_impact` + `night_expeditions:knocked_out` (channel `knocked_out`, volume 0.45). No line |
| `night_expeditions:knockout_cost` | `{ "night_expeditions:knockout_cost": {} }` in `run_end` when `run.outcome_knocked_out` | `wound major` + `lose_items {per_cell 10, max 90, night_log ne_night_kit_lost (run.$lost), color 9c3738}`. No `lose_found`, no KO line |
| `night_expeditions:night_end_wound` | `{ "night_expeditions:night_end_wound": {} }` in `run_end` on other endings | `(player.bleeding \|\| player.hp*2 <= player.max_hp) && !game.roll_luck` → `wound minor` |
| enemy tag `own_down_soft` | `"tags": [..., "human", "boss", "own_down_soft"]` + text `<id>_down_soft` (`{0}` = name) in own Localization | soft takedown of that `#human #boss` says `{self}_down_soft` instead of `ne_down_soft_boss`; kill count, drop, `hit.soft` unchanged |

---

## Changes

### Shared effects + night kit calls

**File:** `ExpeditionFramework/kit.json`
**Change Type:** Modified
**What Changed:**
- `effects` (lines 26–49): `knocked_out_cue` (31), `knockout_cost` (39), `night_end_wound` (46), each with rationale comment; lead comment (27–29): one copy shared by night kit + add-on areas, copies drift.
- `kits.night.on.knocked_out` (329–333): two sound entries → `{ "knocked_out_cue": {} }`; `say ne_knocked_out` before, `rival_beat_you` after — order unchanged.
- `kits.night.on.run_end` (335–342): KO branch `lose_found` → `night_log ne_night_knocked_out` → `{ "knockout_cost": {} }`; other branch `{ "night_end_wound": {} }`.

**Why:** add-on calls NE's rules by name instead of copying numbers. Only reorder: KO branch `wound major` moved after `night_log ne_night_knocked_out` so the effect is contiguous. Behaviour-neutral: EF `wound` → `HealthData.ReceiveMajorWound()` (game decompile: sets wound fields + `StoreUIManager.Notify` toast, no `AddNightLog`); in ef-sim `Wound` is a no-op. Night-log line order unchanged (KO line, then kit-lost line).

### Soft boss line override

**File:** `ExpeditionFramework/combat.json`
**Change Type:** Modified
**What Changed:**
- `fighting.on.defeated` comment (435–437): why the override exists; no NE enemy carries the tag.
- `say.cases` (447): new first case `hit.soft && self.#human && self.#boss && self.#own_down_soft` → `{self}_down_soft`, args `self.name`, tone good. Existing `ne_down_soft_boss` case follows unchanged.

**Why:** tag = opt-in, NE enemies never match → NE text/RNG untouched. `{self}` template resolves in enemy's pack (EF 1.2.0, `docs/text.md` § Across packs) → add-on writes the line in its own Localization. No RNG in tag test; `{self}_down` variants path unchanged.

### Add-on docs

**File:** `docs/extending.md`
**Change Type:** Modified
**What Changed:** § An area of your own:
- New bullet "Ending the night" (363–373): the three effects, where to call, what each leaves to the caller (`lose_found`, own KO line), "leave `knockout_cost` out for a lighter knock-out".
- "Shared effects" bullet (374–378): + `night_expeditions:win_cue`.
- New bullet "Sounds and lines" (379–381): `night_expeditions:search_drawer`/`search_metal`/`knocked_out`/`success` by full name; text e.g. `night_expeditions:ne_night_kit_lost`.
- New bullet "A boss knocked out cold" (392–396): `own_down_soft` tag + `<id>_down_soft`.

**Why:** F4 — ids the add-on uses were undocumented NE internals; now contract.

---

## Verification

**Method:** EF `main` (`77d84fd`) `tools/EfSim` Release rebuilt. Baselines on NE `master` `b4de421` (run: worktree pre-edit + main checkout; lint: main checkout), then patched worktree. Add-on cross-check: scratch copy of ButcherHunt worktree `a7f57ff` switched to the new effects + tag (+ en-only `bh_butcher_down_soft`), linted `--strict --with` patched NE; the add-on itself not edited.

**Result:**
```
NE run --runs 4000 --digest --tally: ef-sim night_expeditions: all checks passed
  output 42564 B, SHA256 e17cf39085c9982c… — baseline (worktree pre-edit), baseline (main checkout), patched: byte-identical (cmp)
NE lint: lint night_expeditions: 0 error(s), 31 warning(s) — byte-identical to baseline (main checkout)
tools/matched.py: gate: matched Foundry KO - Annex KO = +3.56 pp, bar +3.0: PASS (exit 0)
tools/rumour_keys.py: missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0 (exit 0)
tools/zoh_members.py <ZohFramework>: 15 lookups … 69 types read, problems: 0 (exit 0)
NE Release build (GameManaged/ZohApi/ZohApi2 absolute, scratch InstallDir): 0 warnings, 0 errors; installed kit.json = source; bin/obj + InstallDir removed
Add-on cross-check (--with patched NE):
  original add-on lint --strict: lint butcher_hunt: 0 error(s), 0 warning(s)
  switched scratch copy lint --strict: lint butcher_hunt: 0 error(s), 2 warning(s)  (only: bh_butcher_down_soft missing in ja.csv / zh.csv — scratch en-only line)
  run --digest --tally: original vs switched: both "all checks passed", byte-identical
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611291637-butcher-hunt-addon-execution-audit.md | Parent (ButcherHunt repo); F2/F3/F4 | None here — other repo; caller relays names |
| 2611291504-butcher-hunt-addon-plan.md | Consumer (ButcherHunt repo) | None — its executor switches to the effects |
| 2611291504-addon-extension-points-walkthrough.md | Introduced `ready_up` pattern | Follow-up header line |

---

## Notes

- `knockout_cost` excludes `lose_found` and the KO night-log line on purpose: add-on keeps its own rescue line and its lighter default (`bh_full_knockout` 0: minor wound only) — it calls `knockout_cost` only under its full-KO setting.
- `knocked_out_cue` excludes `say` and `rival_beat_you`: add-on says `bh_knocked_out`; Kade's beat is NE-night story.
- Add-on switch (for its executor): `knocked_out` → `say bh_knocked_out` + `night_expeditions:knocked_out_cue`; full-KO branch → `night_expeditions:knockout_cost`; non-KO wound → `night_expeditions:night_end_wound`; `bh_butcher` tags + `own_down_soft` and `bh_butcher_down_soft` in en/ja/zh (lint warns per missing locale).
