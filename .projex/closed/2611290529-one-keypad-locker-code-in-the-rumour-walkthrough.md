# Walkthrough: One keypad locker, code in the rumour

> **Status:** Complete
> **Parent:** 2611290529-one-keypad-locker-code-in-the-rumour-plan.md
> **Log:** 2611290529-one-keypad-locker-code-in-the-rumour-log.md
> **Related Projex:** 2611290529-provider-line-text-plan.md (Zoh), 2611290529-area-codes-and-told-line-args-plan.md (EF)
> **Base Branch:** master | **Branch:** projex/2611290529-one-keypad-locker-code-in-the-rumour
> **Date:** 2026-11-29

## Summary
Playtest feedback: one code opened lockers in several rooms; the code should be in the rumour. Before: on a keypad-card night every locker in the area (scheduled card locker, rooms-tip locker, any rolled locker, side-passage lockers) had a keypad taking the one day code, shared by all areas. Now: exactly one keypad locker per area-night, the card's; the code is the area's own (`per_area`); the customer's rumour line says it (`{0}`), and the card then shows a hint without digits.

## Objectives
| Objective | Result |
|---|---|
| One code opens one locker | ✓ `run.keypad_at` floor + first-locker-there guard (`run.keypad_met`/`run.keypad_here`) |
| Code can't cross areas/days | ✓ `codes.locker.per_area`; day keying unchanged |
| Rumour carries the digits | ✓ slot `told_args: ["code.$locker"]`; 3 lines end with `{0}` in en/ja/zh |
| Card after telling | ✓ `told_description` `ne_forecast_keypad_desc_told` (no digits); untold card keeps digits |
| Placeholder parity checked | ✓ `tools/rumour_keys.py` placeholder check |

## Execution Detail
- **Steps 1-3 (d4f34f9):** events.json (`per_area`; enter computes `run.keypad_here`, marks `run.keypad_met`; choice needs `run.keypad_here > 0`), kit.json (dice floor, `repeat run.rooms - 2` next-free-floor scan with wrap, schedule at `run.keypad_at`), areas.json (`told_args`, `told_description`, comment); en/ja/zh text (title/desc/help reworded, new `ne_forecast_keypad_desc_told`, rumour lines with `{0}`); `rumour_keys.py` placeholder check.
- **Steps 4-5 (3cee25f):** sim.json row 64 (Foundry coder, `codes.locker` 5308); docs rules/rumours/extending/testing/balance.
- **Deviations:** once-per-night guard beyond the plan's depth gate; intel rows 31-34/52-53 digests changed (they roll keypad nights), not only 57/64; V6 count 1 not 2; balance.md gap figure.

## Change Log
`ExpeditionFramework/{events,kit,areas}.json`, `Localization/{en,ja,zh}.csv`, `tools/rumour_keys.py`, `sim.json`, `docs/{rules,rumours,extending,testing,balance}.md`, plan + log.

## Criteria Proof
| Criterion | Evidence |
|---|---|
| per_area, keypad gate, scan, slot fields | diff of events/kit/areas.json |
| Text en/ja/zh, placeholders | `rumour keys: 43 cards + 15 lead-ins (5 per moment), missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0 (3 lines take told_args)`; negative check (dropped `{0}` in ja) → exit 1 |
| Lint | `lint night_expeditions: 0 error(s), 31 warning(s)`, warning set identical to base |
| Sim | `ef-sim night_expeditions: all checks passed`; only `intel: true` rows changed digests |
| Matched gate | `gate: matched Foundry KO - Annex KO = +3.88 pp, bar +3.0: PASS` |
| Build | NE Release → `0 個警告`, `0 個錯誤` |
| In game (J2) | user: customer says digits; card switches to hint; only one locker has a keypad; codes differ per area |

## Insights
- A depth gate alone isn't "one locker": a floor can hold more than one locker event; a once-per-night flag closes it.
- Any `intel: true` sim row samples keypad nights; changing keypad content moves their digests even if only the coder bot presses the keypad.
- Saved games re-roll today's locker code once after the update (memory keys moved to `code.locker@AREA`).
