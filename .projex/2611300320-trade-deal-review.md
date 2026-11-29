# Review: trade deal plan (T3)

> **Status:** Complete
> **Reviewer:** Claude Opus 5.5 (review-projex subagent, trades orchestration)
> **Parent:** 2611300304-trade-deal-plan.md
> **Targets:** 1 | **Related Projex:** 2611300304-trade-deal-plan.md | 2611291852-trades-after-dark-imagine.md (§ T3, Challenges, Open Unknowns) | 2611300305-trade-tools-keys-plan.md (T1 kits) | 2611300304-trade-eye-first-three-plan.md, 2611300304-trade-eye-other-six-plan.md (T2 `val.trade_X`) | ExpeditionFramework 2611300256-game-start-reads-plan.md (E1/E5) | 2611291818-steady-nerve-plan.md

---

## Summary

Pre-execution Deep review of the T3 plan. The shape holds: a handshake Deal built from plain effects, bribe's DC, a trigger no existing kit can reach, and a gate proof placed before any new row. The gate facts and the verified Open Unknowns were re-derived from EF/NE source and they hold. Three defects would make execution fail or measure the wrong design:

- **Regulars count tonight.** Memory writes are readable at once, so after the first sale every later Deal that night is DC 3, and orders and the round stop also open that night.
- **The chemist rows have nothing to sell.** T1's `chem` kit, written in the same commit, carries no drugs, so the chemist rows Deal nothing and V8 fails.
- **Stock prices ignore the game's own values.** Raw meat is priced at 16 against a game value of 159, so for most food and meat Deal is a loss, which is the "bribe with extra steps" case the imagine doc warns about.

The brief's ButcherHunt digest check is also missing. D1, D2 and D4 are justified by evidence. D3 needs one KO bound tightened and needs a rule for what happens on a floor miss. Verdict: Revise.

**Verdict counts:** Valid: 0 | Revise: 1 | Expand: 0 | Archive: 0 | Abandon: 0
**Ripple:** 5 referrers, informational only; one fix point is shared with the T1 plan (`chem` kit)

---

## Targets

| # | Document | Type | Age | Tier | Verdict | Note |
|---|----------|------|-----|------|---------|------|
| 1 | 2611300304-trade-deal-plan.md | Plan (Ready) | 0 days | Deep | Revise | 4 must-fix edits before execute; design core sound |

---

## 2611300304-trade-deal-plan.md

> **Verdict:** Revise

**Recon (independent, before reading the plan):**

- NE `master` = `927a8ae` (plan commit), patrol close `bf11eac` landed. No NE commit since. EF `main` has started game-start-reads execution (`0933307`); it is not closed.
- Standoff (`ExpeditionFramework/events.json` `standoff`): ambush (no `when`, always offered), sneak, bribe (DC 6), feed, smokes, talk_down, bait, smoke_slip, hand_back. No `enter`.
- Carts (EF `docs/items.md` § Trading): `budget`, `asks_percent`, `pays_percent` (one number each), `stock`. No buy filter. `src/Game/TradeCounter.cs:223` `clientBuyingTagList.Add("ALL_TYPE")` is unconditional. The game supports `clientBuyingIdList` and `willAcceptItem` (decompile `:50206`, `:111265`).
- ef-sim trade (`tools/EfSim/KitBridge.cs:210-212`): `OpenTrade` returns `bridge.trade.opens`, and `CloseTrade` gives `Bought` empty and `CashChange = -rand(0..lose_cash_up_to)`. NE bridge: `opens true, lose_cash_up_to 29`. A window sale can't be measured.
- Run flow (EF `docs/run-flow.md` step 4): a trade does not hold the choice open; only keypads delay it. `EndEvent` clears enemies (`ExpeditionRun.cs:686-694`).
- Memory (EF `docs/memory.md` § When it is saved): "A write goes into the save straight away". ef-sim's `MemoryStore` is one store per run, so a write is readable in the same run.
- Digest (`tools/EfSim/RunDigest.cs`) hashes log lines, night lines, memory, rep, credits, items and ground. It does not hash offered options, so offering an unpressed button moves no digest.
- Pools: `PackLoader.DefPool.Pick` filters by `When` before summing weights.
- Kits carrying any proposed `#trade_stock` id: only `hm-dose` and `smg-dose` (caffeine, fanta, dream, nightmare). Their bots (`doser`, `doser_p`) have a standoff `ambush` rule that always fires. `random2` carries `cup_noodle ×2` and `bottled_water ×2`, and no proposed stock.
- Game values (`unitValue`, decompile item factories): small/bottled/large water 4/5/9 | water_ration_small/ration 15/30 | cup_noodle 20 | cat_bar 15 | li_eat_snackbar 17 | processed_meat 25 | processed_cheese 20 | ribwich 150 | raw_meat 159 | small_raw_meat 65 | fat_meat 40 | meat_scrap 12 | morsel 30 | small_morsel 15 | caffeine_pill 10 | fanta (FentanylPill) 12 | dream_dust 18 | nightmare_dust 36.
- T1 plan kits (`2611300305-trade-tools-keys-plan.md` Step 7):
  - `water`: knife, bandages, `bottled_water ×3`, strips.
  - `chem`: knife, bandages, `chem_scanner`, `bottled_water ×2`, `coffee_bean`, **no drug**.
  - `ranch`: cleaver, `nutrifruit ×6`, pen, `rat ×2`.
  - `fence`: heavy pistol, 2 ammo, 3 keycards, 60 credits.
  - `farm`: `water_ration_small ×2`, seeds.
  - T1 also adds `nutrifruit` to `#food`.
