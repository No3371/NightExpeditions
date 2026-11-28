# Combat consumables for Night Expeditions

> **Status:** Complete
> **Author:** Claude (eval subagent, depth 1)
> **Parent:** Orchestrator
> **Subject:** Which base-game drug and medical items a player can really own, and what each should do when used in an EF fight
> **Type:** Gap Analysis + Compatibility
> **Tier:** Standard
> **Lenses Applied:** Constraint Mapping | First Principles | Inversion
> **Related Projex:** 2611270222-combat-consumables-plan.md (the plan this eval feeds, on branch `feat/combat-consumables`) | 2611270222-combat-consumables-walkthrough.md

---

## Executive Summary

The decompile shows that **9 of the 12 candidates** reach the player in the normal store loop. Each has a cited client, supplier, crate, barter or crafting path. They are caffeine pill, smelling salts, fentanyl pill, dream dust, nightmare dust (crafting only), pure white injector, Synaprest (black), Immunivax (large purple) and pink injector. **Bandages, hemostatic bandages and salve** can also be obtained, but they are already `#medicine` in EF's `main.json` (heal plus stop bleeding). That leaves nothing new to design for them, so they are dropped as **covered**. The reference **turquoise Combat Stimulant** has sources only in the crew and station-raid layer, so it cannot be obtained and is a balance anchor only. The same is true of `green_injector`, which NE's existing antitoxin action depends on. That is a side finding.

Every kept design fits EF as it ships. They use `uses.consume`, `turn: false`, statuses with `turns`/`rooms`/`stats`/`on`, die rolls, focus targeting and NE-side edits to NE's own `hurt`, crit and bleed and sick effects. No EF change is required. Three **EF gaps** are worth writing up, and none of them blocks shipping:

- **G1:** items cannot be read as counterfeit, expired or unusable.
- **G2:** a status has no expiry hook.
- **G3:** data cannot floor or cancel a knockout.

## Evaluation Scope

- **Questions:** (1) Which candidates can a player get in normal play, with evidence? (2) What effect should each kept item have within EF's combat model, with balance anchored to the game's CombatAbilityEffect values, NE's #medicine and `docs/balance.md`? (3) What can EF not express?
- **Out of scope:** writing the plan, sim tuning runs, editing EF, base-game health and addiction effects.

| Criterion | Weight | Description |
|---|---|---|
| Obtainable in normal play | High | Store-loop source cited in the decompile |
| Expressible in EF today | High | No EF edit, no reflection, no new capability |
| Balance-safe | High | Baseline sim rows unchanged; per-item effect bounded and anchored |
| Distinct role | Med | Each item does something the others and #medicine don't |
| Faithful to the item | Med | Matches the base-game identity (price, type, in-game use) |

## Context Analysis

- **NE precedent:** `ExpeditionFramework/kit.json:33-39` `heal` uses `#medicine` with `consume: 1` and `limit: 3`, and runs in room, standoff and combat. It costs the fight turn and calls `use_medicine` (`rules.json:656`: d20 roll; a natural 15 or more adds 2, a natural 3 or less halves; it stops bleeding when `item.stops_bleeding`). The `kit.json:100-110` `antitoxin` action uses `#antitoxin` (green_injector, `rules.json:15`) with `each:false, consume:1` and clears `sick`.
- **Gamble precedent:** `events.json:21-55` `take_stim` (the cooler event) rolls a d6: bleed, loud, `shaky`, `steady` or heal 2d4.
- **Player model:** `areas.json:99` gives hp `max(10, 30 - wounds*2)` and defense 12, plus `search_mod`/`shot_mod`/`sick_mod` stats. Enemies roll d20+attack against `player.defense` (`combat.json:111`). Enemy attack runs 1-6 and damage 1d3 to 2d4, so the player is hit about 50-75% of the time for about 2-5. The player crits only on a natural 20 (`combat.json:31,66`). All player damage goes through NE's `hurt` (`rules.json:91`, `armor: ignore`). `melee_mod` reads `val.sick` only (`rules.json:76`). `shot_mod` adds `player.shot_mod` (`rules.json:74`).
- **Statuses:** `rules.json:699-720` defines bleeding (an `after_action` tick), sick, shaky (search -2, 2 rooms), steady (shot +2, 2 rooms), cover, exposed, braced and lost_move.
- **EF mechanics:** consume happens at step 2 of a press (`docs/run-flow.md`). `turn:false` and `once` (per room) are supported (`docs/actions.md`). A status lasts `turns` (counted only in fights) and/or `rooms`, and is removed when either reaches 0 (EF `src/Core/ExpeditionRun.cs:572-590,1111-1116,626`). **A turns-only status carries into the next fight.** Hooks are listed in `docs/run-flow.md#hooks`. There is no expiry hook.
- **Constraint:** do not touch EF. Another orchestrator is working in EF worktrees.

