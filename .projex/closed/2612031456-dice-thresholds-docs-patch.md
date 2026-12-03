# Patch: NE docs follow the dice threshold line

> **Status:** Complete
> **Author:** Claude Opus 5.5 (subagent, depth 1)
> **Parent:** 2612031450-dice-thresholds-line-patch.md
> **Directive:** NE docs that quote the old dice display ("11+ on d20" style) follow EF's new threshold line (`1 / d20(+2) / 11 / 18`, totals).
> **Source Plan:** Direct (EF 2612031450-dice-thresholds-line-patch.md)
> **Related Projex:** 2612031450-dice-thresholds-line-patch.md (EF) | 2611291818-steady-nerve-walkthrough.md
> **Result:** Success

---

## Summary

EF now shows a dice-area button's odds as one line of thresholds on the total: badly / dice(+mod) / pass / clean. NE (`"odds": "dice"` on `night_base`) docs and one areas.json comment quoted the old text; updated. No rule or content change.

---

## Changes

**File:** `docs/rules.md` — Modified
- § Nerve: "11+ on d20" → `"d20(+2) / 11"`, totals to reach; margins add numbers at either end. Steeled: `"2d20˄(+2) / 11"` (2d20↑ in ja/zh).
- § Margins: "16+ clean" / "3 or less badly" lines → clean total last in green (`d20 / 11 / 16`), badly total first in red (`3 / d20 / 11`).
- Long guns: "11+ on both of 2d20" → `"2d20˅ / 11"`.

**File:** `ExpeditionFramework/areas.json` — Modified: comment above `"odds": "dice"` (comment only).

**Why:** EF's display changed (user ruling 2026-12-03); docs must not quote removed text.

---

## Verification

**Method:** grep NE and ButcherHunt (docs, json, localization, workshop) for the old wording (`on d20`, `either of`, `both of 2d20`, `clean`/`badly` lines, ja/zh `d20で` / `掷出`); `ef-sim lint` NE after the comment edit vs before.

**Result:**
```
old wording: none left (BH has none)
ef-sim lint NightExpeditions: identical to pre-edit output
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2612031450-dice-thresholds-line-patch.md (EF) | Source change | None |
