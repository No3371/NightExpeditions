# Night Set Pieces: Varied Nights Within an Area (Track D)

> **Status:** In Progress (Accepted 2026-11-14)
> **Author:** Claude Opus 5.5 (propose step)
> **Parent:** 2611140152-ef-ner-next-steps-proposal.md
> **Related Projex:** 2611140152-ef-ner-next-steps-proposal.md (parent, § D) | 2611140132-ef-ner-capability-boundaries-explore.md | 2611140112-loot-and-progression-proposal.md (closed, Rejected — inflation guard) | seed only, not consumed: 2611120214-night-run-shape-and-conditions-imagine.md

---

## Summary

Give some nights in an area one **set piece**: a special floor that replaces one ordinary floor and fits the area (Sump: dry ledge | rising water | rat warren; Annex: camera corridor | holding cells | break room; Foundry: shift change | pour floor | hound yard). About half the nights get one. Each area's three set pieces are built so that, taken together, they keep fights and loot per night where they are today.

**Recommended first slice:** (1) an ef-sim `tally` so fights and loot per night can be measured at all, then (2) the Sump's three set pieces only, with real mechanics. Annex and Foundry layouts stay unchanged, so their rows stay byte-identical. Sign-off is on a noise-band table. Effort: small for the EF tools, small to medium for NER. The main risk is economy creep from the "crowded" variants, which a one-sided +5% loot cap guards against.

---

## Problem Statement

### Current State

**Run layout.** All three areas share one template layout (`ExpeditionFramework/areas.json:39-42`): `floor` × `run.floors` (`unique: false`), then `final`. Only three room defs exist: `entrance` | `floor` | `final` (`areas.json:3-7`). Floors per area: Sump 4 (`areas.json:155`), Annex 5 (`:167`), Foundry 5 (`:179`). HUD shows "room x of `run.rooms`" (`areas.json:101`).

**Every floor plays the same way.** `floor.enter` → `enter_floor` (`rules.json:536-554`):
1. A forecast event scheduled at this depth wins (`:539-545`; 10% of the time it was "picked over", `:542`).
2. Otherwise `room_table` (`rules.json:479-526`) rolls d20 + `run.alarm / 2`. Carry-overs come first: `next_hot` → fight (`:481`), the `late` role → standoff (`:487`), `next_quiet` (`:492`). Then nat 1 → ambush (`:498`), nat 20 → stash with 3 searches (`:503`), ≤4 quiet with 1 search and alarm −1 (`:507`, `quiet_room` `:473-476`), ≤7 event from the area's `events` pool (`:511`), ≤10 cache with 2 searches (`:512`), ≤13 hazard (`:516`, `hazard` `:453-471`), and anything higher is a fight from the area's `fights` pool (`:520`).
3. At alarm 0, each floor is roughly: fight 35% | event 15% | cache 15% | hazard 15% | quiet 15% | stash 5%. Alarm pushes the roll toward fights.

**Fights.** `room_fight` (`rules.json:257-260`) includes Kade's 25% chance from depth 3 on rival turf (Annex, Foundry). Encounters are gated by `run.depth` (`areas.json:9-28`).

**Boss.** `final` → `enter_final` (`rules.json:557-596`): alarm ≥ 8 → boss plus 50% guard, engaged; else 15% boss away (`boss_away` event, `events.json:331`); else boss, possibly unaware at alarm ≤ 2.

**Area identity in data today.**

| Area | Fights pool (`areas.json`) | Own events | Vars that differ |
|---|---|---|---|
| Sump | rats, scav, knifer, rats_scav (`:157`) | sunken (`events.json:580`), tainted (`:809`) | hazard_dc 10, hazard d4, search_dc 8, loot_tier 0 |
| Annex | drone, looter, enforcer_annex, looter_drone, enforcer_looter (`:169`) | door (`events.json:612`), slots (`:850`) | hazard_dc 12, d6, search_dc 10, tier 1, rival_turf |
| Foundry | welder, slag_bot, hounds, enforcer_foundry, looter_bot, welder_bot, enforcer_welder (`:181`) | vent (`events.json:745`) | hazard_dc 12, d6, search_dc 8, tier 2, rival_turf |

