# The Substation: a secret charger on a grid that isn't yours

> **Status:** Draft
> **Author:** Claude Opus 5.5 (imagine-projex subagent, depth 2)
> **Parent:** 2612021902-substation-charger-stash-ground-truth-explore.md
> **Seed:** "Start an opus to orchestrate a new area: The substation. It's major feature is that the player may bring a charger and some materials to setup a secret charger in there and then store batteries in there to charge them for free and retrieve them in later expeditions. It may requires infra to store items and named inventory in expeditions."
> **Type:** Design
> **Related Projex:** 2612021902-substation-charger-stash-ground-truth-explore.md (ground truth, EF repo) | 2611270305-item-state-via-save-load-memo.md (items from saved state, EF) | 2611302101-decisions-to-review-memo.md (rulings, Modding root) | 2611300248-night-desk-news-links-imagine.md (power news, N1–N3) | 2611291852-trades-after-dark-imagine.md (Deal, fence keycards, regulars) | 2611270440-ne-content-expansion-a-imagine.md, 2611270430-ne-content-expansion-b-imagine.md (Conditions, Jobs) | 2612021843-deal-counter-and-black-lamp-plan.md (NE queue) | EF: 2612021843-cart-buys-and-sim-sale-plan.md, 2611300313-area-lockdowns-plan.md (infra-then-content precedent) | NE: 2611300344-area-lockdown-content-plan.md (closed)

**Why this repo:** the Substation is NE content (area, rooms, text, rows). Its stash and charge are EF infra by ruling Q4 ("Infra stays in EF"); this doc names what the content needs from EF and stops there.

