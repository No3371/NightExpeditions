# Patch: Clean Docs Scope and Currency

> **Status:** Complete
> **Author:** Antigravity
> **Parent:** User
> **Directive:** Cross-mod documentation audit & patch for `NightExpeditions` against the `ZohFramework` bar (factual accuracy, no changelog baggage, strict scope/audience split, link/anchor integrity) → `patch-projex`.
> **Source Plan:** Direct
> **Result:** Success
> **Related Projex:** 2611250221-drop-backward-compat-content-patch.md

---

## Summary

Aligned all shipped `NightExpeditions` docs to current pack data, code, and standalone repo scope (commit `152ea7c`): removed all 9 out-of-repo links, extracted `-p:SelfTests=true` QA into `docs/self-tests.md`, stripped multi-era changelog baggage from `docs/balance.md`, `docs/set-pieces.md`, and `docs/testing.md`, fixed factual errors across reputation, non-lethal takedowns, ledger, rival, melee, rules, rumours, extending, README, and Workshop blurb, and updated `src/SelfTest.cs` doc comment.

---

## Changes

### Scope, Out-of-Repo Links & Self-Test Split

**Files:** `README.md`, `docs/extending.md`, `docs/rumours.md`, `docs/melee.md`, `docs/testing.md`, `src/SelfTest.cs` (Modified); `docs/self-tests.md` (Created)
- `README.md`: removed out-of-repo `../ExpeditionFramework/*` and `../ZohFramework/README.md` links (L56, L61, L127); added `[In-game self-tests](docs/self-tests.md)` to `Checking and tuning` and clarified `src/` self-tests compile only with `-p:SelfTests=true` while listing `ZohFramework/main.zoh` and `Sounds/` under content.
- `docs/extending.md`: removed 4 out-of-repo `../../ExpeditionFramework/docs/*` links (L5, L142, L157); renamed leftover `with_ner.json` → `with_night_expeditions.json` (L42).
- `docs/rumours.md`: removed out-of-repo `../../ZohFramework/README.md` link (L3); removed maintainer `tools/rumour_keys.py` / `src/SelfTest.cs` coupling from feature doc (L31, L39–41), pointing to `testing.md` for key parity checks.
- `docs/melee.md`: removed `-p:DevTools=true` debug-panel button reference (`Expeditions: log melee weapon facts`, L51–52).
- `docs/testing.md`: removed out-of-repo `../../ExpeditionFramework/docs/testing.md` link (L32); extracted `## Self-tests in the game` (`-p:SelfTests=true`, checks `#28`–`#35`) into `docs/self-tests.md`.
- `docs/self-tests.md`: created dedicated QA guide; fixed simulated day count (`250` with Zoh enabled, `220` disabled), clarified log capture is `-p:SelfTests=true`-only, fixed check 29 `"the other language"` → `"the other two languages"`, and dropped `"roll as before"` / `"never been run on a save that mattered"`.
- `src/SelfTest.cs`: updated comment (L12) `docs/testing.md` → `docs/self-tests.md`.

**Why:** Standalone repo docs must not contain broken sibling-repo links or mix feature/author docs with `-p:SelfTests=true` QA runbooks.

---

### Changelog & History Cleanup

**Files:** `docs/balance.md`, `docs/set-pieces.md`, `docs/testing.md`, `docs/ledger.md`, `docs/melee.md`, `docs/non-lethal.md` (Modified)
- `docs/balance.md`: replaced multi-era before/after commit comparisons (melee model, Foundry twins history, prior matched means) with current-state numbers; fixed table round count `8 to 16` → `12 to 16`.
- `docs/set-pieces.md`: replaced `"the Annex and the Foundry have none yet"` with `"only the Sump has set pieces"`.
- `docs/testing.md`: stripped seed-churn rationale (`10006` instead of `2006`), `"still checked by hand"`, and `"Foundry had no row of its own for"`.
- `docs/ledger.md`, `docs/melee.md`, `docs/non-lethal.md`: removed `"as it was"` / `"as before"` / `"back to its d8"` phrasing.

**Why:** Shipped docs describe current behavior and measurements, not commit-to-commit deltas.

---

### Present-to-Date Factual Fixes

**Files:** `README.md`, `workshop/description.bbcode`, `docs/non-lethal.md`, `docs/ledger.md`, `docs/reputation.md`, `docs/rival.md`, `docs/extending.md`, `docs/rules.md`, `docs/rumours.md` (Modified)
- `README.md` (L63), `workshop/description.bbcode` (L28): fixed Gunsmith loot wording (`guns, ammo and crates` → `ammo and crates`, matching `loot.json`).
- `docs/non-lethal.md`: fixed `Leave them be` City column (`Nothing` → `Lower level +0.25`, matching `events.json`/`kit.json`); noted knocked-out peddler doesn't return; clarified animals/machines are never knocked out (0 HP kills them; only `stun` stuns) and only `#human` bosses get the soft-down line.
- `docs/ledger.md`: removed nonexistent `"then an even one"` fallback case; fixed noise repeat threshold explanation (`24` = twice loud-night threshold `12`, not twice boss-intro `8`); replaced stale quoted line with current `ne_ledger_boss_mercy_again` from `Localization/en.csv`.
- `docs/reputation.md`: clarified Annex/Foundry clear triggers include `boss_away`; fixed peddler ≥ 50 note (dialogue only, does not set `peddler_friendly`, whereas ≤ -50 sets `peddler_wary` and halves cart budget).
- `docs/rival.md`: added non-lethal knockout as a Kade trigger; fixed attack notation (`d8 swing at +5 to hit` vs `d6 at +4`); resolved self-contradiction on sparing Kade (he can never be spared once he is Kade).
- `docs/extending.md`: fixed `ne_supplies` (bandages & ammo, no food) and `ne_arms` descriptions; fixed no-op `cup_noodle` patch example (`ne_supplies` → `ne_drop_scav`); fixed behavior list (`melee`/`ranged` `_boss`/`hurt_`, `person_melee`, `person_ranged`, `rival`, `rival_hurt`); clarified 12 room-pool events + 7 internal scenes; added missing required keys (`ne_forecast_<id>_name`, `<id>_intro`, `texts.weak`).
- `docs/rules.md`: added bleeding as a minor-wound trigger, mid-run boss hints before the final room, and `revolver` keeping the game's sound.
- `docs/rumours.md`: clarified all map intel cards (`boss`, room tips, and standing cards) are `told: true`.

**Why:** Align every mechanical table, formula, key name, and Workshop claim with current JSON, Zoh, localization, and C# code.

---

## Verification

**Method:** Automated markdown link/anchor check across all `*.md`/`*.bbcode`, history/sibling/self-test regex sweeps, and scratch build `dotnet build NightExpeditions.csproj -c Release -p:SelfTests=true`.

**Result:**
```
Links: broken=0 out_of_repo=0
History / compat phrasing: 0 (only runtime "save reads as before" in self-tests.md)
Sibling / NER refs: 0
Feature-doc SelfTest leaks: 0
dotnet build -c Release -p:SelfTests=true: BUILD_EXIT=0 (0 warnings, 0 errors)
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| `2611250221-drop-backward-compat-content-patch.md` | Prior closed patch | None (closed record) |

---

## Notes

- Untracked working-tree items (`.projex/*-imagine.md`, `art-reference/`, `workshop/screenshots/`) were left untouched.
