# Loot & Progression: First Slice

> **Status:** Complete (Rejected)
> **Author:** Claude Opus 5.5 (Proposer)
> **Parent:** Orchestrator
> **Related Projex:** 2611140052-loot-and-progression-expansion-imagine-review.md | 2611120240-content-expansion-synthesis-eval.md | 2611122348-night-reputation-proposal.md | 2611131842-non-lethal-takedowns-proposal.md

---

## Summary

Recommend **Option B, "Deep stock, opened by a clear"**: add a fourth loot tier `ne_tier3` built from existing game ids. It is reachable only in the Foundry, and only after the player has cleared the Foundry once (`game.clears >= 1`). The Foundry boss then pays one tier above the area, as the Sump and Annex bosses already do, and deep Foundry rooms get a damped chance at it. This fixes the one place where going further pays nothing more today, and the first Foundry clear becomes something that carries into later nights. The slice is data-only: no framework change, no new memory, and the balance table is unchanged by construction.

Human brief: "better finds the further you go and things that carry over between nights". The pack starts from the current game; the deleted imagination doc is not a source.

---

## Problem Statement

### Current State

Verified against `master` @ `8cfb471`:

- **Tiers:** `ExpeditionFramework/loot.json` has `ne_tier0` (junk/material/household + `ne_supplies`), `ne_tier1` (tools, medical, makeshift weapons, `t1moduleTable`, `ne_arms` w1) and `ne_tier2` (`t1`/`t2moduleTable`, access cards, medical, `ne_arms` w3). Areas set `vars.loot_tier`: Sump 0, Annex 1, Foundry 2 (`areas.json`).
- **Depth in a night:** `val.haul = max(0, run.depth - 1) * 25` (`rules.json`). `find_loot` bumps the tier +1 with `val.haul`% chance, then caps the index: `min(2, arg.tier + bump)`. `find_credits` scales credits by `100 + val.haul`%.
- **Boss:** a cleared boss pays `find_loot count 3, tier run.loot_tier + 1, deeper 0` plus the `jackpot` credits (`combat.json`).
- **Other tier reads:** peddler stock `min(2, run.loot_tier + 1)` (`events.json` `peddler_cart`); `slots_win` `min(run.loot_tier + arg.index, 2)`; `door` (Annex only) `run.loot_tier + 1`.
- **Ids available:** the game exposes no table above `t2moduleTable`. `allModuleTable` exists in the game assembly but is unused. EF `main.json` `item_stats` names game ids that NER never drops: `shotgun`, `revolver`, `combat_machete`, `hatchet`, `salve`, `blood_bag`, `fanta_pill`, `mag_10mm_ext`, `mag_10mm_smg_high`, `mag_10mm_smg_box`, `mag_22_ext`, `stun_baton`.
- **Persistence:** items and credits carry over through the game's own inventory. NER's `memory.*` holds the ledger, rival and reputation budget. No loot or unlock reads memory or `game.clears`. Areas unlock by `unlocked_by` (one clear of the previous area).

### Gap

1. **The Foundry has no item gradient.** It already sits at tier 2, so the depth bump is capped away: room 4 at 75% haul rolls the same table as room 1. Depth there pays only credits.
2. **The Foundry boss breaks the boss rule.** Sump and Annex bosses pay `loot_tier + 1`. The Foundry boss asks for tier 3, gets capped to 2, and pays the same as an ordinary Foundry room.
3. **No loot outcome carries between nights.** Once an area is unlocked, the tenth clear pays exactly like the first. The persistence channels NER already uses (memory, `game.*`) touch only lines and reputation.

### Why Now

- The human listed loot & progression as a candidate next feature and is satisfied with the current feel (2026-11-13), so the slice must leave fights, clear rates and the early game untouched.
- EF now offers `game.clears`, `memory.*` and `game.rep.*`, so carry-over can be built without C#.
- Ledger, rival, reputation and non-lethal work are all closed. Nothing in flight touches `loot.json` or `find_loot`.

---

## Proposed Change

### Overview

Pick one small slice that answers both halves of the brief, built from parts that already exist. "Further" points to the Foundry gap above. "Carry over" points to the cheapest durable read, the player's clear count.

### Approach Options

#### Option A: Deep stock, always open
- **Description:** add `ne_tier3`, raise the `find_loot` cap from `min(2, …)` to `min(3, …)`, and append `ne_tier3` to the `from` list.
- **Pros:** about 5 edits. Fixes gaps 1 and 2.
- **Cons:** the full haul bump makes Foundry room 4 roll tier 3 75% of the time, from the first Foundry night. That is a big economy jump. Does nothing for carry-over (gap 3).
- **Effort:** Low.

