# Patch: nocomment cleanup (NightExpeditions)

> **Status:** Complete
> **Author:** Claude Opus 5.5 (subagent of Orchestrator)
> **Parent:** Orchestrator
> **Directive:** Apply the /nocomment findings to NightExpeditions (14 flagged blocks + 6 SelfTest.cs banner one-liners); re-verify each verdict against current code; comment-only, prove no behaviour change. Verify the "21 checks" count vs the scan's 22 val.steady sites.
> **Source Plan:** Direct (source: read-only nocomment report `Modding/.tmp/nocomment/NightExpeditions.md` + `_hygiene-hits.txt`, not projex)
> **Result:** Success
> **Related Projex:** none

---

## Summary

Re-verified all 14 non-KEEP verdicts and the 6 BANNER hits against master b636f13. Applied 10 verdicts (8 rewrites to present tense / named rejected alternative, 1 removal, 1 trim) and all 6 banners. Skipped 4 verdicts whose premise is wrong (below). Code commit `10d9f3b` (`refactor(night): comments in present tense, section banners dropped`). No behaviour change: both DLL configs byte-identical, lint output identical, 2000-run table/digests/tally byte-identical.

---

## Changes

### Pack comments

**File:** `ExpeditionFramework/combat.json` — Modified
- NightExpeditions-40, jackpot `find_credits` (line 723): "pays exactly what it did" → "pays exactly 50% to 100%". Rationale (division before `* 3 / 2`) kept.

**File:** `ExpeditionFramework/events.json` — Modified
- NightExpeditions-64, `round_sell` (line 167): dropped "the one-click camp had none" (removed design) → "and no roll: these are regulars."

**File:** `ExpeditionFramework/rules.json` — Modified
- NightExpeditions-127, `values.deeper` (lines 98-99): "The 50 × (depth − 1) / depth it replaces gave…" → "50 × (depth − 1) / depth was rejected: it gives 25% on the second floor … so the first step down would pay most of it." Per-floor table kept (load-bearing numbers).
- NightExpeditions-129, `values.haul` (lines 109-110): "stay near the 25 a floor they had … where 25 a floor had none" → "On the known route it stays near a flat +25% a floor, which was rejected for having no top (+200% on floor 9 of a side passage)."
- NightExpeditions-140, `values.round_open` (old lines 173-174): comment removed. It restated the expression; the reason lives on `round_stop` (events.json).
- NightExpeditions-158, `meet_fight` (line 521): "the first-strike roll is drawn exactly as before" → "draws none itself, so it never shifts anyone else's first-strike roll".
- NightExpeditions-168, `round_closed` (line 817): dropped "(as before)".
- NightExpeditions-179, `decide_ahead` (line 1094): "rolls as it did" → "draws no extra dice".
- NightExpeditions-181, `branch_offer` (line 1132): "roll exactly as before" → "draw no die for it".

**File:** `ZohFramework/main.zoh` — Modified
- NightExpeditions-195, `@commissary_invite` header (line 82): "the offer comes as before" → "the offer still comes".

### Banners

**File:** `src/SelfTest.cs` — Modified
- `// ---- 28: …`, `// ---- 29: …`, `// ---- 29 to 34: …`, `// ---- The second button: …` → dashes dropped, text kept (check numbers are shipped: docs/self-tests.md and the log's report lines).
- `// ---- Standings.` and `// ---- Reporting.` removed with their blank line: pure labels over `Standing` / `Tally`, each already carrying its own comment. Same treatment as EF's nocomment-cleanup patch.

**Why:** SKILL.md § Source Hygiene rules 3 (present tense) and 4 (no banners); rule 6 kept: every rewrite keeps its rationale.

### Skipped verdicts

| Verdict | Claim | Finding |
|---|---|---|
| 35 (combat.json `flee`), 102 (kit.json `steady`), 150 (rules.json `values.steady`) | "21 checks" stale; 22 `"adv": "val.steady"` sites | ✗ premise. 21 real sites; the 22nd grep hit is the flee comment itself, which quotes `"adv": "val.steady"`. Count kept (correct, and load-bearing in kit.json's "up to 21 more buttons"). |
| 97 (kit.json `side_passage`) | who-waits paragraph duplicates branch_offer / enter_final | ✗ premise. `branch_offer` documents only the lure reason; the six-in-ten elite / boss fallback / cast-onto-boss rules are documented only here, beside the `cast` code they describe. Kept. |

The 21 `adv: val.steady` sites (each with `unsteady` in its after; 21 `unsteady` calls): get-away: `flee`, `fall_back` (combat.json), `patrol_wait`, `commissary_watch` hide + bolt, `standoff` sneak (events.json), `head_home` (kit.json); entry: `locker` pry / cut / pick / force, `dark` feel, `sunken` dive, `door` wire, `barricade` pry / shove, `vent` dash / valve, `tainted` wade (events.json); looking: `search` (kit.json), `read_boss` (combat.json). None in Deal, Buy them out or sell. Matches the comment's list.

---

## Verification

**Method:** ef-sim from ExpeditionFramework master 23697bc (`dotnet run -c Release --no-build --project tools/EfSim`), before (b636f13) vs after (10d9f3b); NE built with `-p:DebugType=none` to a scratch OutDir/InstallDir (nothing copied to Mods).

**Result:**
```
NightExpeditions.dll  SelfTests=false  before 2b2b286c…cf60  after 2b2b286c…cf60
NightExpeditions.dll  SelfTests=true   before 13eeb268…69e8  after 13eeb268…69e8
lint --strict          cmp before/after: identical (0 errors, 4 warnings — the ja/zh placeholder warnings, fixed separately)
run --digest --tally   (default runs) cmp before/after: identical (684 lines)
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|---|---|---|
| none | — | — |

---

## Notes

- Default 2000-run sim exits 1 before and after: rows 28's rare `rival_beaten` / `rival_soft` checks miss by luck. Addressed by the sim-lint tidy patch that follows.
- testing.md's "`adv` on the 21 checks" is correct; no doc change needed.
