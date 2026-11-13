# Review: Loot & Progression Expansion Imagination

> **Status:** Complete
> **Reviewer:** Claude Opus 5.5
> **Parent:** 2611120214-loot-and-progression-expansion-imagine.md
> **Targets:** 1 | **Related Projex:** 2611120214-loot-and-progression-expansion-imagine.md | 2611120240-content-expansion-synthesis-eval.md | 2611120214-new-destinations-imagine.md | 2611122348-night-reputation-proposal.md | 2611140112-loot-and-progression-proposal.md

---

## Summary

The loot imagination's directions (key rooms, commissions, rigs, trophies/fence, tier 3, tool grades) still fit today's NER and are not built. Its framing does not: the core premise "items are the only persistent channel, no counters beyond clears" broke when EF gained pack memory, `game.day`/`game.clears`/`game.rep` reads and a `reputation` effect, and NER now uses all of them. Several "needs C#" items are now data-only. D1's claim that nothing consumes keycards is also wrong. Core sound, framing stale → Revise.

**Verdict counts:** Valid: 0 | Revise: 1 | Expand: 0 | Archive: 0 | Abandon: 0
**Ripple:** 2 active referrers flagged (both untracked idea docs from the same orchestration)

---

## Targets

| # | Document | Type | Age | Tier | Verdict | Note |
|---|----------|------|-----|------|---------|------|
| 1 | 2611120214-loot-and-progression-expansion-imagine.md | Imagination (Draft, untracked) | 2 days | Standard | Revise | Persistence premise broke; directions still open and buildable |

---

## 2611120214-loot-and-progression-expansion-imagine.md

> **Verdict:** Revise

**Recon (independent):**
- NER since 2026-11-12 02:14: initial 0.1.0 (`1aa988e`), Ledger + rival Kade (`e816a7b`), reputation stages 1+2 (`7938963`), fixes (`bcb8fc3`), non-lethal takedowns (`b05fb2c`), reputation stage 3 reads (`4c10a24`).
- EF since then: pack memory sprint (`90d3fcd`: `memory.*` ints, `memory.$*` text, map reads, `game.day`, `game.clears`, ef-sim memory rows), cross-pack memory reads (`6d56e0b`, `c90a611`), `game.rep.FACTION` + `reputation` effect (`06308ba`, `bdf3b12`), docs split into `docs/` with an "Item ids" section (`e1105dc`..`05f6eb4`).
- NER loot today: `ne_tier0..2` + 21 `ne_drop_*` + `ne_supplies`/`ne_arms`/`ne_peddler_kit` in `ExpeditionFramework/loot.json`; tier from area `vars.loot_tier` 0/1/2; `find_loot` caps at `min(2, …)` (`rules.json` `find_loot`); boss pays `find_loot count 3, tier+1` + `jackpot` credits (`combat.json`). Gunsmith items behind `when: "mod(gunsmith_expansion)"`.
- NER memory use: ledger totals (`memory.ledger_*`), rival (`memory.rival_*`), reputation budget (`memory.rep_*`). No loot or unlock uses memory. Areas unlock by `unlocked_by` (clears); Sump hidden by `game.maimed`.
- Keycard: `sec_keycard` drops in `ne_drop_enforcer_kit` and is consumed by the `door` event's `card` choice (`uses: #keycard`, 15% revoked) with a `ne_hint_keycard` hint when missing.
- Room `when` is checked at layout build and can read `memory.`/`game.` (EF `docs/rooms-events.md`); intel cards can schedule rooms (proved by reputation stage 3). ef-sim never rolls intel.
- `best_item(#tag, item.prop, default)` exists; item names nothing set read 0 (EF `docs/expressions.md`). Carts: `budget`, `stock`, sells back what player sold (EF `docs/items.md` § Trading).

