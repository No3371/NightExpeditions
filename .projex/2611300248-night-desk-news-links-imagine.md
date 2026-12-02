# The Night Desk: news that reaches the night, nights that reach the paper

> **Status:** Draft
> **Author:** Claude Fable 5.2 (imagine-projex subagent)
> **Parent:** User
> **Seed:** "imagine for potentially useful in-game news to link with EF/NE"
> **Type:** Extension
> **Related Projex:** 2611270440-ne-content-expansion-a-imagine.md (Night Conditions, "The paper hears": built on, not repeated) | 2611270430-ne-content-expansion-b-imagine.md (the paper blaming "vandals") | 2611291852-trades-after-dark-imagine.md (`game.start.ID`, trade rooms: news gives them their busy days) | ExpeditionFramework: 2611261835-game-news-and-events-integration-surface-explore.md, 2611261930-newspaper-stories-and-news-read-plan.md, 2611262252-news-settled-rules-patch.md (the `news` effect and `news(ID)` read), 2611300245-area-lockdown-ground-truth-explore.md (lockdown, in flight) | ZohFramework: 2611261949-news-events-ps-verbs-plan.md (`/ps.news`, `/ps.news_active`) | ButcherHunt: 2611291809-butcher-ambush-plan.md (add-on that could file its own story) | 2611302101-decisions-to-review-memo.md (user rulings 2026-12-02 on the Questions)

**Why this repo:** almost every idea is content (a `when`, a card, a story, text in three languages). EF's share is four small pieces, each named beside the scene that needs it.

---

## Essence

**The paper is the one thing the shop and the night already share. Make it say what you did down there, and make what it says change where you go tonight.**

Must survive:

- **Deeper or home** stays the only question. News changes what a room costs or what an area holds. It may close one door, the Sump's included (ruled 2026-12-02, Q6); it never leaves the player with no night worth taking.
- **People, not monsters.** A story is about a crew, a shift, a precinct, a queue for water. News sends people somewhere: that is all a "condition" is.
- ~~**The paper never names you.**~~ **The paper never names you outright, but may come close** (ruled 2026-12-02, Q4: "a shopkeeper was questioned"). It prints what the precinct told it: "persons unknown", "a man found alive in the outflow". The player knows better. That gap is the voice.
- **The game's economy is not NE's to move by accident.** Stories are articles first. A story that changes a price, a queue of customers or a faction is a separate, explicit decision. **Made 2026-12-02 (Q1): economy in; stories may change prices and customers.** Factions (the dials) stay parked (Q2).
- **Numbers stay honest.** Every news read is 0 in every existing sim row, so the Foundry-over-Annex gate (`tools/matched.py`, bar +3.0 pp, margin under 1 pp per `docs/balance.md`) cannot move by accident.
- **No reflection.** Every game member named below is public and reached through code compiled against the game.

---

## Ground truth (read 2026-11-30)

### What a story is

The game has no news API. The newspaper is a view over **store events** (`StoreEvent`, kept by `StoreStation.Instance.storeEventManager`, saved with the game).

| Field | Meaning |
|---|---|
| `identifier` | The id every reader uses. Vanilla ids are bare (`crackdown`); mods prefix (`night_expeditions:annex_dead`) |
| `eventType` | `NORMALE` (real event: prices, customers, calendar) | `COSMETIC` (article only) | `INNATE` (rent day, calendar only) | `THREAT` (defined, never spawned) |
| `newsName`, `newsDescription` | Headline and body. **Baked at creation** in the player's language then; never re-localised |
| `duration`, `cooldown` | Days it runs; days before the random roll may pick it again (default 3) |
| `importance` | Sort key. The paper shows the top 4. Filler 1–2, price events 3–9, story news 4–9 |
| `negociationDatas` | Price shifts per item type (`"FOOD"`, +50). Real: read by haggling and price display |
| `addClientFromEventActionId`, `onActiveActionId` | Keys into the public static `StoreEventActionDict.actions`: event customers and requests |
| `IsKnown` | Shown on the calendar ahead of time. Queued faction operations start unknown; a faction perk (`SEC_TRUSTED`, `BM_NETWORK`, `LLTIPS`, `REV_FRIEND`, `UL_GOSSIP`) reveals them |
| `isLockDown`, `isBlockByLockDown` | A lockdown event ends and blocks the events marked blockable (riots, raids, gang war) |
| `isFactionOperation`, `sourceFaction` | Queued 4 days ahead by `StoreOperationManager`; one per faction at a time |
| `secPowerMod`, `revPowerMod`, `bmPowerMod`, `civilUnrestMod`, `upperLevelFriendlinessMod` | **Set, never read.** Inert |

**When one spawns:**

- Each morning (`OnDayStart`): queued events whose day has come start; then one random `NORMALE` roll (50% with none running, 35% with one, 25% with two, none at three; none before day 6); then filler `COSMETIC` stories until two events run.
- Day 7, once: `evidenceLockerBreakIn`. Weekly (day counter % 7 == 6): `lottery_draw`, if the lottery is unlocked.
- Each morning one random `NORMALE` event may be tipped: a **slip** on the counter and the event queued 2–3 days ahead, known (`PickRumorEvent`).
- Story beats: the game builds a `COSMETIC` story and queues it for tomorrow (`QueueFuturEvent(ev, 1, false)`).
- **A night's own timing:** events lose a day at sleep, before the morning. A 1-day story started during a night is gone before the paper. Tomorrow's paper means *queue it*, as EF does.