## Foundations

| Assumption | Validity | Risk if wrong | Sensitivity |
|---|---|---|---|
| The crew and station-raid layer (RoomFactory, Space*Trigger, TradeSheet, Loadout, DropDirectory) is unreachable in store play | Medium. Inferred, and it matches the brief's "unused crew-combat" | Turquoise and green injectors would become obtainable | Low. It only adds a candidate (turquoise) and clears the antitoxin finding |
| Player statuses receive player-self hooks (after_action, turn_start, room_enter) | High for after_action (bleeding uses it); Medium for the others | Regen or crash timing would need kit-level hooks | Low. Kit `on` hooks are the fallback |
| NE's `hurt` is the only path that damages the player | High (grep: the only `damage to:player` in NE data is `rules.json:91`) | A damage-reduction or knockout floor would miss other packs' damage | Low |
| EF `consume` works from a hook with no action item | Unverified | Only the auto-salts variant depends on it | None. That variant is not recommended |
| Crew-scale to EF conversion: 5% accuracy is 1 d20 point; 1 crew hp is about 0.3 NE hp (crew 100 hp, player 30) | Medium | Numbers drift | Medium. The sim tunes them |

## Analysis

### A1. Obtainability (confidence: High unless marked)

Decompile line numbers below refer to the game decompile `game-all.cs` (an external scratch file). "General pool" means `StoreClientList.generalPool` (108424-108440), the lower-level random walk-in rotation.

| Candidate | Game id (EF/NE id) | Price | Normal-play sources (decompile line) | Verdict |
|---|---|---|---|---|
| Caffeine pill | `caffeine_pill` | 10 | Lower Level Chemist (general pool weight 150, 108428) always sells 2-4 (109858-109866); Medical Surplus client on a market event (120569, via HandleMarketClient 132674); medical and service loot crates (58951, 59196); chem finisher recipe (136725) | **Keep.** Very common |
| Smelling salts | `smelling_salt` | 15 | Scav General (weight 200, 108433) 10% (110249); scav medical supplier via `sign_medical` (64241→120152); medical loot crate 3×50% (58927-58935) | **Keep.** Common |
| Fentanyl pill | `fanta_pill` | 12, contraband | Rare Lower Level Chemist (perk LLRAREGOOD, 132444) 4-6 (111729-111739); Substance Surplus market client (120687-120743); medical and evidence crates (58737, 58915) | **Keep.** Mid-rare |
| Dream dust | `dream_dust` | 18, contraband | Lower Level Chemist 50%: 2-4 (109839+); chem phone courier (119748, 130647); Rare Chemist; Substance Surplus; cartel weekly; DreamDust barter (93957); chem finisher (136716) | **Keep.** Very common |
| Nightmare dust | `nightmare_dust` | 36, POISON | **Crafting only:** chem finisher recipe needs `nightmare_extract` (136716-136724) ← nightmare cap ← `farm_module_nightmare_cap` (sold 109350 PlaceInventorInventory, 117181 CreateRetiredFarmer); chem finisher sold by Retired Chemist (117582, network unlock 96357). No client sells the dust | **Keep, low priority** (Medium): late-game crafted only |
| Pure white injector | `pure_white_injector` | 30, NARCOTIC type, no in-game use | Scav General 10% (110241); scav medical supplier (120144); Clinic Volunteer event client gives 1-3 free ones by LL reputation (114276); code calls it Naloxgone (`CheckSoldNaloxgone`, 103831) | **Keep** |
| Synaprest | `black_injector` | 350, LUXURY | Medical loot crate 2×33% (FillMedical 58789+); Thief (black-market pool) sells medical crates (110572, 110596); MedCrate barter of 4 med keycards (93822); Rare Chemist (111675+); Secret Admirer starting perk (90310, gift at 90402); Officer Lun storyline (role unverified). In game it removes one addiction (35423) | **Keep.** Rare and expensive |
| Immunivax | `large_purple_injector` | 160 | Inspectable Scav (general pool weight 100, 108440) and Scav Crate sell `CreateRandomInjector` once injectors are introduced (110380+, 59703); medical crate always holds one genuine (FillMedical); Immunivax barter of 2 pink (93907); Sentinel starting perk (96990). **About 58% of random ones are expired, unusable or counterfeit, and all share this id** (59703-59718, 45635-45654) | **Keep.** See G1 |
| Pink injector | `pink_injector` | 50, NARCOTIC lvl 1 | Shady Pharmacist (weight 50, 108427) 50% after injector intro: 2-5 (109766+); pharma phone courier (119828); scav and thief medical suppliers (120140, 120394); medical crate; Rare Chemist; surplus clients | **Keep.** Common |
| Bandage | `bandage_item` | 8 | Medical Surplus; crates; NE loot and peddler | **Drop (covered):** EF `main.json:9` #medicine 1d6+2, stops bleeding |
| Hemostatic bandage | `hemostatic_bandage_item` | 16 | Scav General 40%; scav medical supplier (always 1+); crates; NE loot | **Drop (covered):** `main.json:11` 2d6+2, stops bleeding |
| Salve | `salve` | 80 | Lower Level Chemist; thief medical supplier; Medical Surplus; crates | **Drop (covered):** `main.json:14` 3d6+2, stops bleeding |
| *(ref)* Turquoise Combat Stimulant | `turquoise_injector` | 40 | Only DropDirectory/DropTable rooms (73400, 74059, 74105), TradeSheet shops (91212-91627), crew loadouts and AI | **Not obtainable** (Medium). Balance anchor only |
| *(side)* Green injector, NE's #antitoxin | `green_injector` | 50 | The same crew and station layer only (RoomFactory medical-storage drop, TradeSheet, Loadout) | **Finding:** NE's `antitoxin` button (kit.json:100) may never appear in normal play (Medium) |

