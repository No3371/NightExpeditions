# Review: trade eye, phases 1 and 2

> **Status:** Complete
> **Author:** Claude Opus 5.5 (review-projex subagent)
> **Parent:** 2611300304-trade-eye-first-three-plan.md
> **Reviewer:** Claude Opus 5.5 (review-projex subagent, pre-execution)
> **Executed:** phase 1 → 2611300304-trade-eye-first-three-walkthrough.md (M1 and L1–L7 applied); phase 2 → 2611300304-trade-eye-other-six-walkthrough.md (M1 and L1–L3 applied; L8's `phase2/` scratch folder replaced by the orchestrator's); both phases closed, so this review closes with phase 2
> **Targets:** 2 | **Related Projex:** 2611300304-trade-eye-first-three-plan.md | 2611300304-trade-eye-other-six-plan.md | 2611291852-trades-after-dark-imagine.md (§ T2, Shared EF infra, Measuring a trade, Challenges, Open Unknowns) | 2611300305-trade-tools-keys-plan.md (T1, executes first) | 2611300320-trade-tools-keys-review.md | 2611300304-trade-deal-plan.md (T3) | 2611300320-trade-deal-review.md | ExpeditionFramework 2611300256-game-start-reads-plan.md, 2611300305-game-start-reads-review.md

---

## Summary

Both plans hold up against NE `master` 927a8ae (nothing has changed since they were written), T1 as written, and the EF `game.start` plan as written. Every anchor, effect shape, tag, enemy tag, item id and decompile claim I checked resolves. The identity design (each new term sits behind a `val.trade_X` that is 0 in every existing row, `&&`/`||` short-circuit, no new draws) is sound, and the ef-sim source confirms it: one `Random` per row, digest excludes `run.*`, NE pins `lose_carried`. Each plan has one defect that would fail its own verification as written. Both are small edits, so Revise rather than send back.