**Can a mod add stories?** Yes, without any capability and without reflection: `new StoreEvent{...}` then `QueueFuturEvent` or `ActivateEvent`; a blueprint added to the public static `normalEventBlueprints` joins the random roll; an entry added to `StoreEventActionDict.actions` gives it customers. At least eight workshop mods do exactly this (EF explore doc, workshop table). None of it is a declared modding API.

### The game's real news, and what each could do to a night

"Live" = fires in an unmodded game as read from the decompile. Odds are blueprint weights in the random roll.

| Id | Kind, length | What it does today | Live | A night under it |
|---|---|---|---|---|
| `stationWideBlackout` | Normal, 2 d, weight 4, importance 9 | Cells +50%, guns and ammo +25%; shop power off | Rare | **All three areas dark.** Keypads and card readers dead: doors pry or stand open. Patrols hide DC down (they can't see either). The Annex's Lockdown Unit runs on backup |
| `powerShortage` / `powerPlantMaintenance` | Normal, 2 d / 1 d, weight 7 / 10 | Cells +66% / +33% | Yes | Foundry banked and dark for the night (expansion-a's *Cold shift*, now with a cause) |
| `water_treatment_breakdown` | Normal, 3 d, weight 15 | Water, rations, drinks +50%, purifiers +40%; panic and corporate buyers | Yes | **The Sump is where the water is.** Pump crew working, not hostile; more people with jugs; `#water` buys twice the goodwill; clean water found there sells high all week |
| `scheduled_treatment_maintenance` | Normal, 2 d, weight 15 | Same, milder (+35%) | Yes | Pumps off on schedule: *Low water* (expansion-a), announced in the paper the day before |
| `miner_return_ice_asteroid` | Normal, 2 d, weight 15 | Water −25%; ice miners visit | Yes | Miners drinking their pay: the Sump is nearly empty. A stranger with stories instead of a knife |
| `badNutrifruitHarvest` | Normal, 3 d, weight 15 | Food +50%; soup-kitchen request; food buyers | Yes | **Hunger.** `#food` as bait or a gift counts double. Rats bolder. The Commissary job: thinner shelves, more staff, every find worth more |
| `seedShortage` | Normal, 2 d, weight 15 (retired once nutrifruit is freed) | Food +33%, seed +50% | Yes | The reed bed (trades doc) is being cut by others: a race |
| `medicalSuppliesShortage` | Normal, 2 d, weight 15, importance 6 | Medical +50%; three requests; a pharmacist | Yes | Bandages rarer in rooms. The stranger asks for medicine and remembers it. The Annex medic's cold-box is the prize |
| `oxymoreWave` | Normal, 2 d, weight 6 | Medical +25% | Yes | Users down below: shaking hands, bad aim, easy to talk round, quick to rob you |
| `construction_project` | Normal, 3 d, weight 15 | Material +30%; two requests | Yes | **Scrap rush.** Looter crews strip the Foundry: more fights, more material in every search |
| `miningExpeditionReturn` | Normal, 1 d, weight 15 | Material −25% | Yes | Nobody bothers with the Foundry tonight: quiet, picked over by day |
| `storeroom_excavated` | Normal, 1 d, weight 15 | Household −20% | Yes | Someone dug into a sealed room: a one-night side passage (`docs/side-passages.md`) |
| `lower_level_mob_justice` | Normal, 1 d, weight 8 | Guns, ammo, armor +33%; a lynching citizen visits | Yes | A crowd in the Sump has someone. Step in, or walk past: the ledger's mercy or greed, for once with witnesses |
| `cruiseShipDocked` | Normal, 2 d, weight 10 | Tourists | Yes | A tourist who went looking for the real station. Walk him out, or don't |
| `evidenceLockerBreakIn` | Normal, 1 d, **day 7, every save** | Security and black-market requests; an evidence seller | Yes | **The one night every save shares.** Annex jumpy (alarm starts 2), and some of what you find is tagged evidence |
| `lottery_draw` | Normal, 1 d, weekly | The draw | Yes | Draw night: the `slots` room and `#lottery` tickets (already in `rules.json`) pay differently |
| `rev_mobilization_secret` | Faction, 3 d, importance 4 | Guns, ammo +25% | Yes (revolution power ≤ 25) | Revolution crews staging in the Foundry: buyers, not targets |
| `bm_illegal_weapon_shipment` | Faction, 2 d, after day 9 | Guns, ammo −35% | Yes | A crate is somewhere down there and one crew is ahead of you. The peddler's cart is full |
| `ul_household_relief` | Faction, 2 d | Household −40% | Yes | Nothing (upper level; no night link worth forcing) |
| `sec_budget_increase` | Faction, 1 d | None | Early only | New kit on Annex patrols for one night |
| `crackdown` | Faction, 2 d, importance 6 | **The shop door will not open at night** (`door_crackdown`); one phone contact (`odin_crackdown`) goes quiet | **Dormant** | No night at all. The night *before* is the story: last chance out |
| `sec_martial_law` | Faction, 3 d, importance 9, `isLockDown` | Ends riots, raids, gang war; `IsStationOnLockdown()` | Dormant | The Annex is empty of patrols and full of barricades, or shut |
| `sec_increase_patrols` | Faction, 4 d | None | Dormant | The Annex sweep card (`word_security`) every night; hunting patrols in the Sump and Foundry |
| `sec_raid_black_market` | Faction, 2 d | Narcotics +50%, guns, ammo +40% | Dormant | The peddler is not at his cart. He is in the Sump, selling cheap and fast |
| `sec_raid_revolution`, `raid_security`, `rev_raid_upper_level`, `rev_mobilization` | Faction, 1–2 d | Price swings (medical +75% on `raid_security`) | Dormant | Aftermath rooms: the fight already happened; the wounded, the dropped kit, whoever came to pick it over |
| `bm_gang_war` | Faction, 3 d | Medical +50% | Dormant | Two crews in the Foundry shooting at each other, not at you, until you are seen |
| `ll_riot`, `ll_worker_strike` | Faction, 1 d / 3 d | Food, water, guns up | Dormant | Strike: pump crew and Foundry night watch are not at work. Pumps off; nobody on the gate |
| `rent_day`, `mortgage_payment`, `cartel_visit` | Innate, calendar only | Rent | Yes | "Rent is due tomorrow" on the night card: a reason to go deeper |
| Filler (`ArtistShowcase`, `MaintenanceCrewStrike`, ... 13 ids) | Cosmetic, importance 1–2 | Text | Yes | None. Leave them alone |
| `eleanorLeak`, `louAdmiralAssassinated`, `louWarehouseShootout`, `Wanted3CapturedEvent` | Cosmetic story news, 1 d | Text | Story | `louWarehouseShootout`: a warehouse room, the morning after |
| `StationBlockaded`, `PirateRaid`, `RepublicMarineArrived`; the `EventUnused` list (`SerialKiller`, `Outbreak`, `MartialLaw`, `CoupEtat`, ...) | Defined, never queued, most with empty ids | Nothing | No | Unreadable. Do not build on them |

**Two findings that change the plan:**

1. **Ten of sixteen faction operations never fire in an unmodded game.** They are picked by five dials on `StoreStation.Instance.storeOperationManager` (`secPower`, `revPower`, `blackMarketPower`, `lowerLevelUnrest`, `upperLevelFriendliness`: public, saved whole numbers). The game only ever raises `secPower` (+4 a day) and `upperLevelFriendliness`. `revPower` and `blackMarketPower` stay 0, unrest stays 25, and the events' own `*PowerMod` fields are never applied. So crackdowns, raids, riots, strikes, the gang war and martial law are written, localised and waiting for something to move the dials. Other mods may already do so.
2. **The game already has a city-wide lockdown.** `crackdown` shuts the shop's night door for two days with its own tooltip. No area mod needs to model "the whole city is closed": it reads `news(crackdown)`.

### What EF, ZF and NE have today

| Piece | State |
|---|---|
| EF `news` effect (`docs/game.md`) | Ships. Publishes a **cosmetic** story as `PACK:id`: `headline`, `body` (lines with args), `days` 1–30, `duration` 1–7, `importance` 1–10. Same id replaces. No price, no calendar, no slip, no customers |
| EF `news(ID)` read | Ships. 1 while an event with that id runs **today**: a pack's, the game's, another mod's. Works in rooms, loot `when`, area `when` / `hidden_when`, intel `when`. In `ef-sim` it reads `bridge.game`'s `news:ID`, 0 unless a row sets it |
| ZF `/ps.news`, `/ps.news_active` (`docs/verbs.md`) | Ship. Same story shape; `news_active` reads any id. The `schedule` moment can also `/ps.queue` a customer, `/ps.inspect`, `/ps.night_log` |
| NE | **Uses none of it.** No `news` effect, no `news(` read in `ExpeditionFramework/*.json`, none in `ZohFramework/main.zoh`. The city hears through reputation (`docs/reputation.md`), map cards and customer rumours (`docs/rumours.md`) only |
| ButcherHunt | Reads `game.butcher_hunting`, `game.butcher_hunt_service`; publishes nothing |
| In flight | Area lockdown (EF/NE, being planned: treated here as coming). Trades T1–T3 with `game.start.ID` |

So **news → night costs no framework at all today**, and **night → paper costs only text**. Everything below that asks EF for something says so.

---

## Vision

Morning. The paper is on the counter under yesterday's takings.

> **TWO OFFICERS DEAD IN ANNEX NINE.** Precinct seals the sector pending inquiry. No arrests. A spokesman declined to say what the officers were guarding.

You know what they were guarding, because it is in your back room. The first customer of the day reads the headline upside down while you count his change and says the Annex has been a grave for years, and nobody sealed it for the people who went missing there. The night map shows Annex Nine greyed out, three days. It also shows the Foundry with a new line on its card: *the watch has been pulled to the Annex cordon*.

Two days later the paper has something else. The treatment plant is down; water is up half again. Everyone who reads it thinks about the price. You think about the Sump, where the old main still runs clean above the second stair, and about the pump crew who will be down there tonight with wrenches instead of knives, too busy to care who walks past carrying empties.

A week on: a short paragraph on page two. *Pump hall running unattended. Lower-level residents report the Warden has not been seen.* No mention of how. No mention of you. A man buying rope nods at it and says somebody finally did.

That is the loop. The paper tells you where the city's people are tonight. You go, or you go elsewhere. The next paper prints the precinct's version of it, and the people who come into the shop have read it.

---

## Possibility Space

### Dimensions

| Axis | Now | Could vary |
|---|---|---|
| Who writes the story | The game | The night | an add-on pack | a customer scene (ZF) |
| What a story is | Article | Article with a clock (calendar, "ends in N days") | a real event (prices, customers) | a dial nudged |
| What it changes below | Nothing | Who is there | what is dark, wet, open | what is worth carrying | which area is shut |
| When you learn it | The morning it starts | The day before (calendar, slip) | from a customer | from something found at night |
| Whose version | — | The precinct's | the street's (rumour says otherwise) | nobody's (a quiet night prints nothing) |
| How often | — | A first, once per save | every notable night | never twice running |

Fixed: three areas as base; d20 and Nerve; the gate; optional deps stay optional; no reflection; three languages (English first for a play test, then ja/zh: Q9, 2026-12-02).

### Directions explored

#### 1. The city's news reaches the night (no framework)

A **`paper` card** per area: one intel slot whose pool entries each carry `when: news(ID)`. It is not `told`: the paper already told you, so it shows without Zoh Framework and without a customer. `run_start` reads `news(ID)` and sets run vars; rooms, pools and loot answer through `when` and `weight`. This is expansion-a's *Night Conditions* with the dice taken out: the condition is whatever the paper says.

First six, picked for being live, frequent and about people:

| Story | Area | Tonight | Card |
|---|---|---|---|
| `water_treatment_breakdown`, `scheduled_treatment_maintenance` | Sump | Pump crew at work: `patrol` there passes on a nod, more strangers with jugs, `#water` goodwill doubled, one extra clean-water find at the main | "Plant's down. Everyone with a jug is in the Sump tonight." |
| `stationWideBlackout`, `powerShortage` | All / Foundry | `dark` rules on every floor, keypads dead (pry or force only), `door` readers dead (stand open), patrol hide DC −2 | "No lights below either." |
| `construction_project` | Foundry | Looter crews in two rooms out of three; +1 material find per search | "Builders are paying. So everyone's cutting scrap." |
| `medicalSuppliesShortage`, `oxymoreWave` | Annex, Sump | Half the bandage finds; the stranger asks for medicine; the medic's cold-box holds more | "No dressings in the city. Know where there are some?" |
| `badNutrifruitHarvest` | Sump, Commissary | `#food` bait and gifts count double; rats open bold; Commissary staff doubled, finds richer | "People are hungry enough to be down there for it." |
| `evidenceLockerBreakIn` | Annex | Day 7, every save: alarm starts 2; one find is tagged evidence, wanted by the security and black-market requests the game opens that same day | "Precinct lost something last night. They're looking hard." |

What follows: the newspaper becomes something a night player reads for work. The price line the game prints under a story ("+50% WATER") now has a second meaning, and the game's water and food merchants (trades doc) get their best nights from their own trade's bad news.

Edge: the random roll is one story a day at best, and none at three running. Many nights have no paper card. That is right: an ordinary night should stay ordinary.

#### 2. The night files its story (text only)

`run_end` publishes at most **one** story per night through EF's `news` effect, chosen top-down like the ledger's read-back (`docs/ledger.md`), and only when something happened that a precinct clerk would write down.

| Priority | Happened | Headline (en, sketch) | Importance |
|---|---|---|---|
| 1 | Security killed in the Annex | TWO OFFICERS DEAD IN ANNEX NINE | 7 |
| 2 | Seen on the Commissary job | COMMISSARY STORES RAIDED; STAFF DESCRIBE TWO | 6 |
| 3 | A boss dead, first time for that boss | PUMP HALL RUNNING UNATTENDED | 5 |
| 4 | Commissary job, unseen | STOCK COUNT SHORT AT COMMISSARY. MANAGEMENT BLAMES RATS | 4 |
| 5 | Kade walked away again | ROGUE ENFORCER STILL AT LARGE | 4 |
| 6 | Knocked out | MAN FOUND IN SUMP OUTFLOW, ALIVE | 3 |
| — | Anything else | Nothing. A quiet night prints nothing | — |

**The ledger writes the angle.** The same dead Warden reads three ways, picked by tonight's counts, which today only choose lines the player alone sees:

- Noise ≥ 12: "Residents report gunfire for the better part of an hour."
- Quiet (noise ≤ 3): "No one heard anything. A maintenance crew found him at shift change."
- Non-lethal: "Found bound and alive. He declined to describe who did it."
- Greed ≥ 3: "The hall had been stripped to the pipework."

The ledger stays narrative: the story changes no roll. But it stops being private.

**Serials.** One id, replaced each time (EF replaces by id). `kade` is a running story: at large, sighted again, then expansion-a's ending for him printed as the last entry. The Sump after its Warden: unattended, then a new crew, then "pumps restored".

**Add-ons file their own.** The Butcher Hunt publishes `butcher_hunt:butcher_dead`; NE's rumour pool or a customer line reads `news(butcher_hunt:butcher_dead)`. Neither pack depends on the other: the paper is the bus. **Ruled 2026-12-02 (Q8): BH files its own story.** Other mods already read ids this way (`gunsmith_expansion` reads `bm_gang_war`).

#### 3. A story with a clock: the lockdown reports itself

The lockdown mechanism is being designed elsewhere. What news can give it:

**What could drive one**

| Driver | Source | Closes | Opens or sweetens |
|---|---|---|---|
| Officers dead in the Annex | The night | Annex Nine, N days | Foundry watch pulled to the cordon: its `patrol` gone |
| Seen at the Commissary | The night | The Commissary offer (the thief already waits 4 days after a refusal) | — |
| A Foundry boss dead, loudly | The night | Foundry, 2 days: "private guard posted" (upper level's money) | Annex patrols thin |
| `sec_martial_law` | The game (dormant) | Annex Nine | Sump: nobody is watching it |
| `crackdown` | The game (dormant) | Everything: the game shuts the door itself | The night before, flagged |
| `stationWideBlackout` | The game (rare) | Annex Nine: bulkheads fail shut | Dark Sump and Foundry |
| `evidenceLockerBreakIn` | The game (day 7) | Nothing: too early and too certain to punish | — |

**Ruled 2026-12-02 (Q6): news may shut the Sump too.** No driver above does yet; one that does follows the same rule and the Essence line (another night stays worth taking).

Rule for all of them: **a closure names where the people went.** The cordon needs bodies; they came from somewhere; that place is easier tonight. Otherwise a lockdown is only a smaller game.

**What could report one**

- The story that starts it (direction 2, priority 1).
- The card on the shut area: who sealed it and until when.
- A customer: "Annex is taped off. Good. Should've been years ago." (ZF, `/ps.news_active`.)
- The reopening, two lines, page two: "ANNEX NINE REOPENS. Precinct names no suspect."
- **The game's own clock.** A non-cosmetic event prints "[ends in N days]" in red under its article and, when known, sits on the shop calendar. EF's `news` is cosmetic only, so it gets neither. One small EF field (`I2` below) would let the sealing story carry its own countdown in two of the game's own displays. Taken one step further, the event *is* the timer: saved by the game, readable as `news(night_expeditions:annex_sealed)` by rooms, cards, customers and other mods. That is offered to the lockdown plan as an option, not designed here.

#### 4. The paper comes into the shop (ZF, no framework)

- **They read it too.** A small-talk line keyed on `/ps.news_active "night_expeditions:ID"`, said by the same locals who pass rumours (`ZohFramework/customer_lists.txt`). One or two lines per story. With Zoh Framework absent, the paper and the cards still carry the link. **Confirmed 2026-12-02 (Q7):** without ZF, paper and cards only; with ZF, customers too.
- **Someone comes because of it.** The `schedule` moment, on a morning an NE story runs: `/ps.inspect` after officers die (the precinct checks who sells 9 mm nearby); a scrap buyer `/ps.queue`d after a Foundry clear; the food thief the morning after the Commissary, pleased or furious. Customers the game already has, sent on the right day.
- **The street's version.** A rumour that contradicts the paper: the paper says vandals, the customer says one man with a pistol and a satchel, and looks at your satchel.

#### 5. What you find is tomorrow's headline (small framework)

Night → day, as information:

- **The duty sheet.** A find in the Annex marks the precinct's queued operation as known. The calendar shows it, the game logs its own "a faction shared its plans" line. Normally a perk at high security standing does this; here you stole it.
- **The tip.** A find that is the game's own slip: one call to the game's `PickRumorEvent()` puts the slip on the counter and queues a real price event 2–3 days out. A night's reward that is neither credits nor kit: three days' warning on water or medicine.

#### 6. The dials (large, and not NE's alone)

The night moves the five dials. Bribes and peddler trade raise `blackMarketPower`; dead officers lower `secPower` and raise unrest; mercy in the Sump lowers unrest; the Slag Hound leader's death lowers `revPower`. Then the game's dormant operations start to happen, and they happen *because of a month of your nights*: you fed the black market until the precinct cracked down and your own door stayed shut for two days.

It is the most alive version of the seed and the one with the least ground under it: it wakes code no unmodded save has run, it changes prices for players who never go out at night, nothing in the game ever lowers the dials again, and other mods may be writing the same numbers. A direction to probe, not to plan. **Ruled 2026-12-02 (Q2): parked.**

### Directions noted, not explored

- **Real price events from the night** (a scrap glut after a Foundry clear): punishes the player for selling what he just carried home. Wrong way round.
- **NE stories in the random roll** (a blueprint in `normalEventBlueprints`): news about the areas with no cause. Possible; the caused ones are better.
- **A special edition** as a paper book (`ModHelper.RegisterPaperBook`): a keepsake front page for the capstone night. Heavy; one-off.
- **Picture per story:** "Better Newspapers: Illustrated News" keys pictures by event id. NE could ship art that only shows with that mod. A different mod's surface; its own decision.
- **Threat events** (`PirateRaid` and others): empty ids, never queued. Nothing to read.

---

## Ranked: value to play against cost

Cost counts EF pieces, sim rows and text keys (× 3 languages). T0 = no framework.

| # | Idea | Value | EF | Content | Text keys | Gate risk |
|---|---|---|---|---|---|---|
| **N1** | **Paper card + six live stories reach the night** (direction 1) | High: every save sees it weekly; makes the paper a tool; serves the non-gun trades | None | 1 slot × 3 areas; run vars; `when` / `weight` on existing rooms and pools | ~10 cards + ~12 room lines ≈ 22 | None if all behind `news()`; twin rows per story |
| **N2** | **The night files its story, ledger picks the angle** (direction 2) | High: first time the city visibly answers a night; cheap | None | One `run_end` block | 6 stories × (1 head + 3–4 bodies) ≈ 28 | Outcome numbers none; digests change (see below) |
| **N3** | **Lockdown told through the paper: sealing story, card, reopening, "where the people went"** (direction 3) | High: turns a penalty into a choice | None beyond the lockdown itself (I2 optional) | 2–3 stories, 3 cards, one sweetened area per closure | ~12 | Sweetener must sit behind the lockdown read (0 in old rows) |
| **N4** | **Customers have read it; someone comes because of it** (direction 4) | Medium-high: the day answers the night | None (ZF only) | Lines in `main.zoh`; 2–3 `schedule` rules | ~14 | None (shop side) |
| **N5** | **Day 7: the evidence locker night** | Medium-high per cost: one scripted night every save shares | None | One card, one alarm start, one tagged find | ~5 | None |
| N6 | Serials: Kade, the Sump after the Warden | Medium | None | Memory stage per serial | ~12 | None |
| N7 | Tomorrow's paper on tonight's card (`news_in`) | Medium: "pumps off tomorrow", "crackdown tomorrow, last night out" | I1 | Card `when` | ~6 | None |
| N8 | The duty sheet / the tip (direction 5) | Medium: information as loot | I4 | 2 finds | ~6 | Loot table entry behind a `when` |
| N9 | Add-on stories (Butcher dead) read by NE | Low-medium; nearly free | None | 1 story in ButcherHunt, 1 rumour line in NE | ~4 | None |
| N10 | Dormant-operation nights (gang war, strike, raid aftermath) | High *if* they ever fire | None to read; I5 to cause | 4–6 conditions | ~25 | None |
| N11 | The dials (direction 6) | Highest ceiling, least certain | I5 | Balance work across the whole game | ~8 | NE rows none; the base game's economy: real. Parked (Q2) |

**Top five: N1, N2, N3, N4, N5.** All five need no framework work. Together about 80 keys, 240 lines of text. **Approved 2026-12-02: N1, N2, N3 and N5 become the first news plan, English text first** (N5 added by the user's follow-up 2026-12-02; ~~N1, N2, N3 only~~).

---

## Texture & Detail

### The voice

Wire copy. Short declaratives, passive where the precinct would hide behind it, one quoted official who says nothing. No adjectives the precinct wouldn't use. The player is "persons unknown", "an armed individual", "a man". The dead get a job title, not a name, unless NE already named them.

> **PUMP HALL RUNNING UNATTENDED.** Lower-level residents say the man known as the Warden has not been seen since Tuesday. Water pressure is normal. The utility has no record of employing him.

> **STOCK COUNT SHORT AT COMMISSARY.** Management blames rats. Staff asked what kind of rat takes tinned meat by the case were told to return to work.

> **MAN FOUND IN SUMP OUTFLOW, ALIVE.** He had no papers and no explanation. A clinic released him this morning.

The last one is the player, ~~and the only time the paper gets close~~. Close calls are allowed (Q4, 2026-12-02): after a bad week the paper may hint at a shopkeeper ("a shopkeeper was questioned"), never by name.

### One slot, one line of JSON each

```json
{ "id": "paper", "pool": "paper", "chance": 100, "tone": "neutral" }
```

```json
{ "id": "paper_dry", "when": "news(water_treatment_breakdown) || news(scheduled_treatment_maintenance)" }
```

```json
{ "news": { "id": "annex_dead", "headline": "ne_news_annex_dead",
            "body": { "text": "ne_news_annex_dead_body", "args": ["run.kills_security"] },
            "importance": 7, "duration": 2 } }
```

Shapes only: the slot and pool fields follow `areas.json`'s existing intel entries, and the kill count is whatever the lockdown work ends up tracking.

### Cards are scarce: where the paper card sits

`intel_max` is 2 in the Sump, 3 in the Annex and Foundry; the city's standing cards come first, then the boss rumour, then room tips (`docs/reputation.md`). The paper card should go **first of all** (confirmed 2026-12-02, Q5): it is the only card with a cause the player can check, and it is absent on most days, so it costs a room tip only on days there is something better to say.

### Twice is noise

- At most one NE story per night; none on most nights.
- A boss story is once per boss per save (a memory flag). Second kill prints nothing.
- Confirmed 2026-12-02 (Q3): one story a night; boss stories on first kill only.
- NE importance 3–7. The game's own story news uses up to 9 and must win.
- The paper holds four. On a day with three real events and an NE story at 4, NE's may not show. Acceptable: the story is still running, customers still read it, `news()` still reads 1.

---

## EF infra, smallest version each

Content-driven: none of these is built until the named scene is being written.

| # | Piece | Smallest version | Needed by | Size |
|---|---|---|---|---|
| I0 | Nothing | `news(ID)`, the `news` effect, `/ps.news_active`, `/ps.queue`, `/ps.inspect` ship today | N1–N6, N9, N10 | 0 |
| I1 | `news_in(ID)` read | Days until a **known** queued event with that id starts; 0 when none or unknown. Reads the public `futurEvents` / `futurEventsDay` lists and `IsKnown`. Sim: `bridge.game` `news_in:ID` | N7; also lets the Commissary booking avoid a night the door will be shut | One read beside `news(ID)` |
| I2 | `news` field `"notice": true` | Publishes the story as a non-cosmetic, known event with no prices and no actions: red "[ends in N days]" in the paper, an entry on the calendar. `duration` cap raised for notices (to 14?) | N3's clock; the lockdown plan, if it wants the story to be the timer | One branch in `GameNews.Publish`; the settled-rules patch's range checks extended |
| I3 | `news` field `prices` | A list of `{ type, percent }` over a fixed list of the game's item-type names | Nothing in the top ten. Listed so it is not rediscovered. Economy is in (Q1, 2026-12-02): the piece a price-moving story would need, built when one is written | Deferred |
| I4 | `tip_off` effect | Two forms, each one public call: mark queued faction operations of one faction known; or call the game's `PickRumorEvent()` | N8 | Small; in-game check needed |
| I5 | `game.station.NAME` read + `station` effect | Five names in a compiled switch over `storeOperationManager`'s public fields; the effect adds a clamped amount | N10 (to cause), N11 | Small to build, large to balance |

Not needed: a `game.lockdown` read (`news(sec_martial_law)` and `news(crackdown)` cover the game's two), a story registry, any Harmony patch, any reflection.

---

## Challenges & Tensions

### Gate risk for the sim

- **Reads.** `news(ID)` is 0 in every existing row. Rooms, weights, loot and cards behind it cannot move a row. Each story gets its own twin rows (`game: { "news:water_treatment_breakdown": 1 }` beside the same row without), as trades get theirs.
- **Intel roll.** A new `paper` slot whose entries are all `when`-false should draw nothing. If the day's card roll draws a number for the slot before checking `when`, every existing row's stream shifts. To check with `--digest` before any content is written: add the empty slot, expect identical digests.
- **Publishing.** `ef-sim` records the stories a run publishes and `--digest` hashes them, so every row whose night files a story gets a new digest. Expected: re-baseline once. Outcome numbers move only if choosing the angle draws from the run's stream (a `variants` pick). Keep the angle a `cond` on ledger counts, no variants, and the clear and knock-out rates stay put, including on `days` rows where one night's stream feeds the next.
- **Sweeteners.** "Foundry watch pulled to the cordon" removes a patrol. It must read the lockdown, never the area alone, so `matched.py`'s Annex and Foundry rows see the same Foundry as today.
- **The dials** leave NE's rows untouched and move the base game. No sim covers that.

### The paper lies, and the player must still connect the dots

A story that never names the player outright (close calls allowed, Q4) is the right voice and a real risk: kill → headline → sealed Annex has to read as cause and effect. Three anchors carry it: the night log line the same morning ("Somebody will write this up"), the card on the sealed area naming the same event, and a customer who says it plainly. Without Zoh Framework there are two anchors, not three.

### An article is not an event

EF publishes cosmetic stories on purpose: no prices, no calendar, nothing to clean up, safe to remove the mod. I2 keeps that (no prices, no actions) but a non-cosmetic event counts toward the game's limit of three running events, so a long notice would thin the game's own random news while it runs. Worth knowing before the lockdown leans on it. An `INNATE` notice (as rent day; one workshop mod does this for calendar-only entries) may dodge the count but then stays off the paper unless the flags are set right. Untested.

### Baked text

A story keeps the language it was written in. A player who switches language mid-save reads yesterday's story in the old one. Same as the game's own.

### Three languages

`Localization/en.csv`, `ja.csv`, `zh.csv`; `en.csv` is 1,252 lines today. The top five add about 80 keys, 240 lines: a fifth again. Newspaper register is its own skill in each: Japanese headline style (noun-stop, no です/ます) and Chinese headline compression both differ from the room text NE has. `tools/rumour_keys.py` checks key parity for rumours; stories and paper cards would want the same check extended, or a sibling.

**Ruled 2026-12-02 (Q9): English first for a play test, then ja/zh.** The parity check runs when ja/zh land, not before.

### Other mods on the same paper

"Station Events" and "Better Newspapers" both re-lay the paper; one workshop mod patches `ActivateEvent` and may delay or alter any event, NE's included. NE reads vanilla ids that "Station Events" may also fire more often, which is free extra life for N1 and N10. Nothing to do but namespace ids (EF already does) and never assume a story arrived.

### Open unknowns

- Does the shop's night door gate EF's areas the same way as the game's own afterhours? If so `crackdown` already stops every night, and a booked Commissary night can be silently lost to one. Read as likely, not tested.
- The "dormant" finding is from reading the decompile for writes to the five dials. An in-game week with the debug panel would confirm it. Mods in the user's own list may already wake them.
- Does the intel day-roll draw before `when`? (Gate, above.)
- Does a `news` body with `variants` draw from the run's stream?
- `PickRumorEvent()` at night: it adds the slip to the selling table. Unknown whether the table accepts it outside shop hours, or whether it survives to morning.
- A non-cosmetic notice and the three-event limit; `INNATE` as the way round.
- The "Unsubscribed" starting perk hides the paper and the calendar. Stories still run and `news()` still reads them, so the night would change with no visible cause. Paper cards on the map would then be the only source: fine, if intended.
- How the lockdown tracks dead security, lethal against non-lethal: decides whether "TWO OFFICERS DEAD" can count them.
- Whether `evidenceLockerBreakIn` on day 7 lands before most players have reached the Annex at all.

---

## Questions for the user

1. **Articles only, or may NE touch the game's economy?** The top five are articles and reads. Price events and the dials change the day game for everyone. In, out, or behind a setting? → **Answered 2026-12-02: in.** Stories may change prices and customers.
2. **The dials (N11):** worth an in-game probe now, or parked? It is the only idea that makes the dormant half of the game's news fire. → **Answered 2026-12-02: parked.**
3. **One story per night at most, and firsts only for bosses:** right amount, or should every clear print? → **Answered 2026-12-02: one a night; boss stories on first kill only.**
4. **Does the paper ever get close to naming the player?** "A shopkeeper was questioned" after a bad week is a strong beat and breaks the rule above. → **Answered 2026-12-02: close calls OK.** The paper may hint at the player; the Essence line is revised.
5. **Paper card first in the `intel_max` order**, ahead of the city's standing cards? → **Answered 2026-12-02: yes, first.**
6. **Closing the Sump.** It is the starter area. Should any news ever shut it, or only change it? → **Answered 2026-12-02: news may shut the Sump.**
7. **Zoh Framework's share.** N4 needs it. Is "paper + cards without ZF, customers with" an acceptable split, as rumours are today? → **Answered 2026-12-02: yes.** Without ZF, paper and cards only; with ZF, customers too.
8. **Add-ons:** should The Butcher Hunt file its own story (N9), making "the paper as the bus between packs" a convention? → **Answered 2026-12-02: yes, BH files its own story.**
9. **Text:** 240 lines of newspaper register in three languages. Write all three at once per the usual rule, or English first for a play pass? → **Answered 2026-12-02: English first for a play test, then ja/zh.**

---

## Connections

### Feeds into

- **Approved 2026-12-02: one plan for N1 + N2 + N3 + N5** (planned: 2612021922-night-desk-first-news-plan.md; executed: 2612021922-night-desk-first-news-walkthrough.md) (the paper card with six live stories, the night files its story, the lockdown in the paper, the day-7 evidence-locker night; N5 added by the follow-up 2026-12-02), English first, one sim-digest check first; N2 shares its priority table with the ledger's read-back.
- ~~A plan for **N1 + N5** (paper card, six stories, day 7): content only, one sim-digest check first.~~ ~~N5 (day 7) later.~~ N5 joins the N1–N3 plan (user follow-up 2026-12-02).
- ~~A plan for **N2** (the night files its story), sharing its priority table with the ledger's read-back.~~ Folded into the N1–N3 plan.
- The lockdown plan: direction 3's driver and reporter tables, and I2 as an option for its clock.
- A ZF-side patch for **N4** once N2's ids exist.
- ~~An explore or in-game probe for the dials before anything is proposed.~~ Parked (Q2, 2026-12-02).

### Draws from

- The game's decompile: `StoreEvent`, `StoreEventManager`, `StoreOperationManager`, the `EventList*` and `OperationList*` classes, `StoreEventActionDict`, the shop door's tooltip.
- EF `docs/game.md` (News), `src/Game/GameNews.cs`; the EF and ZF news explores and plans listed above.
- NE `docs/ledger.md`, `docs/reputation.md`, `docs/rumours.md`, `docs/commissary.md`, `docs/rival.md`, `ExpeditionFramework/areas.json` (intel slots).
- 2611270440-ne-content-expansion-a-imagine.md: *Night Conditions*, *Places That Keep Scars*.

---

## Seeds for further imagination

- **The paper as the save's memory:** a back-issues page (paper book) listing every story NE ever filed in this save. The run history the game never had.
- **The correction.** Publishing the same id replaces the story: the paper prints a retraction two days later when the street's version wins.
- **A reporter.** One recurring customer who asks what you heard, and whose next story depends on what you tell her.
- **News the night prevents.** A queued event the player's night removes: the weapon shipment that never arrived because you took the crate.

---

## Revision Log

- **2026-12-02:** Recorded the user's answers to all 9 Questions (Q1 economy in; Q2 dials parked; Q3 one story a night, boss first kill only; Q4 close calls OK; Q5 paper card first; Q6 news may shut the Sump; Q7 ZF split confirmed; Q8 BH files its own story; Q9 English first, then ja/zh). Revised the Essence lines "never names you" (struck through, now "never outright") and economy, the door-closing line (Sump included), the voice note, the connect-the-dots tension, Fixed dimensions, direction 2 (BH), 3 (Sump closure), 4 (ZF), 6 (parked), Twice is noise, I3, Three languages, Ranking, Feeds into. N1 + N2 + N3 approved as one plan (old N1 + N5 and N2 plan lines struck through). — trigger: user ruling, decisions interview 2026-12-02 (2611302101-decisions-to-review-memo.md).
- **2026-12-02 (second pass):** N5 (day-7 evidence-locker night) included in the first news plan with N1, N2, N3; "N5 later" struck. Sections: Ranked (approval line), Feeds into — trigger: user follow-up ruling 2026-12-02 after the decisions interview (2611302101-decisions-to-review-memo.md): N5 is included in the first news plan.