### A2. Balance anchors (CombatAbilityEffect, crew scale: about 100 hp, accuracy in %)

| Effect (decompile line) | Value | EF-scale reading |
|---|---|---|
| combat_stim_acc_buff / cc_buff (7987-7988) on the turquoise injector (14827-14831) | +20 accuracy, +33 crit chance, 3 turns | about +4 on d20 and crit on 14+; far above any 10-50 cr item → scale down |
| white_stim_heal (7825), the ability `pure_white_injector` names (`experimental_injector_white`, 7744) | heal 55 | about 16 NE hp; a strong-stim heal tier |
| red_stim_heal + red_stim_bleed (7824, 8002) | 55 heal then -2 for 10 turns | the "boost with a cost after" pattern |
| green_stim_heal (8003), antitoxin (8016) | 15/turn for 4 turns; 3-turn antitoxin | regen and resist pattern |
| coagulent (8010; antibleed, 3 turns), stop_bleed: ability "Experimental Injector (Black)" (`stop_block_bleed`, 7756) | stop plus block bleeding | Synaprest cleanse anchor |
| smelling_salt_stun_remove (7844) | removes a stun, ally only | no allies or player stun in EF → reinterpret |
| mushroom_death_resist (8009) | +35 death resist, 2 turns | knockout-resist anchor |
| smoke_accuracy (7990, tear gas) | -30 accuracy, 3 turns, on an enemy | about -3 to -6 on an enemy attack: nightmare anchor |
| NE #medicine (EF main.json:9-16) | bandage 1d6+2 (8 cr) … salve 3d6+2 (80 cr) | the heal-per-credit yardstick |

**Principle (First Principles):** a fight turn costs about one attack (roughly 60% × 4 dmg) **plus** a free enemy round. A +1 or +2 to-hit for 3 turns is worth far less than that, so a **self-buff must be a free action** (`turn:false`) or a pre-fight room action. **Heals and cleanses cost the turn**, as #medicine does. Stacking abuse is stopped by a `when: !player.<flag>` re-dose guard, not by turn cost.

### A3. Proposed effects (initial numbers; the plan tunes them in the sim)

The new tags (`rules.json` item_tags) are one per family, so other packs can opt items in: `#caffeine`, `#salts`, `#painkiller`, `#dream_dust`, `#nightmare_dust`, `#adrenal` (pure white), `#synaprest`, `#immunivax` and `#pink`. All of them are also added to `#tool` so the HUD kit line (areas.json:218) lists them. None of them is `#medicine`, which keeps them off the heal button. Every action uses `each:false, consume:1`, group `supplies`, and `in: [room, standoff, combat]` unless the table says otherwise.