**Drift:**
| Assumption/Ref | Then | Now | Impact |
|----------------|------|-----|--------|
| Essence: "exactly one persistent channel — inventory and credits" | true | false — `memory.*` (int + text) persists per pack; `game.day`, `game.clears`, `game.rep` readable | Major |
| Possibility Space: "counters (clears only) … nothing else without C#" | true | false — any counter via `memory.*` | Major |
| Challenges § persistence ceiling: progression must be material, not numeric | design constraint | constraint gone; numeric progression (memory counters, rep) is data-only | Major |
| Not explored: "Reputation with factions needs C#" | true | built data-only in NER (stages 1–3) | Major |
| Seed "The Tithe" needs C# counter | true | doable with `memory.*` + `run_end` | Minor |
| Seed "Salvage Contracts" via day parity | `game.*` vague | `game.day` exists | Minor |
| Seed "Inheritance" needs persistence | true | partly possible: memory can hold a flag/count/text, not items; a cache can re-grant from a table keyed on stored values | Minor |
| D1: keycard "nothing consumes it" | asserted | `door` event `card` choice consumes `#keycard` | Major (D1 premise) |
| D1: gate "Foundry only opens if you hold a keycard" | via possession | `unlocked_by`/`hidden_when` read memory/game at map time, not inventory; possession gating on the map is not available | Minor |
| D2: commissions via intel cards | untested | intel `when` + room scheduling proven in stage 3; ef-sim can't roll intel, so commissions need probe-style testing | Minor |
| D5: `min(2, …)` cap, `deeper` bump | as described | unchanged | None |
| D6: `best_item` exists; arbitrary `item_stats` props read | "plausible, untested" | `best_item` documented; unset names read 0; `item_stats` merges tags per item across packs | None |
| Open unknown: item ids only verifiable in-game | true | still true; now documented in EF `docs/items.md` § Item ids | None |
| Challenges § item inflation: "mod is 0.1.0, not playtested" | true | user has played several expeditions (2026-11-13) and is satisfied | Minor |
| Draws From: "Framework README" | single README | EF docs split into `docs/` | Minor |

**Checks:** Validity: ✓ the gap it names (loot has no lasting purpose; nothing in loot uses memory) still holds | Accuracy: ✗ persistence premise, reputation note, D1 keycard claim | Completeness: ✗ doesn't consider memory-based progression (unlock counters, collection logs, standing-priced fences) or links to the new ledger/reputation/non-lethal systems | Value: ✓ the user listed loot & progression as a candidate next feature; nothing here is built

**Challenges:**
- Biggest threat since authoring: pack memory → **landed**. The doc's organizing idea ("the haul is the save file") was a workaround for a limit that's gone. Items-as-tokens stays a good idea, but no longer the only one; a fresh doc would pair material tokens with memory counters.
- What makes it obsolete tomorrow: a loot proposal that picks a slice → held. None exists; `2611120240-content-expansion-synthesis-eval.md` ranks slices but none was taken.
- If authored fresh today: it would hook the systems now in place — fence prices from `game.rep.black_market`, trophies counted in `memory.*` for a collection, commissions as forecast cards like stage 3, stripped gear from non-lethal takedowns feeding salvage → **landed** (Completeness ✗).

**Override:** none. Validity ✓ keeps it out of Archive/Abandon; Major drift rows → ≥ Revise; Completeness ✗ alone would be Expand, Revise is more severe and wins.

**Actions:**
- [x] `/revise-projex` the imagination (done 2026-11-14): rewrite Essence, Possibility Space "What persists", and § The persistence ceiling around `memory.*`/`game.*`; move "Reputation with factions" out of "not explored" (built); mark Tithe/Salvage Contracts/Inheritance as data-only feasible (Inheritance partially).
- [x] Fix D1: keycards are already spent by the `door` event; reframe sealed rooms as a second keycard sink (save vs spend), and note map gating reads memory/game, not inventory.
- [x] Add a short "Hooks into what exists now" section: ledger, reputation (fence/peddler terms), non-lethal `strip` gear, forecast cards, ef-sim limits (no intel, no rep seeding per row).
- [x] Update Draws From to EF `docs/` pages (`items.md`, `memory.md`, `intel.md`, `expressions.md`).
- [x] Then a Proposal for the first slice: 2611140112-loot-and-progression-proposal.md, rejected by the human 2026-11-14 (no permanent loot boost wanted).

---

## Ripple

> Referrers of non-Valid targets, found by filename search. Depth 1.

| Referrer | References | Its verdict | Disposition |
|----------|------------|-------------|-------------|
| 2611120240-content-expansion-synthesis-eval.md | target (as a source lens) | Revise | Review candidate — likely shares the "no persistence beyond clears" premise and predates ledger/reputation |
| 2611120214-new-destinations-imagine.md | target (sibling lens) | Revise | Review candidate — sibling from the same orchestration, same date, same framework assumptions |

---

## Open Questions

- [x] Revise the imagination first (user chose revise, 2026-11-14), or go straight to a Proposal for one slice (e.g. trophies + fence priced by reputation, or key rooms as a second keycard sink)?
- [ ] Review the sibling idea docs and the synthesis eval as a batch, since they likely share the stale persistence premise?