#### Option B: Deep stock, opened by a clear (recommended)
- **Description:** Option A behind a gate, with the room bump damped:
  - `val.deep_open`: `run.loot_tier >= 2 && game.clears >= 1`, which is 1 only in a Foundry the player has cleared before.
  - `find_loot` cap: `2 + val.deep_open`. The bump from tier 2 to tier 3 in rooms rolls at a reduced chance (default: a third of `val.haul`, so about 8/17/25% at rooms 2/3/4). The boss's explicit `tier + 1` reaches 3 directly, so all three jackpot rolls are deep stock on a known Foundry.
  - Peddler, `slots_win` and `door` keep their explicit caps of 2. The deep stock stays a find, not a purchase.
  - `ne_tier3` mixes heavier `t2moduleTable`, `ne_arms`, and the never-dropped ids above (guns, machete, long mags, `salve`/`blood_bag`), plus `gsx_crate_collector` behind `mod(gunsmith_expansion)`.
  - One line (en + zh) on entering a known Foundry tells the player the deep stock is open.
- **Pros:** fixes all three gaps. Uses `game.clears`, which needs no new state and honors clears made before the change. The first night in every area plays exactly as today. Every `sim.json` row reads `game.clears` as 0, so the balance table cannot move.
- **Cons:** the gate is in one area only, so Sump and Annex progression is unchanged. ef-sim can't see clears grow across carried rows: the gated path must be tested on a scratch copy with `bridge.game.clears: 1`, the precedent being the reputation reads. Item ids are unlintable.
- **Effort:** Low. `loot.json` +1 table | `rules.json` `find_loot` + 1 val | 1 text key in `en.csv`/`zh.csv` | `sim.json` loot case | README section.

#### Option C: Known ground (clears raise haul everywhere)
- **Description:** `val.haul` gains `min(game.clears, N) * k` in every area, so familiar ground yields deeper bumps and more credits.
- **Pros:** carry-over in all three areas. One expression.
- **Cons:** this is a numeric creep on the economy the human approved, felt in the Sump from night two. It doesn't fix the Foundry cap (gap 1 stays). Credits scale too, which interacts with bribes and slots.
- **Effort:** Low.

#### Option D: Boss bounties (first-defeat trophies)
- **Description:** each of the 9 bosses pays a fixed, named item the first time it falls (`memory.bounty_<boss>`), and a tally line (`x/9 put down`) goes into the night log.
- **Pros:** strong carry-over and collection feel. Reads naturally next to the ledger and the rival.
- **Cons:** 9 memory names and about 10 text pairs, with a per-boss write in `enemies.json`. One-time items do nothing for gap 1 or 2. More content for the human to review.
- **Effort:** Medium.

#### Option E: Deep stock through the peddler, priced by standing
- **Description:** at black market 50 or more, the peddler's cart adds one deep-stock item.
- **Pros:** reuses the reputation reads.
- **Cons:** NER alone moves black market by at most +2.0 a week, so reaching 50 depends on the game's own events. Buying the reward weakens "further you go".
- **Effort:** Low, after B or A.

#### Option F: Commissions / sealed rooms
- **Description:** intel cards that ask for a find, or keycard-sealed rooms as a second keycard sink.
- **Pros:** the richest goals.
- **Cons:** ef-sim never rolls intel. Needs new events and more strings. Too big for a first slice.
- **Effort:** High.

### Recommended Approach

**Option B.** It is the only option that touches all three gaps with low effort and zero balance-table risk. It also makes the first Foundry clear a milestone that changes later nights. Natural follow-ons, in order: D (bounties, the collection half of carry-over), then E once deep stock exists to sell.

---

## Impact Analysis

### Affected Areas

- `ExpeditionFramework/loot.json`: new `ne_tier3`.
- `ExpeditionFramework/rules.json`: `find_loot` `from` list + index expression; new `vals` entry `deep_open`.
- Entry line on a known Foundry: `rules.json` room start or `kit.json`. The Plan picks the hook.
- `Localization/en.csv` + `zh.csv`: 1 key.
- `sim.json`: `expect.loot` case that `must_roll`s the new non-game ids of `ne_tier3`. The gated path is checked on a scratch copy (`bridge.game.clears: 1` → Foundry boss/room rolls reach `ne_tier3`; at 0 they never do).
- `README.md`: a "Deep stock" section and a "Differences from the original" bullet. Also fix the stale "has not been played in the game" status line.
- Untouched: combat, enemies, events (peddler, slots and door keep `min(…, 2)`), areas, memory, framework.