Room flavor text: 21 keys per area (`{area}_room_stash` + quiet/cache/hazard/fight × 5 variants, `Localization/en.csv:422-442` for the Sump).

**What EF layout already supports** (EF `docs/areas.md:56-73`, engine `src/Core/ExpeditionRun.cs:287-305`):
- Slots: `room` | `tag` | `from`/`rooms` | `pool`. Keys: `count` (an expression, rolled once) and `unique` (default true).
- Picks are by room `weight` among rooms whose `when` holds. A slot with nothing left adds fewer rooms, so an empty pool shrinks the run.
- Room `when` is checked at layout build. It can read `memory.`, `game.` and area vars, but not depth (EF `docs/rooms-events.md:35`).
- Order in `Begin` (`ExpeditionRun.cs:275-285`): vars, then player, then `BuildLayout`, then `run_start`. So a layout `count` can read a var rolled in `vars`, and `vars` may roll dice (EF `docs/areas.md:52`).
- Each layout pick calls `Roll(total)` once, even when there is a single candidate (`ExpeditionRun.cs:297`). In the sim that draw is `random.Next(1, s+1)` (EF `tools/EfSim/PackRun.cs:217`). **Swapping a one-room slot for a same-count pool slot keeps the number of RNG draws.**
- An area's `layout` replaces the template's whole layout. There is no deep merge (EF `docs/packs.md:202`). So one area can change its layout while the others stay byte-identical.
- `say` with `variants` rolls a random line (EF `docs/text.md:53`), which costs RNG.

The parent's § D claims hold: "pool/tag/from slots with count/unique ✓, NER uses 3 rooms ✓". One correction: "same budget of fights" is not automatic. A set piece swaps a ~35%-fight floor for a fixed scene, so each variant needs a stated budget.

**Today's numbers** (ef-sim at committed seeds, `sim.json:194-268`, NER `46d7d4c`; output identical to the C-proof baseline):

| Area | Rows | Mean cleared | Mean KO | Key rows (cleared / KO) |
|---|---|---|---|---|
| Sump | 12 | 52.4% | 24.2% | random 20.9/64.7 · handmade careful 42.4/5.8 · handmade greedy 64.9/19.9 · knife greedy 24.4/44.9 |
| Annex | 20 | 23.7% | 38.8% | random 10.0/76.1 · smg-5med careful 38.9/14.9 · smg-5med greedy 53.4/31.0 · handmade greedy 6.3/47.1 |
| Foundry | 7 | 39.2% | 36.3% | random 6.8/78.6 · smg-5med careful 34.3/17.9 · smg-5med greedy 46.4/37.3 · shotgun greedy 54.0/31.2 |

**Measuring gap.** ef-sim prints only cleared / KO / extracted per row (EF `docs/testing.md:56-64`), plus a hash with `--digest`. Fights per night and loot per night are **not measured** today. The night log carries `run.kills` and `run.credits_found` (`kit.json:218-219`), but only as a hash input. `run.found_items` is engine-kept (EF `ExpeditionRun.cs:477`). Nothing counts fights started.

### Gap / Need / Opportunity

Within an area, every night has the same shape: N rolls on one flat table, then the boss. The variety comes from the dice, not from places. The human answered the parent's open question with "proceed to D" and is satisfied with today's feel, so the job is to make nights *read* different while measured balance stays inside a stated band.

### Why Now?

Tracks A/B1/F are done. ef-sim now has `game`/`days`/`intel` rows and `--digest`. The noise-band + sign-off bar was accepted 2026-11-14. D is the first track meant to move feel, so it is the first to use that bar.

---

## Proposed Change

### Overview

**Mechanism (NER data only, no EF engine change):**

```json
"vars":   { ..., "set_at": "1 + dice(1, 3)" },            // Sump: set piece on floor 2–4
"layout": [
  { "room": "floor", "count": "run.set_at - 1", "unique": false },
  { "pool": "set_pieces" },
  { "room": "floor", "count": "run.floors - run.set_at", "unique": false },
  { "room": "final" }
],
"pools":  { ..., "set_pieces": ["floor", "sump_ledge", "sump_flood", "sump_warren"] }
```

