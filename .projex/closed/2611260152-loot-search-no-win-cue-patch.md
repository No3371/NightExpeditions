# loot-search-no-win-cue

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (Patch)
> **Parent:** User
> **Related Projex:** none
> **Directive:** "Looting should not use the good outcome sfx."
> **Source Plan:** Direct
> **Result:** Success

---

## Summary

The pack's good-outcome sound is the `win_cue` rule (`night_expeditions:success`). The search action played it when a search rolled a natural 16 or higher and found two items, so finding loot sounded like winning a check. That cue is removed. The search already plays its own drawer/metal sounds when pressed, so the double find now has no outcome sound. The owner is Night Expeditions (content); Expedition Framework has no outcome sound of its own and needed no change.

---

## Changes

### Search double find

**File:** `ExpeditionFramework/kit.json`
**Change Type:** Modified
**What Changed:**
- Removed `{ "if": { "when": "run.natural >= 16", "then": [ { "win_cue": {} } ] } }` from the `search` action's success list (line 78).

**Why:**
`find_loot` with `count` 2 is looting, not a check outcome. The search press already plays `search_drawer`/`search_metal`, which are the pack's search sounds, so no replacement sound is added.

### win_cue comment

**File:** `ExpeditionFramework/rules.json`
**Change Type:** Modified
**What Changed:**
- The comment above `win_cue` no longer lists "a double find" and says the cue is not for finding loot.

**Why:** Keeps the comment true to what the rule is used for.

---

## Verification

**Method:** `ef-sim` (EF `tools/EfSim`) on the pack, the example packs and the framework self-tests. The same `run --runs 2000 --digest --tally` was also run on a scratch copy of the pack holding the previous `kit.json` and `rules.json`, and the outputs compared.

**Result:**
```
tests/Sim: All checks passed
lint ../NightExpeditions --strict: 0 error(s), 31 warning(s) (the warnings are en/jp/zh.csv quoting and placeholder notes, none from this change)
run ../NightExpeditions --runs 2000 --digest --tally: all checks passed; diff of before and after output (197 lines, every digest and tally row): none
lint docs/examples/Showcase and Starter --strict: 0 error(s), 0 warning(s); run: all checks passed
lint/run samples/SampleArea: all checks passed
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| none | | |

---

## Notes

- Left on `win_cue`, as tries that pay off: event checks that open a locker, door or barricade or dive for loot (events.json 464-713, 782), the slot win (events.json 71) and the boss jackpot (combat.json 475). Their cue marks the check or the kill, not the pickup. If the user wants loot after those silent too, remove the cue from those success lists.
- No docs in the repo mention the double-find cue.