### Dependencies

- EF: `game.clears` (exists, `docs/game.md`); `give_loot` `from`/`index` clamping (`docs/items.md`). No framework gap for this slice.
- Gunsmith: optional, `when`-gated as today.
- Downstream: D and E build on `ne_tier3`.

### Risks

| Risk | Likelihood | Impact | Mitigation |
|------|------------|--------|------------|
| Misspelled item id rolls nothing (lint/sim can't check) | Med | Low | Copy ids from EF `main.json` `item_stats`; add them to `debug_kit` and check in game |
| Deep stock inflates the economy (guns sold for credits) | Med | Med | Gate + damped room chance; boss only on a clear (Foundry clear rate 34–55%); weights tuned in Plan; peddler can't sell it |
| ef-sim gives no loot-rate report, so the damped chance is unverified | High | Low | Scratch-copy check that counts tier-3 hits in a run var written to memory, as one-off evidence in the Plan's log |
| `game.clears` semantics: the clear counts when leaving, so the clearing night's own boss still pays tier 2 | Certain | Low | Intended: the first clear is the milestone; the doc/README say so |
| Player never sees the gate (silent) | Low | Low | Entry line on a known Foundry |

### Breaking Changes

None. Existing saves with past Foundry clears get deep stock immediately. No memory names are added or renamed.

---

## Open Questions

- [x] **Boss payout on a known Foundry:** → default, all 3 at tier 3 (human, 2026-11-14). all 3 jackpot rolls at tier 3 (consistent with Sump/Annex, the default), or only 1 of 3?
- [x] **Room chance:** → default, a third of haul (human, 2026-11-14). is a third of haul (about 25% at room 4) right, or should rooms get no deep stock, leaving it boss-only?
- [x] **Contents of `ne_tier3`:** → default, full guns included (human, 2026-11-14). are full guns (`shotgun`, `revolver`) welcome as finds, or should the table lean to mags, medicine and modules?
- [x] **Announce or silent:** → default, one line (human, 2026-11-14). one line on entering a known Foundry (default), or let the finds speak?
- [x] **Gate source:** → default, `game.clears` (human, 2026-11-14). `game.clears` (default; honors past clears, needs a scratch-copy test) vs a new `memory.foundry_cleared` (testable in carried sim rows; existing saves must clear once more)?

---

## Next Steps

If accepted:
1. `/plan-projex.md` from this proposal: exact `ne_tier3` weights, the `find_loot` expression, the hook for the entry line, the sim and scratch checks.
2. Execute → in-game check of `ne_tier3` ids via `debug_kit` → close.
3. Revisit Option D as the second slice.

---

## Appendix

### Research / References

- EF docs: `docs/items.md` (Item ids, Loot tables, Trading) | `docs/game.md` (`game.clears`) | `docs/memory.md` | `docs/testing.md` (Loot, Bridge, Memory).
- Game assembly table names: `t1moduleTable`, `t2moduleTable`, `allModuleTable`, `accessCardTable`, `materialTable`, `toolTable`, `medicalTable`, `makeshiftWeaponTable`, `packedFoodTable`, `junkTable`, `householdTable`. There is no t3 table.
- Prior: 2611140052-loot-and-progression-expansion-imagine-review.md (verified facts reused; its parent imagination was deleted on purpose, 2026-11-14). 2611120240-content-expansion-synthesis-eval.md ranked trophy→Fence as a loot slice under a stale "no persistence" premise.

### Alternatives Considered

- **Raise all area tiers by one** (Sump 1, Annex 2, Foundry 3): rejected. It shifts the early economy the human approved.
- **`allModuleTable` as tier 3:** rejected as the sole content. It mixes t1 and t2 modules, which is a downgrade from `t2moduleTable`. It may be fine as one weighted entry.
- **Carry items between nights in memory ("inheritance"):** rejected. Memory holds ints and text, not items; the game inventory already carries items.

---

## Resolution

Rejected (2026-11-14) by the human after reading Option B. Reason, in substance: a permanent loot boost after a clear inflates the economy, and beating a boss is already more rewarding than ordinary rooms (three rolls one tier up plus a jackpot), so no extra carry-over reward is wanted. Options A–F are not pursued. The open-question answers above (defaults) were given before the rejection and no longer apply. Narrow gap left on record only: the Foundry boss's `tier + 1` is capped at 2 for lack of a higher table; no change requested.