- T2 plans define `val.trade_water_merchant | apprentice | rancher | chemist | fence | …`, which match plan A2. EF plan E5 pin `"game": { "start.X": 1 }` matches A3.
- steady-nerve's edge goes only to the 21 checks on its list, so `deal`, `buy_out` and `sell` are excluded by construction.
- ButcherHunt (`../ButcherHunt/sim.json`) extends `night_expeditions:night_base` and kits. It has no standoff, and its kits hold no stock.

**Drift:**

| Assumption/Ref | Then | Now | Impact |
|----------------|------|-----|--------|
| Regulars are a later-night effect (C3 "a later standoff", DC 3 "Regulars know you", carry row "build up night over night", Risks "round stop rare outside the carry row") | Assumed | `memory.*` writes are readable at once, in game and in ef-sim. The first sale tonight sets `memory.ne_regulars_<area>` = 1, so for the rest of that night: Deal DC 3 (90%, easier than a bribe), regulars greeting, the 2nd sale places an order, the 3rd can fill it (+20), and `round_stop` enters the pool. This happens in every single-night trader row | **Major**: breaks the "never easier than a bribe" rule D3 rests on, and Step 8's safety numbers would measure a stronger Deal than the one designed |
| A1 `chem` carries `dream_dust` | Assumed (verify in Step 0) | T1's `chem` kit has no drug. `bottled_water` sells only for the water merchant, so both chem rows in each area (Sump unpinned and pinned, Annex, Foundry) can sell nothing. V8 (`deals` > 0 in chem rows) fails. The fallback in Risks only names the failure | **Major**: known false at plan time (same commit) |
| `stock_price` set by the pack because "The game reports a price only for weapons" | Flat prices 2–25 | That statement is true for EF's `item.price` read, but the game's `unitValue` is in the decompile. Plan vs game: raw_meat 16/159, ribwich 10/150, small_raw_meat 8/65, morsel 4/30, water_ration 10/30, cup_noodle 6/20, processed_meat 12/25, nightmare_dust 25/36; bottled_water 10/5 (container only). The peddler pays 80% of value. A rancher's own meat at 150% (24) fetches a sixth of what the peddler pays. `order: "-val.deal_unit"` also sells the dearest unit into the purse, so a lookout (purse 8) takes the dream dust | **Major** (design validity): for food and meat, Deal costs instead of paying, which is imagine § Challenges' cut-down case ("bribe-with-extra-steps"). Water and drugs sell at 1.4–3× value, a small pump the plan never sizes |
| Brief checks for every closed step | ef-sim lint/digests for NE **and ButcherHunt (`--with ../NightExpeditions`)** | Verification has NE only. ButcherHunt loads NE's `night_base` and kits. `kit.json` `run_end` changes (rep_book `n`) | Minor in risk (`n` unchanged at `rep_dealt` 0), but a mandated check is missing |
| Imagine § Challenges quote | Plan Step "Safety target": "a fifth button with better odds" | Doc: "must not be a fifth button with the **same** odds. Its difference: it pays…, takes bag space…, leaves someone who remembers" | Minor: at DC 6, Deal *has* bribe's odds, so its whole distinction is payment, which the price drift above erodes |
| Imagine T3 area demand | "water and food in the Sump at 150%; drugs and smokes in the Annex; meat anywhere" | Plan uses one premium (own goods 150%, bag 100%) in every area. Not a recorded decision (D1–D4 silent) | Minor: undocumented scope cut |
| Buy them out adds `run.rep_paid` | — | `kit.json:368`: black market +0.25 per `rep_paid`. C6 and the reputation.md row mention only the lower level | Minor: docs/criteria gap |
| `#food`/`#water` items with no `stock_price` (T1's `nutrifruit`; any pack's added food/water tags) | — | `uses.select` takes all `#food` for the apprentice and all `#water` for the water merchant. An item without `stock_price` → `deal_unit` 0 → a button "X, for 0 credits" that hands the item over for nothing | Minor: filter needs `item.stock_price > 0` |
| Verified unknowns (cart from standoff ✓, no buy filter ✓, sim can't sell ✓), gate facts (found never carried ✓, when-false pool ✓, named bots ignore unknown ids ✓), `run.tip` 25/60/80 ✓, `area_no` 1–4 ✓, `drop_credits` ✓, careful rule indices (reload 9 → deal 10, sell 15) ✓, `matched.py` `EXCLUDED` dict ✓, CSV format ✓, filter grammar `any`/`all`/`when` ✓, `item.#tag` and item-scoped `val` in `order` ✓ (NE `combat.json:265`) | — | Hold | None |

**Checks:**

- **Validity ✓.** The problem stands, the handshake approach is sound, and the prerequisites are as stated.
- **Accuracy ✗.** A1 is false, the price premise is wrong, and the imagine doc is misquoted.
- **Completeness ✗ (minor).** The ButcherHunt check, the area-demand cut and the buy-out rep effect are missing.
- **Value ✓.** It is the only trade idea about being a shopkeeper.

**Decisions D1–D4 against the human's request** ("T1, T2, T3 of the imagine doc", brief defaults):

- **D1 handshake, no window: justified.** The source shows three things:
  - carts have no buy filter (`ALL_TYPE`);
  - one `pays_percent` can't price own goods at 150% beside bag goods at 100%;
  - ef-sim can't produce a sale, so a window Deal would read 0% in every row and the safety target couldn't be measured.

  The fantasy holds (sell your way past, regulars, orders, rounds), and the window is scoped as an EF follow-up, which fits content-driven growth and the brief's EF serialization. It is still the most visible change from the doc's T3 ("opens the trade window"), so the orchestrator should name it to the user as a recorded default, not as a question that blocks execution.
- **D2 pocket goods own-only: justified.** It is the only way found to keep the 13 `random2` rows still while bag access stays the rule elsewhere. The rejected alternatives are named.
- **D3 safety: partly.** Ceiling enforced, floor reported. Two gaps:
  - The Sump KO ceiling is the SMG careful row's KO. The brief says "near the handmade pistol (8% KO)", so a Sump trader at around 2% KO passes the ceiling while being much safer than "near handmade". Add a Sump KO lower bound: KO ≥ handmade KO − 3.0.
  - T3 is the last stage the human asked for, and the brief judges the target on the cumulative result. "Floor miss → the gap is T4/T7's" defers to ideas outside this orchestration. A floor miss after T3 should be reported to the user as an open result.
- **D4 Commissary out: justified.** Theft job, fixed rooms, empty event pool. The doc's "Commissary's back door" stop is dropped and recorded in Out of Scope.
- **Q6:** honoured. Deal is a new standoff action, bribe/talk odds are untouched, and Nerve can't reach it (allow-list).

**Challenges:**

- *What single change most threatens it?* → **landed.** In-run memory visibility turns "regulars" into a same-night discount, and every safety number in Step 8 would be read off that design (evidence: EF `docs/memory.md`, `KitBridge` `MemoryStore`).
- *If authored fresh today, what would differ?* → **landed.** An author reading T1's kits (same commit) would add a drug-carrying chem kit, as Step 7 already does for `ranch-meat`. One reading the decompile's `unitValue` would not price raw meat at a tenth of its worth.
- *What makes it obsolete tomorrow?* → **held.** EF `carts.buys` would add the window as an extra on top of the handshake, not replace it; the plan already scopes that follow-up.

**Actions (must-fix before execution):**

- [ ] **M1 Regulars from earlier nights only.** For example:
  - `deal_regular` also adds 1 to `run.regulars_tonight_<area>`;
  - `val.regulars_here` reads `memory.ne_regulars_<area> - run.regulars_tonight_<area>`;
  - or write the memory in `run_end` from a run count.

  `deal_order` likewise: the order-placing branch should test regulars from before tonight, not after this sale. Also:
  - say in C3 that orders and the round stop start on a later night;
  - reword the Risks line on `round_stop` rarity;
  - V8: `round_sales` > 0 only in the carry row and 0 in the 11 single-night rows (a cheap proof of the fix).
- [ ] **M2 Drug stock for the chemist rows.** Add kit `chem-dust` (T1 `chem` + `dream_dust ×2`, the imagine doc's `chem` kit) beside `ranch-meat`, and use it in the 4 chem rows. Correct A1 to what T1 actually carries; leave T1's plan untouched.
- [ ] **M3 Ground `stock_price` in the game's `unitValue`**, and record the table in Context. Then decide, and write down in a D5:
  1. whether high-value meat (raw_meat, ribwich, small_raw_meat, morsel) stays stock while purses are 2×`drop_credits` (scav 20 … welder 100);
  2. the ordering: cheapest first, best purse fit, or `each: true` so the player picks;
  3. the water/drug premium against shop prices (the money pump the imagine doc names).

  Also add `{ "when": "item.stock_price > 0" }` to both `uses.select` filters (`deal`, `round_sell`).
- [ ] **M4 Brief checks.** Add a V-row for ButcherHunt: `dotnet $sim lint ../ButcherHunt --with <work-root> --strict` and `run --digest` against a base captured in Step 0, identical. Optionally add EF sample-pack digests for completeness; NE-only data can't move them.

**Actions (lesser):**

- [ ] L1 Record T3's per-area demand (Sump water/food, Annex drugs, meat anywhere) as a D-decision, or implement it as an area factor in `deal_unit`.
- [ ] L2 Fix the misquote ("same odds", not "better odds"). The rationale for DC 6 should rest on the payment, bag and memory difference.
- [ ] L3 D3: add a Sump KO lower bound (≥ handmade careful KO − 3.0) to the ceiling. On a floor miss after Step 8, the execution log flags it for the user (last stage of T1–T3), not only "T4/T7".
- [ ] L4 C6, reputation.md and balance.md: Buy them out also raises black market +0.25 (`rep_paid`). Either list it or drop the `rep_paid` add.
- [ ] L5 Orders: the stored text is the item sold but the match is by kind ("did you bring Dream Dust?" is filled by a caffeine pill). Store a kind word (4 text keys) or match by id.
- [ ] L6 C10: "+20 lines" assumes no section comment line. Allow equal deltas across locales instead of exactly +20.

---

## Ripple

> Referrers of the non-Valid target, found by filename search. Depth 1.

| Referrer | References | Its verdict | Disposition |
|----------|------------|-------------|-------------|
| 2611291852-trades-after-dark-imagine.md | header "Plans from this doc" | Revise | Informational: parent; nothing to change |
| 2611300304-trade-eye-first-three-plan.md | related/downstream | Revise | Informational: T3 reads its `val.trade_*` names (held) |
| 2611300304-trade-eye-other-six-plan.md | related/downstream | Revise | Informational: as above |
| ExpeditionFramework 2611300305-game-start-reads-review.md | downstream consumer | Revise | Informational: E5 pin shape holds (A3) |
| 2611300305-trade-tools-keys-plan.md (not a filename referrer) | supplies kits A1 rests on | Revise | Review candidate only if M2 is fixed in T1 instead of here. Recommended: fix in this plan |

---

## Open Questions

- [ ] D1 (no trade window in T3; EF `carts.buys` follow-up) is the largest visible departure from the doc's T3. The orchestrator names it to the user as a recorded default; it does not block execution.
- [ ] M3's meat decision: should high-value meat be Deal stock at all while purses stay at 2× `drop_credits`? This is design, but small; the plan author can decide and record it unless the orchestrator wants the user's view.
