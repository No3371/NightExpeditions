# Patch: Comment Tidy

> **Status:** Complete
> **Author:** Claude Fable 5.2
> **Parent:** User
> **Directive:** patch-projex tidy up the comments
> **Source Plan:** Direct
> **Result:** Success
> **Related Projex:** `2611190035-comment-tidy-patch.md` in the sibling repo (same directive, same pass)

---

## Summary

Source: read-only comment review (229 blocks, both repos) → 13 NER findings. Acted on: 9 sites. Kept as written: rest.

Rule applied: SKILL.md § Source Hygiene 6 — rejected-alternative and tuning notes are rationale, not slop. Review said drop them; kept, re-tensed where they read as changelog (Hygiene 3).

Code commit: `0d49eb4`

---

## Changes

### Re-wrapped (text unchanged unless noted)

**Files:** `ExpeditionFramework/rules.json` | `ExpeditionFramework/events.json` — Modified
- `rules.json` rival block: ~200-char line re-wrapped. "plays exactly as it did before the rival" → "plays as if the pack had no rival"
- `rules.json` ledger block: uneven wrap fixed
- `rules.json` `rep_settle` block: one run-on → 5 short paragraphs (what it produces | chance heard | amount and cuts | when dice draw | why once a night). "was rejected" → present-tense reason
- `events.json` peddler standing block: ~190-char line re-wrapped

### Split by concern

**Files:** `ExpeditionFramework/areas.json` | `ExpeditionFramework/combat.json` — Modified
- `areas.json` intel block: 12-line paragraph → 4 paragraphs (slot order and intel_max | empty-pool trick | dice order | told slots). "they roll as before" → "the day's roll puts them up"
- `combat.json` `defeated`: fall-sound sentence now sits on the sound line; soft-hit paragraph moved down onto the `cond` it explains

### Changelog → present tense

**Files:** `ExpeditionFramework/rules.json` | `ExpeditionFramework/areas.json` | `ExpeditionFramework/combat.json` | `src/LoadLog.cs` — Modified
- `home_dc`: "At 3 an early exit failed…was close to free" → "fails…which makes"
- Sump layout: "was the other way: it allows" → "would allow"
- Jackpot: "A roll up to 150% put the mean" → "would put"
- `LoadLog`: "Reading Player.log back was the other way; it needs" → "instead would need"

### Filler

**File:** `Stories/main.zoh` — Modified
- Header: dropped "That edit is all it takes." "deleting them was rejected because…" → states why `@smalltalk_arrive` stays

### Banners

**File:** `workshop/publish.ps1` — Modified
- Removed 3 `# --- … ---` dividers (Source Hygiene 4)

---

## Kept

| Site | Review verdict | Why kept |
|---|---|---|
| `rules.json` `meet_fight` — "15% on a silent night, not 10" | drop history | Stops a return to 10; names consequence |
| `main.zoh` header + rumour block length | simplify | Tuning instructions for the `at` map live nowhere else a story editor looks |
| `main.zoh` — "a jump to a shared tail would save a few lines…" | drop | Rejected alternative + consequence |
| `areas.json` set-piece carry-over block | trim | Dense, each clause a real rule |
| `tools/matched.py` header | keep | — |

---

## Verification

**Method:** `ef-sim run ../NightExpeditionsReborn --runs 4000` (loads every JSON through the real loader) | `python tools/rumour_keys.py` (reads `main.zoh`) | `dotnet build NightExpeditionsReborn.csproj -c Release` | PowerShell parser over `workshop/publish.ps1`

**Result:**
```
packing: 6 case(s), 0 failed
loot: 2 case(s), 0 failed
ef-sim night_expeditions_reborn: all checks passed
rumour keys: 40 cards + 15 lead-ins (5 per moment), missing: 0, never said: 0, story mismatches: 0
    0 個警告
    0 個錯誤
NER parse errors: 0
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| none | — | Comments only; no behavior, no doc claims changed |

---

## Notes

- `src/SelfTest.cs` hard-codes averages ("0.85 room tips", "one day in ten with three") that can drift from `areas.json`. Not a comment problem → not touched. Follow-up candidate
- `rules.json` has mixed LF/CRLF line endings (pre-existing)