| Item | Action and status (player-facing name) | Numbers | Turn | Anchor and rationale |
|---|---|---|---|---|
| Caffeine pill | Take → **Wired** | +1 hit (shots and swings), +1 search; `turns 3, rooms 2`; no re-dose while wired | free | Turquoise +20%/40 cr scaled to 10 cr; a cheap, common, small, safe buff |
| Pure white injector | Inject → **Surge**, then **Crash** | Surge: +3 hit, crit on 18+ (`crit 2`), +1 defense; `turns 3, rooms 1`. It also clears **Numb**, **High** and **Bad trip** (the game's Naloxgone, an antidote). When Surge ends, Crash: -2 hit, -1 defense, -2 search; `turns 4, rooms 2`. No dose while Surge or Crash is on | free | The brief's "strong stim, crash after" plus white_stim_heal tier, cut to a buff; the crash pays for the free action |
| Fentanyl pill | Swallow → **Numb** | Each enemy blow does 2 less (minimum 1); -1 hit while Numb; `turns 4, rooms 1`; no re-dose | free | The "damage reduction with a downside" brief; strongest narcotic in game (level 3); minimum 1 keeps every hit meaningful |
| Dream dust | Snort → d6 gamble | 1: **Bad trip** -2 hit, -2 defense (`turns 3, rooms 1`). 2: nothing. 3-4: calm, heal 1d4. 5-6: **High** +2 hit, +1 defense (`turns 3, rooms 1`). Mildly positive expected value | free | The cooler `take_stim` d6 precedent; cheap and common, so a gamble fits |
| Nightmare dust | Throw at focused enemy (`targets: focus`, combat only) | d20 against DC 6 (DC 11 for a boss, the flashbang precedent). Success: target **Choking**, attack -3, takes 1 damage at its turn_start, `turns 3`, plus a stagger this turn. Natural 1-3: blowback, you get Bad trip | takes turn | POISON in game, not a self-drug; tear-gas -30% anchor; the blowback keeps it a gamble |
| Smelling salts | Crack → **Alert** (combat only) | The next hit that would knock you out leaves you at 1 hp instead, then Alert ends (`rooms 1`). It also clears **Shaky**, **Crash** and **Bad trip**. **Once per night** (run var) | free | The game's salts revive someone who passed out; no allies in EF, so this is a solo knockout save; mushroom_death_resist anchor. The once-per-night cap stops a 1 hp chain |
| Synaprest | Inject → cleanse | Clears every bad status (bleeding, sick, shaky, crash, numb, bad trip) and heals 2d6. **Clean** (`rooms 3`): bleeding can't start and no new Crash or Bad trip | takes turn | In game it removes an addiction; crew black = stop_bleed + coagulent; 350 cr justifies the strongest cleanse |
| Immunivax | Inject → resist | Clears sick and heals 1d4. **Immune** for the rest of the night (no turns or rooms): you can't be made sick and bleeding ticks every other action | takes turn | Immune booster; green antitoxin + resist anchor; 160 cr. Every copy acts genuine (G1) |
| Pink injector | Inject → regen | Heals 1d4 now. **Mending**: +1 hp after each action, `turns 6, rooms 2`; -1 search while Mending; no re-dose | takes turn | The green_stim_heal over-time pattern; total about 8.5 against a bandage's 5.5 at 8 cr and a salve's 12.5 at 80 cr; a pink costs 50 |

**NE-side engine edits these need (data only, all inside NE):**

1. `values`: add `player.hit_mod` to `shot_mod` (rules.json:74) and `melee_mod` (rules.json:76). Today a melee swing reads no player stat.
2. Crit range: `run.natural == 20` becomes `run.natural >= 20 - player.crit` in shot_hit and swing_hit (combat.json:31,39,66,69).
3. `hurt` (rules.json:91): a new param `blow` (enemy_attack passes 1, combat.json:123) gives amount `arg.blow ? max(1, arg.n - player.numb) : arg.n`. If `player.alert` and amount ≥ hp, the amount becomes hp-1 and Alert clears with a log line. Bleeding passes `sounded:1`, not `blow`, so Numb never touches it.
4. Guards: `start_bleeding` (rules.json:93) skips when `player.clean`. Every place that applies `sick` (events.json:834 plus the remaining player-status sites the plan scans) skips when `player.immune`. The bleeding tick (rules.json:700-712) honours Immune's every-other tick.
5. Crash timing without an expiry hook (G2): Surge sets `run.crash_due`. The kit's `turn_start`, `room_enter` and `combat_end` hooks apply Crash when `run.crash_due && !player.surge`, unless `player.clean`.
6. Fight-only buffs carry `rooms`, so they cannot leak into a later fight. EF keeps a turns-only status across fights.
7. Localization in en, jp and zh: labels, info text and status names. Player text describes effects in plain words with no tag or stat names (constraint).
8. `sim.json`: add the new ids to `expect.offered`. Add kits and bots per item. Baseline rows carry no consumables, so their digests must stay identical.

### A4. Inversion: how this fails

- **Free-action stacking:** pressing caffeine, fentanyl and dream dust in one turn gives +1+2 hit at -1 with damage reduction. That is acceptable, but cap the sum or test it in the sim. *Mitigation:* each item has its own re-dose guard, and a sim row carries all three together.
- **Salts trivialise knockouts:** a cheap item gives a guaranteed survival. *Mitigation:* once per night, you are left at 1 hp, and it needs a press in combat. The sim measures the knockout delta.
- **Button clutter:** up to 9 more supply buttons. *Mitigation:* each appears only while its item is carried and its `when` holds.
- **Lying to the player:** a counterfeit Immunivax works fine (G1). *Mitigation:* the text describes the genuine effect only, and G1 is filed.
- **Status-hook timing (assumption 2):** if player statuses don't get `room_enter`/`turn_start`, move the logic to kit hooks.
- **Burning a 350 cr item:** a player could use Synaprest by mistake. *Mitigation:* add a `confirm` on the Synaprest and Immunivax buttons.

## Evidence Log

| # | Finding | Source | Type | Conf. | Notes |
|---|---|---|---|---|---|
| 1 | Candidate ids and item definitions | decompile 14456-14481, 14549-14680, 14756-14880 | Primary | H | fanta_pill = Fentanyl, black = Synaprest, large_purple = Immunivax |
| 2 | General pool weights | decompile 108424-108440 | Primary | H | ShadyPharma 50, LLChemist 150, ScavGeneral 200, InsScav 100 |
| 3 | Client stocks | 109740-109968, 110200-110260, 110380+, 110540-110600, 111675-111760 | Primary | H | |
| 4 | Suppliers (sign/phone) | 64241, 64300, 119748-119900, 120120-120182, 120380-120432, 130636-130672 | Primary | H | |
| 5 | Market and perk clients | 132422-132445, 132630-132680, 120569-120760 | Primary | H | |
| 6 | Loot crates and barters | 58222-58491, 58789-58962, 93800-93970 | Primary | H | |
| 7 | Immunivax variants share one id | 45635-45654, 59690-59718 | Primary | H | basis for G1 |
| 8 | Nightmare dust only via crafting | 136700-136724, 13707-13839, 16727, 109350, 117181, 117582 | Primary | M | callers not walked further |
| 9 | Turquoise and green only in the crew layer | occurrence scan (awk over all quoted ids) | Primary | M | reachability of that layer inferred |
| 10 | CombatAbilityEffect values | 7740-7780, 7808-7852, 7983-8040 | Primary | H | |
| 11 | In-game use helpers | 35367-35445 | Primary | H | Synaprest removes an addiction; Immunivax resets the sentinel timer |
| 12 | EF consume, turn:false, statuses, hooks | EF docs/actions.md, combat.md, run-flow.md; src/Core/ExpeditionRun.cs | Primary | H | no expiry hook; turns persist across fights |
| 13 | NE precedents | kit.json:33-39,100-110; rules.json:15,74,76,91,93,656,699-720; events.json:21-55; combat.json:31-69,111-124; areas.json:99 | Primary | H | |
| 14 | #medicine covers the bandage tier | EF ExpeditionFramework/main.json:9-16 | Primary | H | |

## Evaluation Against Criteria

| Criterion | Score | Conf. | Rationale |
|---|---|---|---|
| Obtainable | Strong | H | 9 kept, all with cited store-loop sources |
| Expressible in EF today | Strong | H | Every design uses shipped EF features plus NE-only data edits |
| Balance-safe | Adequate | M | Numbers are anchored but untested; baseline rows are unaffected |
| Distinct roles | Strong | M | buff / strong buff + crash / mitigation / gamble / enemy debuff / knockout save / cleanse / resist / regen |
| Faithful | Adequate | M | Pure white bends toward the brief's stim (with an antidote clause); salts are reinterpreted for a solo player |

**Overall:** feasible without EF changes. Ship all 9 in one plan, ordered by commonness and simplicity.

## Challenges and Risks

| Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|
| Numbers too strong (knockout rates fall) | M | M | Per-item sim rows; gates on careful and pushing KO deltas |
| The `hurt` edit changes baseline digests | L | H | A param that defaults to 0 gives identical outcomes; prove it with `--digest` |
| A new `hit_mod` read shifts the melee digest | L | M | It reads 0 when unset; prove it with the digest |
| Crash scheduling bug (Crash never fires, or fires twice) | M | L | Self-test plus a sim row |
| Translations lag (jp, zh) | M | L | Follow NE's existing localization practice |

## Findings

- **F1 (H):** Keep caffeine, salts, fentanyl, dream dust, pure white, Synaprest, Immunivax and pink. Keep nightmare dust at low priority (crafting only, Medium).
- **F2 (H):** Bandage, hemostatic bandage and salve are already covered by #medicine. Drop them.
- **F3 (M):** The turquoise stimulant cannot be obtained, so it is an anchor only. NE's existing `#antitoxin` (green_injector) shares that problem, so its button may never be offered in play.
- **F4 (H):** EF already consumes on use (`uses.consume`, effect `consume`).
- **F5 (H):** Self-buffs must be free actions. Heals and cleanses cost the turn, matching #medicine.

### Candidate EF gaps (for a separate EF plan, awaiting approval; nothing blocks shipping)

| Gap | Need | Ship-without workaround | Priority |
|---|---|---|---|
| **G1: item condition or feature reads** | Tell genuine Immunivax from expired, counterfeit or unusable copies (the game's `ItemFeatureList.InjectorFeature`, conditions), and free pure white. For example, tags `#counterfeit`/`#expired`/`#unusable` reported by EF | Treat every copy as genuine; the text states only that | Medium |
| **G2: status expiry hook** | `on.expired` (or similar) fires when a status's turns or rooms run out, for "crash after" designs | A `run.crash_due` flag checked in kit turn_start, room_enter and combat_end | Low |
| **G3: knockout floor or cancel in data** | A data way to stop a blow knocking the player out (a `damage` `floor` option, or a cancellable pre-knockout hook) that covers any pack's damage | NE clamps inside its own `hurt`, which is the only player-damage path in NE | Low |
| *(rejected)* base-game consume side effects | Apply the game's narcotic addiction and health effects when a drug is used on an expedition | none needed; out of scope (would change the base-game health model) | n/a |

## Recommendations

- **Primary:** Plan one NE-only feature covering all 9 items. Shared edits first (values, crit, `hurt` params, guards, crash flag), with a digest proving no change to baseline. Then add items in tiers: (1) caffeine, pink, smelling salts; (2) fentanyl, dream dust, pure white; (3) Synaprest, Immunivax; (4) nightmare dust.
- **Conditional:** If the orchestrator confirms the crew layer is live, add the turquoise stimulant using the A2 anchor (it would supersede pure white's role). If G1 is approved later, give Immunivax a dud branch.
- **Next steps:** plan-projex using this eval. Write the separate EF gap plan for G1 (G2 and G3 optional) and park it for the user's approval. Optionally confirm F3 in game through the debug kit.

## Open Questions

- [ ] Should NE also seed these items into its own loot or the peddler cart? That changes baseline rows. The recommendation is not in this pass.
- [ ] Pure white: keep it as the brief's stim plus an antidote clause, or make it a pure antidote (Naloxgone)?
- [ ] Salts: once per night, or once per fight?
- [ ] F3: should NE give its antitoxin role to Immunivax, or add `large_purple_injector` to `#antitoxin`?
- [ ] Is a `confirm` wanted on the expensive injectors?

## Appendix

- **Method:** Chunked reads and awk passes over the decompile: one pass mapped every quoted candidate id to its class and method, a second mapped the callers of every source method. Store-pool, supplier, crate and barter code was read directly. EF docs and EF `ExpeditionRun.cs` covered status semantics. NE data was read for its precedents.
- **Tier rationale:** Standard. The stakes are moderate and the numbers will be tuned in the sim anyway.
- **Dissent (steel-man):** "Salts should just auto-save you from the bag." That is more faithful, but it relies on an unverified EF behaviour (consuming an item from a hook with no action), it is invisible to the player and it hurts balance. It is rejected for now.
- **Not visited:** in-game localized names (no localization dump available). The text uses `item.name` at runtime, so this does not matter.