- **Phase 1 M1:** no chemist kit carries a dose (T1's `chem` has no `dream_dust` or painkiller), so `dose` is never offered. V4 (`expect.offered` += `dose`) and C7 (`doses_given` > 0) fail.
- **Phase 2 M1:** it says T3 is independent and "may execute before or after", but T3's rows pin `start.fence`, and phase 2's fence edges would move them. Phase 2 must run before T3, which is what the deal plan already requires.

**Verdict counts:** Valid: 0 | Revise: 2 | Expand: 0 | Archive: 0 | Abandon: 0
**Ripple:** 5 referrers. The deal plan needs action (kit reuse), and the other 4 are informational.

---

## Targets

| # | Document | Type | Age | Tier | Verdict | Note |
|---|----------|------|-----|------|---------|------|
| 1 | 2611300304-trade-eye-first-three-plan.md | Plan (Ready) | 0 d | Deep | Revise | M1: add a dose-carrying chemist kit + rows; else sound |
| 2 | 2611300304-trade-eye-other-six-plan.md | Plan (Ready) | 0 d | Deep | Revise | M1: must precede T3 (fence rows); farmer twins should use T1's `farm` kit |

---

## Recon (independent, both targets)

- **History:** NE HEAD `927a8ae` (the plans' own commit); patrol change `bf11eac` landed before it. No source commit since authoring. T1 (2611300305-trade-tools-keys-plan.md) still Ready, unexecuted. EF `2611300256-game-start-reads-plan.md` In Progress in worktree `projex/2611300256-game-start-reads`; its review is Revise (light), and none of its actions touch names T2 reads (ids, six upgrade keys, `start.X` pins).
- **NE events** (`events.json`): `tainted` (`enter` sets searches + `#water` hint; wade failure `cond` immune / sick), `sunken` (dive bleed `run.natural <= 3 && player.hp > 0`), `vent` (dash failure `pick_item #water` halves), `cooler`/`cooler2` → `take_stim` (`params { tested, second }`, `run.stim` = `arg.tested && run.natural <= 3 ? 5 : run.natural`), `standoff` (no `enter`; choices ambush, sneak `mod val.ergo`, bribe, feed, smokes, talk_down DC 7, bait, smoke_slip, hand_back), `stranger` (give DC 8, food DC 10), `peddler` (`values` `peddler_asks`/`peddler_pays` in `events.json`; `new_cart` after the wary/refuses sets).
- **NE shared effects** (`rules.json`): `standoff` runs `{ "event": "standoff" }`, resets `run.standoff_over`, optional `stranger_returns`, then the `!run.standoff_over` branch (describe, prompt, animal food hint). Every standoff in NE goes through this effect (areas 18, events 187/191, kit 256, rules 316/394/616). `meet_fight` is a `cond` with the first-strike dice first, then the `standoff`. Its callers (`room_fight` after `muster_room`, `rival_shows` after `muster`) muster first. `hazard` has `params { harder }` and DC `run.hazard_dc + arg.harder`. `sump_flood` calls `{ "hazard": { "harder": 1 } }`. `locker_owner` is `dice(1, 100) <= arg.percent`.
- **Tags:** item tags `dream_dust`, `painkiller` (`fanta_pill`) are in `consumables.json`. Enemy tags: `animal` on rats, snapper (Snapping turtle), scrap/scarred hound, and on the bosses brood_mother and slag_leader. `enforcer` only on `ne_enemy_enforcer`. `ne_enemy_rival` (Kade) is `human` + `rival`, with no enforcer tag and bribe 150. `ne_enemy_commissary_guard` is `human`, with no enforcer tag by design.
- **Decompile:** `water_guide`, `chemistry_guide`, `hydroponic_guide` are registered (`all.cs:15133-15136`) and given by the starts (`:96711`, `:96802`, `:96902`). There is no guide for any other trade.
- **EF/ef-sim:** `Expr` `||`/`&&` short-circuit (`src/Core/Expr.cs:338`, `:345`). A filter list (`["#a", "#b"]`) is valid `uses.select` (`docs/items.md`). Item ids are not linted. There is no "unused value" warning. Each row draws from one `Random(row.Seed)` across its runs (`PackRun.cs:244`). `RunDigest` hashes log lines, memory, rep, credits, carried items and the ground pile, but not `run.*`. NE `bridge.lose_carried` is fixed, so a knock-out draws nothing per item (`KitBridge.LoseCarried`). An unpinned `game.*` reads 0 (`KitBridge.GameValue`).
- **Sim:** 82 rows. `runs[3]` handmade Sump careful 999, `[4]` SMG Sump careful 999, `[8]` smg-5med Foundry careful 1092, `[10]` knife Sump careful 999, `[42]`/`[43]` handmade/knife Foundry careful 1092. 9 bots; 8 have `{ "when": "val.scene.standoff", "pick": ["feed", "smokes"] }`. Careful's standoff order is reload → feed/smokes → bribe (hurt) → smoke_slip/sneak (hurt or `shots_left <= 3`) → ambush. Neither careful nor greedy ever takes a drug. `matched.py` compares the reference table and digest lines by position, and the gate reads only `PAIRS`.
- **T1 as written:** kits `water` (knife, 3 bandage, 3 bottled water, 10 strips), `ranch` (cleaver, 6 nutrifruit, pen, 2 rats), `chem` (knife, 3 bandage, `chem_scanner`, 2 bottled water, `coffee_bean`), `fence`, `farm` (knife, 2 water ration, seeds). T1's settled decisions deliberately leave `dream_dust` out of every kit. T1 adds cooler `med_card` (`take_stim { tested: 2 }`), tainted `test_water`, standoff `decoy` (`val.ergo + 5`), stranger `seeds` (DC 8), and 15 rows `82–96`.
- **T3 as written:** reads `val.trade_{water_merchant,rancher,chemist,fence,apprentice}`. Its rows pin `start.water_merchant`, `start.chemist`, `start.rancher` and `start.fence`, the fence ones in the Sump, Annex and Foundry (`trade-deal-plan.md:533-544`). It requires both eye plans closed (`:97`). Its review M2 proposes a `chem-dust` kit (T1 `chem` + `dream_dust ×2`).

---

## 2611300304-trade-eye-first-three-plan.md

> **Verdict:** Revise

**Drift:**

| Assumption/Ref | Then | Now | Impact |
|----------------|------|-----|--------|
| A2/A3 and every effect anchor (`tainted`, `sunken`, `vent`, `cooler`, `cooler2`, `take_stim`, `standoff`, `meet_fight`, `sump_flood`, hint ids) | As described | Match `master` and survive T1's edits (T1 only adds choices, plus one `take_stim` text case) | None |
| Step 6 + C7 + V4: chemist twins on T1's chemist kit offer `dose`; `doses_given` > 0 | Implied by the imagine doc's `chem` kit ("2 dream dust") | T1's `chem` carries no `#dream_dust`/`#painkiller` (deliberate), and neither does `chem-guide` (T1 `chem` + guide). `dose` is never offered, `expect.offered` fails, and `doses_given` is 0 | **Major** |
| Decompile table (ids, `ResolveId`, `IsUnlocked ⇔ state 2`, upgrade prices, guides) | As cited | Re-derived: correct. The EF plan settles state values the same way | None |
| "Callers muster first" (meet_fight); "if/cond false draws nothing"; short-circuit | Claimed | Verified | None |
| V7 guide row == chemist twin (cleared, KO) | Assumed | Holds: the extra kit item draws nothing (fixed `lose_carried`, no `for_items` draw, load counts bag size). But after M1, the guide kit must be built on the same kit as the twin it is compared to | Minor |
| Withdrawal filter "ordinary people (no boss, no enforcer)" | No boss, no enforcer | It also takes in Kade (`rival`, not `enforcer`) and Commissary guards (not `enforcer`, by design) | Minor (design choice, not stated) |
| Row 4 = SMG Sump careful; knife/handmade rows | As cited | Correct | None |

**Checks:** Validity ✓ (the gap is real: nothing reads the trade; the approach rides EF E1/E3) | Accuracy ✗ (dose kit, Major) | Completeness ✓ with lesser gaps below | Value ✓ (T3 and phase 2 read its values; it blocks both)

**Challenges:**
- *What most threatens it since authoring?* T1 was finalized without a drug in `chem`. **Landed:** Step 6 cannot satisfy its own V4/C7. The sibling deal review hit the same gap from the T3 side.
- *Is identity really safe?* Held. Every new term is `val.trade_X && …`, a `val.eye_*` that is 0 when the trade is 0, or a constant replaced by an expression equal to it there (`harder`, the sneak `mod`). ef-sim confirms the row RNG and digest contents.
- *Would "never jumped by an animal" overclaim?* Partly. It covers `meet_fight` only. A room-table natural 1 (`ne_room_ambush`, `fight_now` close) and the warren still open on the animals' terms. The plan's mechanics are fine, but the docs must say "a standoff group".

**Must-fix before execution:**
- [ ] **M1 Dose stock for the chemist rows.**
  - Add kit `chem-dust` = T1's `chem` items + `{ "id": "dream_dust", "count": 2 }`, with the same credits and bag.
  - Add base + `start.chemist` twin pairs for it: Sump careful 999, and Foundry careful 1092 so `doses_given` is seen in both areas.
  - Build `chem-guide` on `chem-dust` (+ `chemistry_guide`) and compare it in V7 with the `chem-dust` Sump careful twin.
  - Keep the plain `chem` twins: they measure the eye without the dose.
  - Correct Assumptions with a line saying T1's `chem` carries no dose.
  - Coordination: T3's review M2 proposes the same kit name. Phase 1 executes first, so it owns `chem-dust`, and T3's M2 should reuse it. Two definitions would mean a duplicate key in `kits`.
  - If T1's review instead adds dust to `chem`, skip the new kit and say so in the log.

**Lesser (apply as logged deviations or leave):**
- [ ] L1 Withdrawal filter: add `|| target.#rival` (Kade has his own arc), or state that Kade and Commissary guards count as ordinary people. Smokes already reach both, so either is defensible. Choose it deliberately.
- [ ] L2 `docs/rules.md` and the `meet_fight` comment: "never jumped by an animal **group you meet**". A room ambush on a natural 1 still jumps you.
- [ ] L3 `cooler2` `stim` info is `tone: bad` unconditionally. For a chemist the bad outcomes are gone, so add a `when: !val.trade_chemist` on it, or a neutral info case.
- [ ] L4 The rancher's +3 reaches `sneak` but not T1's `decoy` (also a sneak, `val.ergo + 5`). Careful/greedy also `feed` first, and `ranch` carries 6 nutrifruit, so `eye_sneak` will barely register in the twins. Either add `val.eye_sneak` to `decoy`'s mod (identity-safe), or report in `docs/balance.md` that the rancher twin mostly measures `eye_unjumped`.
- [ ] L5 Step 7 band table: add a fallback row ("anything else: keep, report"). It has no row for "clear above SMG with KO fine", and no Foundry ceiling (Foundry SMG careful is `runs[8]`).
- [ ] L6 V11: add EF `tests/Sim` (the brief lists it for every closed step; no EF change here, cheap).
- [ ] L7 Naming: `ne_dose_ok` sits in the `ne_dose_*` family that `consumables.json` uses for the player taking a drug. Optionally `ne_dose_given` / `ne_action_dose*` is clearer. Not required.
- [ ] L8 Scratch: `.../trades-lockdown/ne-trade-eye/` is fine and distinct. Keep phase 2 in its `phase2/` subfolder as planned.

---

## 2611300304-trade-eye-other-six-plan.md

> **Verdict:** Revise

**Drift:**

| Assumption/Ref | Then | Now | Impact |
|----------------|------|-----|--------|
| Related Projex/Dependencies: T3 "independent of this plan, may execute before or after"; "Blocks: nothing" | Independent | T3 rows pin `start.fence` (Sump/Annex/Foundry). Phase 2's fence edges (`locker_owner` halved; locker/peddler lines) would move them, which fails C3 ("every row present before this plan ... byte-identical") if T3 lands first. The deal plan itself requires both eye plans closed | **Major** (ordering) |
| Hydroponic farmer twins on `runs[10]`/`[43]` (knife) | No farmer kit assumed | T1 defines `farm` (the farmer's start kit) with Sump careful 999, greedy 998 and Foundry careful 1092 rows. Phase 1 twins T1's own kits; phase 2 ignores `farm` | Minor |
| Row refs `runs[3]`, `[8]`, `[10]`, `[42]`, `[43]` | As cited | Correct (`[8]` = smg-5med Foundry careful 1092) | None |
| `peddler_pays`/`peddler_asks` in `events.json` `values`; `run.peddler_wary`/`peddler_refuses` set before `new_cart`; stranger DCs 8/10; `talk_down` 7; `locker_owner` | As cited | Correct | None |
| Snapper = only Sump water animal; `aquatic` read by nothing else | As cited | Correct (`ne_enemy_snapper`, "Snapping turtle"; no `#aquatic` reads) | None |
| T1's new stranger `seeds` (DC 8) | Not considered | Also a gift to a customer. The apprentice's −2 skips it | Minor |

**Checks:** Validity ✓ | Accuracy ✗ (the T3 independence claim) | Completeness ✗ minor (the `farm` kit, `seeds`) | Value ✓ (T2's "every trade feels seen"; T3 requires it closed)

**Challenges:**
- *What breaks it tomorrow?* T3 executing first. **Landed:** its fence rows would move, and C3 cannot pass. The fix is ordering, plus one line.
- *Does the gunsmith line stay neutral?* Held. The `say` arg `count_enemies(...)` draws nothing, so the table line equals the base. T3 does not read `val.trade_gunsmith`.
- *Are the rewritten `eye_unjumped`/`eye_sneak` identity-safe for phase 1's twins?* Held. They are logically the same for the rancher, and the `!any_enemy(target.#boss)` hoist draws nothing.

**Must-fix before execution:**
- [x] **M1 Ordering vs T3.**
  - Change Related Projex/Dependencies to "Blocks: 2611300304-trade-deal-plan.md (its `start.fence` rows read the fence's eye)".
  - The orchestrator runs phase 1 → phase 2 → T3, as the deal plan's Requires already says.
  - If T3 must go first instead, C3 has to exempt T3's `start.fence` rows explicitly, and V2's identity reference must be cut before them.

**Lesser:**
- [x] L1 Hydroponic farmer twins: pin `start.hydroponic_farmer` on T1's `farm` rows (Sump careful 999, Foundry careful 1092; greedy optional), the way phase 1 twins T1 kits. Keep the knife twin only if the knife-row comparison is wanted as well.
- [x] L2 Apprentice: either apply `- 2 * val.trade_apprentice` to T1's stranger `seeds` DC too, or say why the knowledge stops at food and medicine.
- [x] L3 V9 inherits phase 1's V11; add EF `tests/Sim` there (phase 1 L6).

---

## Ripple

> Referrers of non-Valid targets, by filename search across NE, EF, ZF and MrsHalloran `.projex`. Depth 1.

| Referrer | References | Its verdict | Disposition |
|----------|------------|-------------|-------------|
| 2611300304-trade-deal-plan.md | both | Revise | Review candidate, already reviewed (2611300320-trade-deal-review.md). Act: its M2 `chem-dust` should reuse phase 1's kit; its Requires (both eye plans closed) matches phase 2 M1 |
| 2611300320-trade-deal-review.md | both | Revise | Informational. Its ripple rows call both eye plans "held"; phase 1 M1 is the same kit gap seen from T3 |
| 2611300320-trade-tools-keys-review.md | both | Revise | Informational (in progress). If T1 is revised to carry dust in `chem`, phase 1 M1 collapses |
| 2611291852-trades-after-dark-imagine.md | both | Revise | Informational. The upstream doc's `chem` kit ("2 dream dust") is what phase 1 assumed; no edit needed |
| ExpeditionFramework 2611300305-game-start-reads-review.md | both | Revise | Informational. Its actions don't touch names T2 reads |

---

## Open Questions

- [ ] Should Kade (and the Commissary guards) be dosable by a chemist? This is a design call; default to leaving them in, matching smokes, unless the user wants Kade's arc protected (phase 1 L1).