- `floor` stays in the pool. With `weight` floor 3 and each set piece 1, about 50% of nights are plain (taste question 1). Nights keep the same room count, so the HUD's "of N" is unchanged and so is the number of layout draws. The only extra RNG draw is the `set_at` roll.
- Never on floor 1: the night opens as it does today.
- A set-piece room's `enter` = `enter_room` + the same forecast check as `enter_floor` (a scheduled forecast wins, keeping the map card's promise) + its own scene + `uncast late` + the free-search tail. Plan detail: factor `enter_floor`'s forecast and tail out into a shared effect so the two can't drift.
- At most one set piece per night (one pool slot). Re-rolls happen per night, not per floor.

### Variants

"Δ vs floor" compares the set piece to the plain floor it replaces, at alarm 0 (floor ≈ 0.35 fights, ≈ 0.65 searches plus drops). Text keys are en counts; zh doubles them.

**Sump** (wet, poor, rats; tier 0)

| Variant | What the player experiences | Mechanic | Δ fights | Δ loot | Text keys |
|---|---|---|---|---|---|
| **Dry ledge** (quiet stretch) | "A dry ledge above the waterline. You get your breath back, but the water carries every sound ahead of you." | alarm −2, 1 search; the next floor rolls +2 (new `run.next_mod`, read in `room_table`'s mod) | −0.35 here, ~+0.1 next | ~+0.3 | 1 heading + 1 carry line = 2 |
| **Rising water** (gauntlet) | "The tunnel is flooding behind you. Wade through before it's chest-deep." | `hazard` at `hazard_dc` +1; pass by 5 → 1 search of a floating crate; fail → d4 harm (existing `hazard` lines) | −0.35 | ~−0.3 | heading + pass/fail = 3 |
| **Rat warren** (crowded hall) | "Nests in every pipe mouth. They come at you all at once. Past them, their hoard." | sure fight from `rats` / `rats_scav` (depth-gated as today), then 2 searches | +0.65 | +~1.4 + drops | heading + after-fight line = 2 |
| *Net (equal weights)* | | | ≈ −0.02 | ≈ +0.45 per set-piece night → ~+0.2 per night at 50% | 7 |

The Sump's net loot is slightly positive. The tally decides whether the warren drops to 1 search.

**Annex** (security offices, drones, enforcers; tier 1; Kade's turf)

| Variant | What the player experiences | Mechanic | Δ fights | Δ loot | Text keys |
|---|---|---|---|---|---|
| **Camera corridor** (quiet stretch) | "Cameras sweep a long, lit corridor. Time it right and nobody saw you." | sneak check (existing `sneak_dc`, `rules.json:41`); pass → `quiet_room`; fail → alarm +3 and a `drone` fight | ≈ ±0 (fail ~40%) | −0.3 | heading + pass/fail = 3 |
| **Holding cells** (lock-up) | "A row of cells. One isn't empty. The evidence lockers are right there." | event: let them out (ledger mercy, no loot) \| rifle the lockers (2 searches, alarm +2, ledger greed) \| move on | −0.35 | ≈ ±0 | heading + 3 choices + 3 results ≈ 8 |
| **Break room** (crowded hall) | "The guards' break room, mid-shift. Two of them look up from their cards." | sure `room_fight` (two-enemy encounter by depth; Kade's 25% kept), then 2 lockers | +0.65 | +~1.4 + drops | 2 |
| *Net* | | | ≈ +0.1 | ≈ +0.35 | ≈ 13 |

The holding cells feed the existing ledger, so reputation moves only through today's settle rules, with no new rep sources.

**Foundry** (heat, machines, workers, hounds; tier 2, so the highest inflation risk)

| Variant | What the player experiences | Mechanic | Δ fights | Δ loot | Text keys |
|---|---|---|---|---|---|
| **Shift change** (quiet stretch) | "The line stops. Workers file out, and for a minute the floor is yours. Then the next shift comes in." | alarm −2, **0 searches**; next floor rolls +3 | −0.35 here, ~+0.15 next | −0.65 | 2 |
| **Pour floor** (gauntlet) | "Slag pours cross the floor on a timer. Count it, then run." | `hazard` at `hazard_dc` +2, d6 harm; pass by 5 → 1 search | −0.35 | −0.4 | 3 |
| **Hound yard** (crowded hall) | "Scrap hounds' kennel. They smell you before you see them." | sure fight from `hounds`, then **1** search (tier 2 searches are worth more) | +0.65 | +~0.35 + drops | 2 |
| *Net* | | | ≈ +0.03 | ≈ −0.25 (deliberately ≤ 0) | 7 |

**Total cost, all three areas:** 9 rooms, 1 event (holding cells), 1 shared effect, a `run.next_mod` term in `room_table`, about 27 en + 27 zh keys, a README section, and sim rows (below).

### Balance Target

The human is satisfied with today's feel and rejected loot inflation, so the targets are "invisible in aggregate, felt per night".

| Measure | Level | Target band | Hard rule |
|---|---|---|---|
| Cleared %, KO % | each of the 39 rows | Δ within **±3 pp** = noise | 3–5 pp: flag and explain; >5 pp: needs explicit sign-off |
| Cleared %, KO % | area mean over its rows | within **±1.5 pp** | — |
| Fights / night (tally) | area, all rows | within **±5%** | — |
| Searches + items found / night (tally) | area | within **±5%** | **never above +5%** (one-sided inflation cap) |
| Credits found / night (tally) | area | within **±5%** | **never above +5%** |
| Per variant (pinned rows) | one row per variant | crowded hall: KO ≤ today +5 pp, finds ≤ +1.5 / night; quiet stretch and gauntlet: KO ≤ today +3 pp | the three together must hit the area band |

**Why ±3 pp.** Same-config rows at different seeds today spread by up to 1.6 pp cleared and 2.0 pp KO: Annex random at 10.0 | 9.4 | 9.0 | 8.4 | 8.6 cleared and 74.8–76.8 KO; Foundry smg-5med greedy at 46.4 | 46.3 | 45.7 and 36.0–37.3. The binomial 2σ of a difference between two 2000-run rows is ≤ 3.2 pp at p = 0.5. Area means average 7–20 rows, so ±1.5 pp there is still ≥ 3σ. Tally means over 2000 runs have SE ≈ 0.02 fights, so ±5% is far above noise and is a design band.

**How it's measured:**
1. **ef-sim `tally` (EF `tools/EfSim`, prerequisite).** sim.json gets a top-level `"tally": ["fights", "kills", "found_items", "credits_found"]`, and `run --tally` prints the per-row mean of those `run.*` vars at run end as a second table after the main table. The main table stays an exact prefix, as `--digest` does today. Draws no RNG. NER adds a `run.fights` counter (+1 in `room_fight` / `fight_now` / boss engage). That is a var write only, invisible to the digest (EF `docs/testing.md:77`).
2. **Before:** the tally at committed seeds on today's NER. The table is the one above.
3. **After:** the same, plus **new rows** pinning each variant (3 per area as built; careful bot; mid kit: Sump handmade, Annex/Foundry smg-5med). The pin is a room `when` on `memory.ne_sim_set_piece` (0 = normal weighting), seeded by the row's `memory.start`. Each row adds ~4 s.
4. **Digest:** for areas whose layout did not change, `--digest` lines must stay identical, which proves the change is isolated. Changed areas are expected to differ.
5. `lint --strict` stays clean, and every new key has en + zh.

**Sign-off format** (one page per slice, which the human ticks):

```
## Sump set pieces: balance sign-off
Rows (12 existing + 3 pinned)       cleared  today→new   KO  today→new   band
ne_sump random (sim.json:194)                20.9→21.4 (+0.5)   64.7→64.1 (−0.6)  ✓ noise
ne_sump handmade greedy (:207)               64.9→63.0 (−1.9)   19.9→21.2 (+1.3)  ✓ noise
...
Area mean                                    52.4→52.0 (−0.4)   24.2→24.6 (+0.4)  ✓ ±1.5

Per night (tally)        today   new    Δ%     band
fights                   2.10    2.12   +1%    ✓ ±5
items found              3.40    3.52   +3.5%  ✓ ≤+5
credits found            41      42     +2.4%  ✓ ≤+5

Pinned variant rows      cleared  KO     fights  found
dry ledge                 …        …      …       …
rising water              …
rat warren                …        (≤ today +5pp KO)

What you'll see: one sample log per variant (a few lines each)
Annex/Foundry digest lines: identical ✓
[ ] Sign off as measured   [ ] Adjust: ________
```

(Numbers above are illustrative placeholders, not measurements.)

### Approach Options

#### Option A: Flavor only (same fights, same table)
- **Description:** each area's layout becomes `{ "pool": "floors", "count": "run.floors", "unique": false }`, pooling `floor` with 3 flavor rooms. Each flavor room's `enter` = one fixed heading line (no `variants`) + `enter_floor` unchanged. The draw count is identical, so the cleared/KO table is expected **byte-identical** and the digest differs only by log lines.
- **Pros:** the strongest balance proof (no band needed); cheapest (~3 keys per room, 9 rooms ≈ 27 + 27 keys); zero economy risk.
- **Cons:** the player only reads a different first line. The room still rolls the same table, so a "flooded stretch" can turn out to be a quiet nap. Thin, and the text can contradict the roll.
- **Effort:** small (NER only; no tally needed).

#### Option B: NER mechanical set pieces (recommended)
- **Description:** the mechanism and variants above, one area per slice, behind the tally and the noise-band sign-off.
- **Pros:** nights feel different (the warren *is* a fight, the ledge *is* a rest). Pure NER data plus one small EF tools addition. Each area ships alone, with untouched areas proven byte-identical by digest.
- **Cons:** balance moves (within band by design, but it moves). It needs the tally first, and it changes `room_table` (`next_mod`) and `enter_floor` (shared factor-out).
- **Effort:** EF tally small (1 tools file + `docs/testing.md`). Sump slice small–medium (layout, 3 rooms, 1 shared effect, ~7 + 7 keys, 3 rows, README). Annex adds an event (~13 + 13 keys). Foundry is like the Sump.

#### Option C: EF branching (`insert_room` / choose a path)
- **Description:** EF runtime room insertion or a fork ("the flooded way or the long way round"), so set pieces are chosen, not dealt.
- **Pros:** gives the player agency over the night's shape.
- **Cons:** an engine change (layout is fixed at `Begin`, `ExpeditionRun.cs:280`), HUD "of N" semantics, and sim bot rules for forks. Heavier. **Deferred**, and revisited only if B lands and the human wants choice.
- **Effort:** medium–large.

### Recommended Approach

**Option B, first slice = EF tally + Sump only.**
- The Sump is the entry area with tier-0 loot, so it has the lowest inflation stakes and the clearest identity.
- An area-level `layout` override leaves the template untouched, so Annex and Foundry digest lines stay identical. That proves isolation for free.
- After sign-off, the Foundry follows (same shape, loot net ≤ 0), then the Annex (it adds the holding-cells event).
- If the human wants zero balance movement, fall back to Option A for all three areas. It also works as a later text pass on top of B.

---

## Impact Analysis

### Affected Areas
- NER `ExpeditionFramework/areas.json`: Sump `vars.set_at`, Sump `layout` override, `set_pieces` pool, 3 room defs (later Annex/Foundry).
- NER `rules.json`: `enter_floor` forecast and tail factored into a shared effect; `room_table` mod gains `+ run.next_mod` (reset after use); `run.fights` counter.
- NER `events.json`: Annex holding cells (later slice).
- NER `Localization/en.csv` + `zh.csv`: ~7 keys each for the Sump; ~27 each for all three areas.
- NER `sim.json`: `tally` key, 3 pinned rows per area. README: a set-piece section plus row docs.
- EF `tools/EfSim` (`SimConfig.cs`, `PackRun.cs`) + `docs/testing.md`: `tally` / `--tally`.

### Dependencies
- Depends on: EF tally (new, small). Accepted noise-band bar (2026-11-14).
- Unaffected: Track C (text params, `hit.*`), Track E (night consequences). Set pieces are a natural host for E's "darker room during a blackout" later.

### Risks

| Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|
| Loot creep from crowded halls (economy inflation) | Med | High (human-rejected direction) | One-sided +5% cap on finds/credits; the Foundry is designed to net ≤ 0; the tally decides search counts before ship |
| A forecast scheduled on the set-piece depth gets lost | Med | Med (broken map-card promise) | The set piece runs the forecast check first; a scheduled forecast wins and the set piece is skipped that night |
| `next_hot` / `late` / `next_quiet` carry-overs land on a set piece | Med | Low–Med | The plan decides: honor `next_hot` (fight first, then scene) and defer `next_quiet` / `late` to the next plain floor |
| `set_at` roll shifts RNG, so every changed-area row's table differs | Certain | Low | Expected. The noise band replaces byte identity; unchanged areas are proven by digest |
| A pinned-row memory key (`ne_sim_set_piece`) ships in game data | Certain | Low | Reads 0 in real play (normal weighting); documented in README as test-only. Alternative: pin by weights in a sim-only mod overlay if EF supports `--mod` on run |
| Text contradicts the dice (e.g., ledge then ambush) | Low | Low | Set-piece scenes are fixed, not table rolls |
| zh lines lag | Med | Low | Lint `--strict` flags missing keys; en + zh in the same change |

### Breaking Changes
No save or memory format changes. Sim results move for changed areas (within band, by sign-off). `run.rooms` and the HUD "of N" are unchanged.

---

## Open Questions

- [x] **How often?** → about one in three nights (human, 2026-11-14; overrides the proposed half — plan sets the set-piece roll to ~1/3). Should about half the nights get a set piece (proposed), most nights, or only about one in three?
- [x] **Forecast or surprise?** → stay a surprise; no map-card hint (human, 2026-11-14). Should the map card ever hint at tonight's set piece ("the Sump is flooding tonight"), or should set pieces stay a surprise when you walk in?
- [x] **First slice:** → EF tally + Sump with real mechanics, as proposed (human, 2026-11-14). Sump with real mechanics (proposed), or flavor-only text across all three areas first, with no balance movement at all?
- [x] **Sprint scope (human, 2026-11-14, "OK, sprint it, opus for plan, sonnet for else"):** the sprint also takes two balance asks: (1) the Foundry's knocked-out rate is lower than the Annex's; fix it so the Foundry area mean KO ends at least 3 pp above the Annex mean (beyond noise), without raising Foundry loot or changing the Annex ("Clearly above"); (2) limit intel: each area shows at most floor(rooms/2) map cards per day in total, across all its slots, with a priority order when more roll ("All cards per area").
- [x] **Any variant to cut or swap on sight?** → keep all nine (human, 2026-11-14). (dry ledge | rising water | rat warren · camera corridor | holding cells | break room · shift change | pour floor | hound yard)

---

## Next Steps

If accepted:
1. `/plan-projex.md` in EF `.projex/`: ef-sim `tally` + `--tally` + `docs/testing.md`. Acceptance: existing NER, Showcase and Stub output unchanged without the flag.
2. `/plan-projex.md` in NER: `run.fights` counter + baseline tally (byte-identical table, since it is a var write only), then the Sump set pieces + pinned rows + en/zh + README. Acceptance: the sign-off page above, all bands met, Annex/Foundry digest identical.
3. Human sign-off on the page, then in-game play of a few Sump nights.
4. Foundry slice, then Annex slice, same gate. Option C stays deferred.

---

## Appendix

### Research / References
- EF `docs/areas.md` § Layout, § Pools; `docs/rooms-events.md:24-36`; `docs/run-flow.md:6-25`; `docs/testing.md:51-110`; `docs/text.md:53`.
- EF `src/Core/ExpeditionRun.cs:275-305` (Begin order, BuildLayout), `:312` (Roll); `tools/EfSim/PackRun.cs:199-217` (seeded RNG).
- ef-sim run at NER `46d7d4c`, committed seeds: output identical to the C-proof `base/NER-run.txt` baseline.

### Alternatives Considered
- **Per-floor pool with set pieces at low weight** (no `set_at`): this allows 0–N set pieces per night, because `unique: false` is per slot. Night shape varies too much and the budget is harder to hold. Rejected for "at most one".
- **Sibling variant areas** (the seed imagine doc's "Long Night", "Skeleton Crew"): these are new map destinations, not variety within an area, and they multiply the map. Out of D's scope.
- **Night-wide conditions via intel** (the seed's "Tonight cards": flood rising, blackout): a broader feel change that touches every floor. A natural follow-on that could host set pieces, but too big for a first slice.
- **Depth-gated set pieces via room `when`**: not possible, because `when` is checked at layout build with no depth. The `set_at` var covers placement.