**Scope:** design only. Numbers below are proposals for plans to test, not settled values. Every user decision is in [Open Questions](#open-questions-for-the-user) with a default; none is a ruling.

---

## Essence

**Something of yours, below, that keeps working while you sleep.** Every NE night is a closed loop: you go down, you come back with what you carry, the ground is swept. The Substation breaks that once, on purpose: you build a thing in a place that isn't yours, leave your property in it, and the city's own power fills it night after night until you come back.

Irreducible core:
1. **You build it.** Bring the charger and the parts, splice it in; it exists because you did. An investment, not a find.
2. **It persists.** Your actual batteries (the plain one, the extended one, the breeder) stay down there, each with its own charge, and come back as themselves.
3. **Time does the work.** Days pass at the shop; the tap keeps drawing. Patience pays in kilojoules, and kilojoules are credits.
4. **It is a secret.** Power that goes missing gets noticed. The price of free charge is that someone may come looking, and you have to get there first.

Lose 1 and it is a vending machine. Lose 2 and it is a coupon. Lose 3 and it is loot. Lose 4 and it is a bank.

---

## Vision

**Substation Six** sits where the Sump's pump hall gets its power: a fenced yard behind the lower levels, a switch hall of breakers that tick in the dark, a transformer gallery that hums loud enough to drown a footstep, and at the back a **dead bay**, a cable vault decommissioned on paper years ago. On paper. The feeder through it still runs live, upstream of every meter.

**Night one: the scout.** The card appears on the night map once you have cleared the Sump: *a conduit from the pump hall climbs to a fenced yard*. The first night is a short run with no boss: four rooms, salvage on the racks and in the walls (wire if you carry cutters, a relay board if you carry a crowbar, as the game's own debris gives), a maintenance drone on its sweep, a copper crew stripping cable in the gallery. In the dead bay a search finds the live feeder: *the meter says nothing; the cable is warm.* The night log notes it. Now you know what to bring.

**Night two: the build.** You come back with Dr. Jackson's **recharger** (150 credits, the game's own 4×2 battery rack) in hand or bag, two lengths of **wire**, a **relay board** (common electronics), and a cutter or screwdriver. In the dead bay a new action: **Splice in the rig**. The first round lays the frame: the recharger and the parts are gone from your kit, they are the rig now. Then it is work, round after round, each a d20 against the feeder: a failure is an electric shock (a few points of health, the alarm up), a natural 1 an arc flash that undoes a joint. Between rounds the company's sweep may whine down the cable run: hide in the dark, or bolt and lead it off, then come back to the work. Three good rounds and the recharger's lights come on, orange. Work you finished stays done: a night cut short picks up where it stopped. *(Revised 2026-12-02 from a single roll: user answer.)*

**The rack.** From then on, the dead bay opens a second window beside the ground: **The rig**, a rack of 4 bays (4×1) that takes power cells; more parts and more rounds of work widen it to 8, then 12 (4×2, 4×3). Drag in the batteries you brought; drag out the ones you want home. Each shows its charge as the game always draws it, the bar filling from battery0 to battery100. Only cells it could charge go in: owned, not disposable, not a current converter or hypertech cell, the recharger's own rule.

**Between nights.** Nothing happens down there while you run the shop. Nothing *needs* to: when you next open the rig, every cell has gained the tap's rate for each day since you last looked, capped at full. Six a day (a proposal): an empty plain cell is full in seventeen days, an extended one in forty-two. Four empty plain cells racked on day 10 hold about 40 credits of value; on day 27, about 440 (a full 12-bay rack: about 1320).

**The short way.** Once the rig is built, the night starts with a choice: **straight to the rig** (the cable tunnel: yard, then the dead bay, two rooms, nothing to search) or **work the halls** (all four rooms with salvage). A tending visit is quick and quiet. It still costs the night: the game allows one trip a night, so every visit is an Annex or Foundry night you didn't run.

**The secret.** Line loss gets noticed. When the rig goes live, the grid office schedules an **inspection** two to three weeks out. Three days before it, the Substation's card carries a warning (*Work order posted: feeder inspection, Thursday*) and, once the news plan's paper card exists, a small story about unexplained line losses in the lower feeder. Get there before the inspection and **pull the tap**: the rig goes dark (no charge while dark), the inspectors find a dead bay, and on any later visit you splice it back and a new inspection is scheduled. Miss it, and the next time you come the rig is gone, with everything in it: cells, upgrades, the lot.

**The payday.** The station-wide blackout stops every store recharger in the city and lifts cell prices 50%. The tap sits on the priority feeder: it keeps charging. Blackout nights at the Substation are the busiest of all, grid crews in the yard and the gallery, and that is the night a rack of full cells is worth most. Power shortage (+66%) and plant maintenance (+33%) are the smaller paydays; maintenance also brings the inspection forward.

The feeling to aim for: a little dread when the card says *Thursday*, and a quiet grin when the paper says *blackout* and you know what's sitting in the dark.

---

## Possibility Space

### Dimensions

| Axis | Range | Proposal |
|---|---|---|
| What is stored | abstract count ↔ real items | Real items, their own charge and marks |
| What can be stored | any item ↔ cells only | Cells only (the recharger's rule) |
| Capacity | 1 rack ↔ upgradable | **4, upgraded to 8 then 12** (user, 2026-12-02) |
| Charge | none ↔ store rate (3) ↔ mains (6) ↔ fast (10) | 6 a day, lazy (user: 6) |
| Time model | night tick ↔ lazy (day stamps) | Lazy, like lockdowns and intel |
| Access | any room ↔ dead bay only | Dead bay only |
| Visit shape | full run only ↔ short route | Both, chosen at the start once built |
| Build | one roll ↔ rounds of work | Rounds of work, a fail an electric shock, the sweep between rounds (user, 2026-12-02) |
| Risk | none ↔ warned inspection ↔ random raid | Warned inspection; a knockout pulls it in, never takes the rack (user) |
| Loss | nothing ↔ some cells ↔ everything | Everything: cells, rig and upgrades (user: "Everything"), always avoidable after the warning |
| Tier | after Sump ↔ after Annex ↔ after Foundry | After the Sump, outside the matched pairs |
| News | ignored ↔ prices only ↔ open/crowded/inspection | Blackout = busy payday; maintenance = earlier inspection |

Fixed: the game's own recharger is the rig (no invented charger item); the game's own battery tags carry charge; nothing the area adds moves the Foundry-over-Annex gate.

### Directions Explored

#### A. The Rig and the Rack (the core)

**Bring:** `recharger` (MACHINE, IMPORTANT, value 150, Dr. Jackson), 2 × `wire` (value 16; the game's debris gives wire to wire cutters, barter offers sell it), 1 × `common_electronic` (value 33; debris gives it to a crowbar), and a cutter held, not spent (NE's `cutter` group in `ExpeditionFramework/rules.json`: `wire_cutter`, `screwdriver`). About 215 credits of kit; the scout night's salvage can supply the wire and board, so the build night needs only the recharger.

**The splice check:** d20 vs DC 10; +2 with a `power_analyser` carried (the game's item shows "Stationwide Energy Data" in its tooltip: you can see which line is live). *Superseded 2026-12-02 (user: "Roll, but a fail is a electric shock … multi rounds in a single room"):* one roll, the parts consumed on success, a natural 1 burning a wire. Now **rounds of work**: the first round lays the frame (the recharger and parts consumed, the recharger's cells racked); each round is the d20: success is a round of progress, a fail an electric shock (1d4, alarm +1), a natural 1 an arc flash (1d6 + 2, alarm +2, a round undone). Three rounds and the rig is live. Between unfinished rounds the **sweep** may come (the maintenance drone; ~15% + 5% per alarm point, at most twice a night): **hide** (a check; fail: a fight), **bolt** (a check: lead it off a room back, press on to return to the work; fail: a fight), or smoke it. Finished rounds stay in memory: a bolt, a lost fight, a knockout or heading home keeps them. Numbers are proposals (NE plan Q-P8 to Q-P10).

**Edge, load-bearing:** a recharger can hold batteries, and consuming a container destroys its children (ground truth T8). The splice must refuse a recharger with cells inside, or move them into the rack first. Proposal: move them in, with a line ("You slot the cells it carried into the rack.").

**Dismantle:** an action at the rig: the recharger comes back (to the ground, so carry it home), the wire and board are spent, the rack's cells come out to the ground first. Keeps the player's 150 credits from feeling trapped; it is also how you abandon the spot.

**The rack:** 4 bays at first (4×1), then 8 (4×2) and 12 (4×3) by upgrades; owned, non-disposable cells; converter and hypertech refuse themselves (as in the store). Breeder cells are welcome but gain only the tap's rate, never their +4 on top (they get no store night pass down there anyway). Deposit and withdraw only in the dead bay, any number of times a visit.

**Charge:** when the rack is opened (and for map reads), each cell gains rate × days since the rack was last brought up to date, capped at its max; the stamp moves to today. A dark rig gains nothing and its stamp moves anyway, so nine dark days cost nine days of charge. The game's refusals hold (disposable, converter, hypertech). Blackout: the tap ignores it (priority feeder), as the game's aquaculture tanks charge through one.

**Upgrades** (user 2026-12-02: "upgradable? 4, 8, 12"): the same rounds of work, with parts. To 8: 2 wire + 1 common electronic + 2 scrap metal, 2 rounds; to 12: 3 wire + 1 rare electronic + 2 scrap metal, 3 rounds at a harder DC (proposed costs; the user may overturn them). A seizure takes the upgrades with the rig. Needs a store whose size grows per save (E9).

**What it is not:** a safe for loot. Only cells go in, so the rack never becomes a knockout-proof ground (the "knockout always takes ground gear" ruling stands). The user confirmed (2026-12-02) that a knockout leaves the rack alone: it isn't on the ground.

#### B. The Inspection Clock (the risk)

A lazy clock, the lockdown pattern: one day stored, compared with `game.day`.

| Event | Effect |
|---|---|
| Rig goes live (splice or re-splice) | Inspection day = today + 14 + d7 |
| 3 days before | Warning line on the Substation's map card: *Work order posted: feeder inspection, {weekday}*; with the news plan, a paper story about line losses |
| Visit before the day, **Pull the tap** | Rig dark: cells keep their charge, gain none; the inspection passes. On a later visit after it, **Splice it back** (no check, no parts: the splice is still there) and a new day is rolled |
| Day passes with the rig live | The tap is found. Next visit (and the map card meanwhile): the dead bay is stripped; the rig, its upgrades and every cell in it are gone (user: "Everything"). Night log: *The grid office seized an illegal tap at Substation Six.* |
| Knocked out anywhere at the Substation | Whoever dropped you reports the break-in: the inspection moves to today + 2 if it was later. One chance to get back |
| `powerPlantMaintenance` on a visit | Inspection 3 days earlier (never before tomorrow) |
| A Precinct officer killed here | NE's inquiry lockdown (`val.lockdown_days`), as at the Annex and the Commissary. An inspection inside the lockdown can't be dodged |

Why this shape: loss is **total** but **never unwarned**, so it reads as the player's choice, not a dice tax. It gives the stash a rhythm: you come back every two or three weeks whether you need cells or not. The lockdown overlap is the one way it bites without a fair chance, and it is the player's own doing.

Rejected: a random raid chance per day (invisible; feels like theft by the designer); losing a share of the cells (needs a per-item pick from a stored list, reads as a tax).

#### C. Two Routes (the visit shape)

Layout as the Commissary's: own room definitions on `night_area`, no boss, own pools.

| Room | Full route | Short route | What is there |
|---|---|---|---|
| The fence line (`substation_yard`) | 1 | 1 | Razor fence: cut (cutter, free), climb (hazard check; fail bleeds), or the lineman's gate (`eng_keycard`: walk in). A drone's sweep (`ne_enemy_drone`) at a chance |
| The switch hall (`substation_hall`) | 2 | | Searches on the salvage table. Hazard: an arc between breakers (hazard check; fail hurts, alarm +1) |
| The transformer gallery (`substation_gallery`) | 3 | | The hum: hides 2 easier (nobody hears anybody). Copper crew at a chance: scavs (`ne_enemy_scav`) with cutters; the usual standoff, Deal-able once the trade window lands |
| The dead bay (`substation_vault`) | 4 | 2 | Scout: a search finds the feeder. Then: Splice, the rack, Pull the tap / Splice it back, Dismantle |

- **Short route** (built rig only): yard → dead bay through the cable tunnel. No salvage, the yard's risk only. A tending night costs a night and little else.
- **Full route:** all four rooms, salvage in the hall and gallery. The only route on a scout night; a choice later.
- **Heading home** from any room, as at the Commissary.
- **Salvage table** (`ne_substation_salvage`, its own so no shared roll moves): `wire`, `scrap_metal`, `common_electronic`, rare `rare_electronic` (value 350), and (with a `charge` modifier, EF E6) a stray `energy_credit` at a low random charge. Without E6 no battery drops: `give_item` mints an `energy_credit` full, worth ~110.
- **Danger target:** a little above the Sump with a handmade gun, well below the Annex; hazards and noise, not bosses. Knockouts careful ~5%, pushing ~10% on the full route; under 2% on the short route. To be measured, not assumed.

#### D. Power News, the Payday

Reads `news(ID)` (EF ships it; NE already keys the Annex blackout lock on it).

| News | Cells | At the Substation |
|---|---|---|
| `stationWideBlackout` (2 d, rare) | +50% | Open and crowded: grid crews in the yard and gallery (more standoffs; civilians, so hurting one counts as seen). The tap keeps charging. The one night the full rack is worth most and hardest to reach |
| `powerShortage` (2 d) | +66% | Load shedding: the hall's breakers trip (the arc hazard comes more often). The line-loss story writes itself |
| `powerPlantMaintenance` (1 d) | +33% | Inspectors about: inspection day pulled 3 days earlier (B) |

At the shop: a full plain cell is worth ~110, half again in a blackout. Eight full extended cells (an 8-bay rack; ~280 each) are ~2240 of value, ~3360 at +50%: the Substation as a bank you cash on the paper's say-so.

### Directions Noted but Not Explored

- **Abstract stash** (memory counts, fresh cells minted at computed charge on withdraw): cheaper EF (E6 only), loses the player's own items (extended vs plain, breeder, stolen marks), and minting invites duplication questions. The fallback if E1 proves too costly.
- **Find a rack instead of bringing one:** the game's `battery_hub` (4×2, "Battery Hub", the power bay's machine) found in the gallery and wired up. Contradicts the seed's "bring a charger"; maybe a second rack later.
- **Upgrades:** *superseded 2026-12-02:* rack upgrades (4 → 8 → 12) are now in the MVP (Direction A, user answer). Still phase 3: a heavier splice with `rare_electronic` (rate 10); a rack past 12. Each needs its own balance pass.
- **Evidence locker:** a seized rig's cells go to the Precinct's evidence locker (news N5's day-7 night), recoverable in the Annex. A good loop, two features deep.
- **Other stores on the same infra:** a Sump hidey-hole, the fence's dead drop, a regular's standing order left at a camp. Each is its own content decision; the infra should not assume them.
- **A rival finds it:** Kade or the copper crew's chief takes the spot; a fight to win it back. Needs the rival system to read the rig.
- **A boss:** none in v1. A feral maintenance mech on the full route later, outside the gate.

---

## Texture & Detail

### What the player sees

- **Map card:** *Substation Six*. Before the scout: intro line only. After the build, a status line (E4): *Rig: 6 cells, about 70%* or *Rig: dark*. Three days before an inspection, a bad-toned line: *Work order posted: feeder inspection, Thursday*. After a seizure: *The dead bay is stripped* until the next visit, then the card is back to its scout state.
- **HUD in the dead bay:** the rack's count and charge, the inspection day once warned.
- **Night log:** *You spliced a recharger into Substation Six's dead feeder.* / *You pulled the tap at Substation Six. The bay is dark.* / *The grid office seized an illegal tap at Substation Six.*
- **Lines to write (English first):** title, intro, 4 rooms × 3 variants, scout find, splice (try, success, fail, arc flash), rack open/empty/full, pull, re-splice, dismantle, warning, seizure, knockout report, 3 news-day room lines, ~6 Zoh rumour lines, plus the work rounds, the sweep and the upgrades: about 75 keys.

### A season with the rig

| Day | Night | Rig |
|---|---|---|
| 12 | Sump clear | Card appears |
| 13 | Scout (full route) | Feeder found; 2 wire + a board salvaged |
| 15 | Build (full route, recharger in hand; three rounds of work, one shock, one sweep hidden from) | Live; 4 empty plain cells racked; inspection rolled: day 33 |
| 16–29 | Annex, Foundry, shop | +6 a day each |
| 30 | Card: *Work order posted, Thursday (33)* | 4 cells at 90 |
| 31 | Tend (short route): 3 cells home, pull the tap | Dark, 1 cell left at 96 |
| 33 | Inspection passes | |
| 35 | Blackout news: cells +50% | The 3 cells sell at ~165 each |
| 38 | Tend: splice back, rack 3 more empties, upgrade to 8 (two rounds) | Live, 8 bays; inspection rolled: day 57 |

### Numbers to test (8 slots of plain cells)

| Rate a day | Fill a plain (100) | Fill an extended (250) | Value a day, full rack | 12 days between visits |
|---:|---:|---:|---:|---:|
| 3 (store recharger) | 34 | 84 | 24 | 288 |
| **6 (proposal; commercial-power rate)** | **17** | **42** | **48** | **576** |
| 10 | 10 | 25 | 80 | 960 |

*Rack size (user 2026-12-02): 4, 8, 12 bays: a full rack's value a day at 6 is 24, 48, 72; the table's 8-slot columns are the middle tier.*

Annex nights bring about 270–350 credits ([Balance](../docs/balance.md#deeper-finds-and-credits-by-floor), rows 7 and 59). At 6 a day, a tending night every 12 days pays about two Annex nights for one low-risk night, before cell prices move. The rack caps it: 24, 48 or 72 a day by size is the ceiling whatever the player owns. At 3 the rig equals a second recharger in the shop (150 credits, no trip, no risk) and wins only on blackout days and while store power is off: that is why the proposal is 6.

### Who else is down there

- **Maintenance drone** (`ne_enemy_drone`, a machine, opens no inquiry): sweeps the yard and hall.
- **Copper crew** (`ne_enemy_scav`, lower-level people): stripping cable in the gallery. Bribe, sneak, fight; with the Deal, they buy cells.
- **Precinct patrol** (`ne_enemy_enforcer`, a `security` person): rare, on the perimeter; killing one opens the inquiry.
- **Grid crews** (blackout only): civilians in hard hats. A new enemy or a reskinned standoff group; bribeable, rarely armed.

---

## Fit with Night Expeditions

| NE system | How the Substation fits |
|---|---|
| **Tiers** | `unlocked_by: ne_sump`; its own salvage table, no deeper finds (as the Commissary), no boss or jackpot. A side spur, not a rung: Sump < Annex < Foundry stays |
| **Template** | `night_area` with its own layout, `intel_max` 1, no side passages; a `run.substation` flag in shared effects only where needed (the Commissary's pattern: shared edits branch on `run.commissary` and rows 0–70 stayed identical) |
| **area_no** | 5 (1–4 taken). What reputation and rumours do with a new `area_no` must be checked |
| **Intel** | One slot: tonight's company (drone sweep, copper crew, patrol), from its own `word_*` pools. The inspection warning is a fixed card line, not a rolled slot |
| **Lockdowns** | Inquiry on a dead Precinct officer (`val.lockdown_days`). No news lock: the blackout is the payday, not a shutter. A seizure is not a lockdown (the area stays open; the rig is gone) |
| **News** | D above. With the news plan (N1–N3, English first): the paper card carries the line-loss story before an inspection (close calls are allowed by ruling), and the night files *Illegal tap seized* after a seizure |
| **Trades** | Dr. Jackson sells the recharger (game). The fence's `eng_keycard` opens the lineman's gate (the trades imagine already gives keycards jobs). The Deal lets the copper crew or grid crews buy cells |
| **Rumours (Zoh)** | Jackson, an inventor, talks about line loss and dead bays; optional lines |
| **Ledger, reputation** | Stolen power is quiet: no standing cost unless seen. A seizure could cost lower-level standing (their feeder): open question |
| **Butcher Hunt** | The way-home ambush follows any trip; nothing special |
| **Sim and gate** | New rows outside `PAIRS`; `matched.py` must report every existing row and digest unchanged. Multi-night rows (`days`, `memory.carry`) for charge and the inspection |

---

## What the Content Asks of EF

Named by need, not design. Ruling Q4: all of this is EF; NE stays data + Zoh.

| # | Need | Why the Substation needs it | Floor (smallest that serves) |
|---|---|---|---|
| **E1** | **A named item store that outlives the run**, per pack and name, kept in the save, holding real items with their tags | The rig holds the player's own cells between nights | The game's item save path, rebuilt via `DecodeSaveItem` with The Flea's guards (tree check, known ids, node cap); a cap and an accept filter declared in data |
| **E2** | **In-run access: a named window beside the ground** in a chosen room, deposit and withdraw by drag; data verbs to move matching items in and out | The player picks *which* cells (charge differs per item) | A window opened by an effect (as `trade` opens a counter); verbs for bots and the sim |
| **E3** | **Lazy charge on stored items**: rate × days since the last update, capped, the game's refusals honoured; a pause flag | Charge between nights without a night hook | Applied when the store is opened or read |
| **E4** | **Reads of a store**: count, charge sum, full count; on the map and in runs | Map card status, HUD, text args, bot rules | Plain numeric reads |
| **E5** | **Empty a store** (destroy all, with a night-log line) | The seizure | One effect; partial loss not needed |
| **E6** | **A `charge` item modifier** (`with`) | Salvaged cells at a low charge, not minted full | `PowerHelper.SetPowerSourceAt`, one game helper per modifier, as `ItemChanges` does |
| **E7** | **ef-sim model** of a store and its charge | NE rows for scout, build, tend, inspection, knockout | Stand-in cells with charge, carried across `days` rows |
| **E8** | **Consume a container safely** | Splicing a recharger that still holds cells | Refuse a non-empty container in `uses`/`consume`, or move its children out first |
| **E9** | **A store's size per save** (added 2026-12-02) | The rack grows 4 → 8 → 12 by upgrades and goes back to 4 when seized or dismantled (user answer) | Content grows a store's grid and sets it back on an empty store; the window, the verbs, the `space` read and the sim use the saved size. No EF plan covers it yet |

Rules the content relies on:
- **Moves, not copies.** Deposit removes the item only once it is stored; withdraw clears the stored copy only once the item lands. With bag and ground full, a withdrawn cell stays in the store, never destroyed (today's give path destroys overflow).
- **Saved together.** The store and the player's inventory persist in the same save, so quitting before the day's save rolls both back, never one.
- **Missing mod.** An unknown id or a removed mod's item is skipped with a log line, never corrupts the store.

Not asked for: a night hook (lazy is enough); NE C#; a general container system beyond named stores; an `item.charge` read on carried cells (nice for the HUD, not needed while the window shows charge).

**Not needed for the rounds of work** (checked 2026-12-02): a room action without `once` repeats, an effect starts the sweep event, `retreat` steps back a room, memory keeps progress across nights; no EF change.

**Sequencing:** EF work touches `GameBridge`, `ItemReader`, `Builtins`, `PackLoader`, `Model`, `Schema`, `SelfTest`, as cart-buys (executing) and the combat/dice queue do: after cart-buys, rebased around the queue. NE content after the NE queue's `areas.json` / `sim.json` / `matched.py` edits; news lines after the N1–N3 plan.

### Phasing

1. **MVP:** area, 4 rooms, scout, splice in rounds of work with the sweep, rack window, lazy charge (E1–E4, E7, E8), upgrades 4 → 8 → 12 (E9), inspection with warning (E5), sim rows. English.
2. **Living place:** power-news days, paper stories (needs N1–N3), Jackson rumours, the `eng_keycard` gate, salvage cells (E6), the Deal with crews.
3. **Growth:** a rack past 12, heavier splice, evidence-locker recovery, a rival who finds the spot.

---

## Challenges & Tensions

### Free money against a reason to go

Charge is credits at about 1:1. Too slow (3) and the rig loses to a second shop recharger; too fast (10) and a tending night outpays the Foundry at no risk. The rack's 4, 8 or 12 slots cap the daily value, the one-trip-a-night rule prices every visit, the inspection forces visits; the rate is the dial left. 6 is a guess to test against credits a night, not a derived number.

### The first item EF ever keeps

Until now EF never holds an item; the game does. A store that outlives the run opens duplication (save timing), loss (overflow, mod removal) and trust (a player's 2000 credits of cells living as text). It is the first feature where a bug costs the player real property across saves. The Flea's codec proves it can be done; the store still needs its own guards and self-tests.

### Window against verbs

The fantasy is a rack you look into and pick from. Data verbs are easy to sim and test, but they move "all cells" or "the fullest N", which hides the per-item choice. A window is UI work in `src/Game` with only the hands window as precedent. The content wants the window; the sim needs the verbs; probably both.

### Lazy time against the news

The lazy formula can't see which past days were blackout days. The proposal sidesteps it (the tap ignores blackouts). If the user wants the tap dead in blackouts, EF would need a day-tick hook or a record of news days, and the content would then be asking for that.

### Total loss, fairly

Losing the whole rack is harsh; the inspection makes it fair only while the player can reach the bay. A lockdown over the inspection day and a knockout two days before it are the sharp edges. The warning must be impossible to miss (the map card, not only the paper).

### The gate stays where it is

Anything the Substation shares (night kit, search, hazard, `round_stop`, loot tables) can move Annex and Foundry rows; the margin is +3.18 over a 3.0 floor. The Commissary's pattern (own rooms and tables, shared code branching on its flag) is the path; `matched.py` with identical digests is the check.

### Open Unknowns

- Recharger bag shape (sprite `recharger_base`; the rack overlay draws cells 16 px apart, so about 4 cells wide is a guess): satchel, or a hand slot?
- Whether `DecodeSaveItem` mid-run, outside the shop, has side effects (The Flea decodes in the shop).
- Whether two stored cells of one id stay separate on rebuild (`MayBatterySwap` suggests they don't stack; unverified).
- Save timing: do mod data and the player's inventory always persist in the same save write?
- What a new `area_no` (5) does in reputation and rumour code.
- Whether a recharger in the shop competes for floor space (decides how much the rig's "free" is worth beyond the power bill and blackouts).

---

## Open Questions for the User

Defaults are this imagination's suggestions, not rulings.

**User answers (2026-12-02):** Q2 default ✓ | Q3 6 a day ✓ | Q4 → 4, upgradable to 8 then 12 ("upgradable? 4, 8, 12"; upgrade costs proposed) | Q7 default ✓, and a missed inspection takes everything, the rig included ("Everything"); a knockout never takes the rack (it isn't on the ground) | Q8 → the d20 stays, a fail is an electric shock, installing and upgrading take several rounds of work, a patrol may come between rounds (hide, or bolt to lure it off) | Q13 default ✓ (document it; a dev button returns everything) | the recharger is carried in hand, play-tested | every other question keeps its default.

| # | Question | Default | Alternatives |
|---|---|---|---|
| Q1 | Real items or an abstract stash? | **Real items** (your own cells come back) | Counts + fresh cells at computed charge (cheaper, loses identity) |
| Q2 | Where on the map? | **After the Sump**, a side spur, no boss, outside the matched pairs | After the Annex; after the Foundry |
| Q3 | Charge rate | **6 a day** per cell (mains; the store's commercial-power rate) | 3 (the store recharger; the exploration's default); 10 |
| Q4 | Capacity | ~~8~~ **Answered: 4, upgradable to 8 then 12** | A second rig later for 16 |
| Q5 | Which cells | **The recharger's rule**: owned, not disposable, no converter or hypertech; breeder at the tap's rate only | Plain and extended only |
| Q6 | Blackout | **The tap keeps charging**; the Substation open and crowded | Tap dead on blackout days (needs EF day records); Substation shut |
| Q7 | Risk | **Warned inspection** every 2–3 weeks; pull the tap or lose the whole rig; a knockout pulls it to 2 days | No risk in v1 (the exploration's default); random raids; lose some cells |
| Q8 | The build | **Recharger + 2 wire + 1 common electronics**, a cutter held; d20 vs 10; consumed; dismantle returns the recharger. **Answered: several rounds of work, each a d20, a fail an electric shock; the sweep between rounds (hide or bolt)** | Recharger only; no check; permanent |
| Q9 | Visit shape | **Short route once built** (yard → dead bay), plus the full route | Full route always |
| Q10 | Discovery | **Card appears after a Sump clear**; the first visit is the scout | A one-time room event in the Sump or Annex (moves gate rows); a Jackson rumour (Zoh only) |
| Q11 | Seizure and standing | **No standing cost** | Lower level −1 (their feeder) |
| Q12 | Battery salvage | **Only with the `charge` modifier (E6)**, low random charge | Never; full cells (too rich) |
| Q13 | Mod removal | **Accept and document**; a dev button returns everything to the shop | A store-side return on load |
| Q14 | Language | **English first** for play tests, ja/zh after (the news ruling) | All three at once |
| Q15 | Infra home | **EF** (ruling Q4): store, window, charge, reads, sim; **NE**: area, text, rows | — |

---

## Connections

### Feeds Into

- **EF proposal/plan:** named item store (E1–E5, E7, E8); a store's size per save (E9, no plan yet); the `charge` modifier (E6, may ride the item-state memo's `with` save-state work). After cart-buys.
- **NE content plan:** `ne_substation` area, rooms, salvage table, inspection clock in memory, English text, sim rows and the `matched.py` neutrality check, a docs page (`docs/substation.md`, like `docs/commissary.md`), README row.
- **News plan follow-up:** the line-loss and seizure stories.

### Draws From

- 2612021902-substation-charger-stash-ground-truth-explore.md (T1–T9, R1–R3): tags, the recharger's rule, the value formula, item flow, memory, the lazy-day pattern, the gate.
- Re-verified here from the decompiled game: `MachineRecharger` (`CHARGE_RATE` 3, 6 with commercial power, only with store power, owned non-disposable cells, 4×2, value 150); `PowerHelper.GetPowerSourceItemValue` (charge × value% if set, + base); `PowerHelper.ChargeBattery` refusals incl. blackout; `MaterialDirectory` ids and values (`wire` 16, `scrap_metal` 10, `common_electronic` 33, `rare_electronic` 350); `DebrisHelper` (wire cutter → wire, crowbar → common electronic, welder → scrap metal); `power_analyser` and `battery_hub` (`UnusedDirectory`; the power bay); `eng_keycard` registered; the store's power service costs `(day / 10 + 5) × difficulty` a day, nothing with the Power Line Hijack upgrade or during a blackout.
- NE: `docs/commissary.md` (short job, own rooms, neutrality), `docs/lockdowns.md`, `docs/extending.md` (a new destination), `docs/balance.md` (credits a night, the gate), `docs/rules.md` (load), `ExpeditionFramework/areas.json`.
- EF: `docs/memory.md` (save timing), `docs/areas.md` (one trip a night; rerouting), `docs/items.md` (modifiers, consume).
- 2611302101-decisions-to-review-memo.md: Q4 infra in EF; English first; close calls allowed in the paper; knockout takes ground gear.

---

## Seeds for Further Imagination

- **Dead drops:** the same store with other filters: the fence's drop box in the Foundry, a regular's standing order left at the Sump camp (the trades imagine's Orders).
- **The grid as a faction:** inspections, linemen, the Precinct's interest in who steals power; ties to the news imagine's dormant dials.
- **Power as currency below:** the copper crew trading for charged cells; a blackout market in the gallery.
- **The rig as an instrument:** a power analyser at the rig tells which areas are dark tonight (a news forecast through the grid).
- **Cells that power something below:** the game's station machinery reads charge ≥ 10; a Substation-charged cell that opens a door elsewhere.

---

## Revision Log

- **2026-12-02:** The user's answers applied — trigger: user answers 2026-12-02 relayed by the orchestrator (quoted: "upgradable? 4, 8, 12"; "Everything"; "Roll, but a fail is a electric shock. I'm thinking about can we have multi rounds in a single room? … patrol may appear and require the player to hide or bolt (to lure them away)"; rate 6, placement and knockout as defaults; recharger in hand, play-tested; mod removal accepted with a dev button). Essence and directions unchanged. Changed: capacity 4 → 8 → 12 (Vision, Possibility Space, Direction A **Upgrades**, Numbers, Challenges, Q4); the build as rounds of work with shocks and the sweep (Vision night two, Direction A splice check marked superseded, Possibility Space **Build** row, season table, Q8); seizure takes the rig and its upgrades (Vision, Direction B, Loss row); the rack safe from a knockout (Risk row, Direction A); new EF need **E9** (a store's size per save; no EF plan covers it), Phasing and Feeds Into; rounds need no EF change (checked); upgrades moved out of Directions Not Explored; answers block over the Open Questions table.
