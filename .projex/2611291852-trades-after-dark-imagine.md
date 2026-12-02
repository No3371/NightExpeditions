# Trades After Dark: nights for the shopkeepers who don't sell guns

> **Status:** Draft
> **Author:** Claude Fable 5.2 (imagine-projex subagent)
> **Parent:** User
> **Seed:** "imagine EF or NE expansion to increase playability for non-gunsmith profession."
> **Type:** Extension
> **Related Projex:** 2611290350-melee-purpose-proposal.md (M4, M8: blades as tools — generalised here) | 2611270440-ne-content-expansion-a-imagine.md (Jobs, Conditions — built on, not repeated) | 2611270430-ne-content-expansion-b-imagine.md (threshold, errands — built on) | 2611291818-steady-nerve-plan.md, 2611291759-margin-tiers-plan.md, 2611291403-tight-rooms-plan.md, 2611291839-cover-and-guard-plan.md, 2611291839-dual-attack-plan.md, 2611291818-hidden-percent-rolls-as-visible-checks-memo.md (NE queue) | ExpeditionFramework: 2611291403-room-traits-ahead-plan.md, 2611291759-check-tiers-advantage-plan.md, 2611291800-night-insert-plan.md, 2611291839-dual-hand-items-plan.md | ZohFramework: 2611291749-ps-perk-verb-patch.md (`/ps.perk`) | ButcherHunt: 2611291809-butcher-ambush-plan.md (add-on precedent) | Plans from this doc: 2611300305-trade-tools-keys-plan.md (T1, done: 2611300305-trade-tools-keys-walkthrough.md), 2611300304-trade-eye-first-three-plan.md (T2 phase 1, done: 2611300304-trade-eye-first-three-walkthrough.md) + 2611300304-trade-eye-other-six-plan.md (T2 phase 2, done: 2611300304-trade-eye-other-six-walkthrough.md), 2611300304-trade-deal-plan.md (T3, done: 2611300304-trade-deal-walkthrough.md), 2612021843-deal-counter-and-black-lamp-plan.md (T3 trade window and the black lamp, done: 2612021843-deal-counter-and-black-lamp-walkthrough.md), ExpeditionFramework 2611300256-game-start-reads-plan.md (E1/E3/E5) | 2611302101-decisions-to-review-memo.md (user rulings 2026-12-02 on the Questions)

**Why this repo:** every idea below is content-led (events, tags, loot, text, sim rows); EF's share is three small reads. The user's rule is that framework grows only when content needs it, so the vision lives with the content and names the EF pieces it would ask for.

---

## Essence

**A shopkeeper goes down there, not a soldier. What you do all day should be what you're good at all night.**

Today a night asks one question of your shelf: *what gun did you bring?* The expansion makes it ask a second: *what do you know, and what do you carry that nobody else would think to?*

Must survive:

- **Deeper or home** stays the only question. A trade changes what a room costs you, never removes the choice.
- **People, not monsters.** A trade is a new way to deal with someone, before it is a new way to hurt them.
- **Knowledge is free, access is carried.** What a trade *knows* comes with the start (better odds, an extra line, a thing recognised). What a trade *opens* comes from an item in the bag, so any player who buys the tool can use it. Nothing is locked behind the new-game screen.
- **The gunsmith loses nothing.** No gun number moves. The gunsmith is one trade among ten, already served.
- **Numbers stay honest.** Trade content reads 0 in every existing sim row, so the Foundry-over-Annex gate (+3.72 pp against a +3.0 bar, `tools/matched.py`) cannot move by accident; each trade is measured by its own twin rows.

---

## Ground truth (read 2026-11-29)

### The game's starts

`StartingScenario.Vanilla()` and `NewGameData.HandleInitialItem()` in the game's `Assembly-CSharp` (decompile). "Night kit" = what of the start kit NE already reads.

| Start (`id` / `StartType`) | Trade | Start kit that matters at night | Standing | NE today |
|---|---|---|---|---|
| `gunsmith` / `GUNSMITH` | Prints, builds, sells guns | 4 pistols (handmade, 2 printed, 1 built), 5 `small_pistol_ammo` + 6 non-lethal, silencer, sights, mags, `screwdriver` (`#cutter`), `gun_part`, gun permit | security +25 | **Full.** Can set out on night 1, armed, quiet, with a tool. Loot (`ne_supplies`, `ne_arms`, Gunsmith Expansion crates) is his stock |
| `fence` / `FENCE` | Buys and moves stolen goods | Heavy handmade pistol (fair) + 2 `heavy_pistol_ammo` (8 rounds), `sec_keycard` (`#keycard`), `med_keycard`, `eng_keycard`, 2 `black_lamp`, 2 `dream_dust` (an NE drug) | black market +30, security −30 | **Partial.** One gun, one door key. Two of three keycards and both lamps do nothing |
| `rancher` / `RANCHER` | Breeds rats for meat | `kitchen_cleaver`, 6 rats, `serum_green` (2 uses), `marking_pen`, 6 small nutrifruit | — | **Thin.** A cleaver (`melee`, `cut`, `heavy` in EF's `main.json`; d6 +0 in `docs/melee.md`). Nothing reads animals |
| `aquafarmer` / `AQUAFARMER` | Raises fish in tanks | `kitchen_knife` (d5 +0), 2 water jugs, fish feed, `marking_pen` | — | **Thin.** A kitchen knife |
| `water_merchant` / `WATER_MERCHANT` | Tests, cleans, bottles, sells water | 3 bottled waters (`#water`), test strip box, purification tablet box, water filter, portable purifier | — | **Tools only.** `#water` washes the `tainted` rot and soaks a coat in the `vent`. No weapon: **cannot set out** |
| `hydroponic_farmer` / `FARMER` | Grows crops | 2 `water_ration_small` (`#water`), seeds (nutrifruit, fillerweed), nutrient tablets | — | **Tools only**, as above. No weapon: cannot set out |
| `chemist` / `DRUG_DEALER` | Cooks drugs; cartel start | 2 `bottled_water` (`#water`), `chem_scanner`, droppers, cylinders, `kotton_fabric`, `coffee_bean` | security −15, cartel faction | **Tools only.** Sells what `consumables.json` uses, but starts with none. `chem_scanner` is not a `#scanner`. No weapon: cannot set out |
| `apprentice` / `APPRENTICE` | General store (the new-player start) | 2 `processed_meat` (`#food`), juice, household goods | — | **Tools only.** Food is bait and goodwill. No weapon: cannot set out |
| `rock_bottom` / `ROCK_BOTTOM` | Nothing; 0 credits | — | — | **Nothing** |
| `junker` / `SCAV` (coming soon) | Scrap and ingots | `metal_scanner` (`#scanner`), `flashlight` (`#light`), satchel, 2 bandages | — | Best tool kit of all, no weapon |
| `organ_trader`, `street_food_vendor` (coming soon); `moonshiner`, `pharmacist` (hidden) | — | Not granted yet | — | — |
| `StartType.MODDED` | A mod's `StartingScenario.Register(...)` with its own `onStart` | Anything | — | Unknown by construction |

The game has no profession object beyond this: no skill list, no shop-category class. A trade is the start kit, a `networkUpgrade` entry set to 2 (`RETIRED_GUNSMITH`, `RETIRED_FARMER`, `RETIRED_CHEMIST`, `RETIRED_RANCHER`, `WATER_TRADER`, `AQUACULTURE`, ...; others such as `CHEMIST`, `BREWER`, `WINEMAKER`, `MINER`, `PHARMA` are bought during play), and what the player then builds. A save that started as a gunsmith can become a chemist.

Starting perks are a second axis (`StartingPerk`, 48 ids): `intimidating`, `diplomatic`, `alert`, `sentinel`, `proficient_scavenger`, `careful_scavenger`, `handy`, `tinkerer`, `lucky`, `unlucky`, `convict`, `sawyer_crew`, `illiterate`, `agoraphobia`, `nicotine_addiction`, `maimed`, ... NE reads one (`game.maimed` hides the areas).

### What NE gives, and to whom

- **Setting out:** `night_base.packing.needs` wants a `#weapon`, and a gun wants rounds (`ExpeditionFramework/areas.json`). Five starts own no weapon, though bare fists (d3 −1, non-lethal) exist as a fallback in a fight.
- **Fighting without a gun** (`docs/balance.md`): knife-only clears the Sump 16% careful, 38% pushing with 41% knocked out; about 5% in the Annex. A handmade pistol clears the Sump 47.5%, an SMG 90.5%. The night is a gun game.
- **Loot** (`ExpeditionFramework/loot.json`): `ne_supplies` is ammo and bandages; `ne_arms` is guns, a knife, crates; tiers add the game's junk, material, household, tool, medical, module and keycard tables; the Sump adds water and cheap food. Nothing is a seed, a chemical, a fish, an animal or a trade tool.
- **Tool tags** (`rules.json` `item_tags`): `light`, `pry`, `cutter`, `scanner`, `keycard`, `food`, `smokes`, `flashbang`, `smoke`, `explosive`, `water`, `antitoxin`, `lottery`. 13 tags, 31 items. No trade tool except bottled water and food is on the list.
- **Non-combat checks that exist:** standoff (`sneak`, `bribe`, `smokes`, `talk_down`, `bait`); `stranger` (give medicine or food, rob); `locker` (pry, cut, pick, force, keypad); `patrol` (wait); `dark` (light, feel); `sunken` (scanner, dive); `door` (keycard, explosive, wire); `barricade` (pry, shove); `vent` (cutter, water, dash); `cooler` (scanner); `tainted` (water, wade); `slots`; the peddler (a trade window). The skeleton of a non-combat night is there. It is keyed to a burglar's tools, not a shopkeeper's.
- **`debug_kit`** (`main.json`): satchel, handmade pistol, 4 ammo, 3 bandages, combat knife, flashlight, crowbar, smoke, cup noodle, 9 drugs. A gun kit.
- **Sim kits** (`sim.json`): `handmade`, `smg`, `smg-5med`, shotgun, knife, `pack_baton`, load and dose variants. No kit plays a trade.

### What EF can read about the player

`game.NAME` → `GameValues.Get` (EF `src/Game/GameBridge.cs`), a `switch` compiled against the game: `day`, `luck`, `roll_luck`, `wounds`, `maimed`, `clears`, `rep.FACTION`, `rep_exact.FACTION`, `news`, the Butcher reads, and `game.save.NAME[.KEY]` through the hand-written tables in `src/Game/SaveReads.cs`. Items: any carried id or tag (`carried(id)`, `carried(#tag)`, filters), weapon facts (`cells`, `reach`, `price`, `purposes`). **Nothing reads the start, a perk other than maimed, or a network upgrade.** Area `player` stats and intel/area `when` already accept `game.*`, so one new read reaches rooms, checks, loot (`when` on a loot entry), the map and rumours at once.

---

## Vision

The water merchant goes down to the Sump with a satchel of test strips and six bottles, two of them empty. He does not own a gun. In the second room the floor is ankle-deep in something that burns, and where the gunsmith sees *wade or go back*, he sees a third line: **Test it.** Rustwater with a solvent sheen: he knows which side of the room is shallow, and that the stuff coming out of the cracked main above it is clean. He fills the empties. Two rooms on, three people around a fire stand up. He holds a bottle out. Down here that is a week's wage. They sit back down, and one of them tells him where the sluice crew keeps its pump.

The rancher hears the Brood before she sees it and is the only person in the city who is pleased. She has a cleaver and a pocket of nutrifruit. Rats that would swarm anyone else stop and sniff. She comes home with meat dressed properly, a litter of something bigger than what is in her cages, and no bullet holes.

The chemist's scanner tells the medicine from the poison in the medic's cold-box, as the hint has always said a scanner would. It also tells him the Annex looter with the shaking hands is three hours past his last dose, and what that makes him willing to do for a pinch of dust.

The fence walks the Foundry with a black lamp. Half the "junk" down there is marked. She knows whose it is, what they would pay to have it back, and what they would pay for nobody to know it was ever here.

And sometimes the night starts in the shop. The retired farmer who sold you your first tray asks, sideways, whether you have ever been below the pump hall, because reed grows there that nobody has cut in ten years.

None of them had to become a gunman. Each of them went down as what they are, came back with something only they could use, and paid for it in the usual coin: noise, time, the bag getting heavy, and the walk out.

---

## Possibility Space

### Dimensions

| Axis | Now | Could vary |
|---|---|---|
| What makes you able | Gun, rounds, bandages | Trade knowledge | trade tools | trade stock | hired help | standing |
| How a trade is read | Not read | The bag (ids, tags) | the start (`game.start.ID`) | perks | what the shop has become (network upgrades) |
| How a room is passed | Fight, sneak, bribe, talk, bait | Sell | diagnose | harvest | handle animals | appraise | name-drop |
| What a find is | Guns, ammo, meds, scrap, modules | Trade stock | breeding stock | samples | orders | recipes |
| Why you go | Loot + boss | A customer of your trade asked | a seam only you can work | a sales round |
| Where it pays | Credits at the counter | Your own machines (tanks, cages, trays, lab) | a standing order | a regular |
| Packaging | In NE (ruled 2026-12-02, Q4: T1–T4 in NE; T5 commissions and T10 places as own packs; infra in EF) | One add-on pack per trade, as The Butcher Hunt | a "Trades" pack for all |

Fixed: three areas as base; d20 and Nerve; gun maths; the gate; optional deps stay optional; no reflection.

### Three ways to know a trade

| Read | Says | Cost | Good for | Weak at |
|---|---|---|---|---|
| **The bag**: `item_tags` + `carried()` | "You brought a chem scanner" | **None. Works today** | Access: tools as keys, stock as currency. Open to every start | Can't tell knowing from owning |
| **The start**: `game.start.ID` | "You started as a chemist" | 1 EF read | Knowledge: an extra line, better odds, recognition | Fixed at new game; a gunsmith who became a cook is still a gunsmith |
| **The shop now**: `game.save.networkUpgrade.KEY` | "You have the chemist's contact" | 1 EF table line (the field is `[ES3Serializable]`; `state` is a whole number) | Trades taken up mid-save | State values need reading; not every trade has a key |
| Perks: `game.perk.ID` | "Intimidating", "Illiterate" | 1 EF read | Who you are, apart from the trade | Not a trade |

Working rule: a trade is **`val.trade_X`** in NE's `rules.json`, an expression such as `game.start.chemist || game.save.networkUpgrade.CHEMIST >= 2 || carried(chemistry_guide)`. Content reads only `val.trade_X`. Which reads feed it can change without touching a single event, and an add-on can patch it.

### Directions Explored

Sizes: XS under an hour of content | S half a day | M 1–2 days with sim rows | L several days with three locales.

#### T1. Trade tools are keys (ranked 1)

*Fantasy:* "I didn't bring a crowbar. I brought what's on my shelf, and it turned out to open things."

The burglar's tag list widens to the shop's. Each is one `item_tags` line plus one event choice, the M8 "blades as tools" pattern of the melee proposal applied to trades.

| Item (start that owns it) | Opens |
|---|---|
| `chem_scanner` (chemist) | Joins `#scanner` for the `cooler` only ("tell the medicine from the poison"): new tag `#assay`. On `tainted`: names the rot, so the wade is safe |
| Water test strips, purification tablets (water merchant) | `tainted`: tablets clean it, no wade check. `sunken`: a strip says whether the dive will make you sick |
| `med_keycard`, `eng_keycard`, `cmd_keycard` (fence has two) | `#keycard` is `sec_keycard` alone today. Med card: the `cooler` opens clean. Eng card: Foundry `door` and `vent` valve. Cmd card: any |
| `black_lamp` (fence) | `locker`, `dark_body`: shows the owner's mark before you open it, so the roll for someone claiming it is known in advance |
| `marking_pen`, `labeler_blue` (rancher, aquafarmer) | Mark the way back: `head_home` −1 DC once a night. A grease pencil is the cheapest exit tool in the city |
| `serum_green` (rancher) | A dose in bait: the animal is out, not just fed |
| Seeds, nutrient tablets (farmer) | `stranger`, squatters: a gift worth more than food ("this is next month") |
| `kotton_fabric`, `coffee_bean` (chemist) | Fabric binds a bleed once, badly. Coffee to a `patrol`: the wait is safe |
| A live `rat` (rancher) | Let it go in a standoff: a distraction, `sneak` with advantage |

- **EF infra:** none. **NE content:** ~10 tag lines, ~14 choices with hint lines, text × 3 locales, `docs/rules.md` table.
- **Size:** XS–S each; ship in batches of three.
- **Gate risk:** none by construction. No sim kit carries these ids, so no existing row sees a new button; the hint lines (`missing`) are text. Verify digests with `matched.py`.
- **Reads the trade:** the bag only.
- **Add-on fit:** either. Tags add up across packs, so a "Trades" add-on can ship them by `patch`; but they are small and fix real gaps (`chem_scanner`, the keycards), so NE itself is the natural home. **Ruled 2026-12-02 (Q4): in NE.**

#### T2. The trade eye (ranked 2)

*Fantasy:* "I know what I'm looking at."

Each trade gets **Read the room**: a free look in rooms that touch its work, shown as an extra line on entry and sometimes one extra choice. Knowledge, not gear: it comes with the start.

| Trade | Sees | Gives |
|---|---|---|
| Water merchant | Water: `tainted`, `sunken`, `vent`, the Sump's hazard floors | The wade's and dive's `bad` tier is gone (margin tiers); says which bottle finds are basewater |
| Chemist | Substances and people on them: `cooler`, `tainted`, looters, the peddler's stock | Knows who in a standoff is in withdrawal (a dose is a sure bribe); the `cooler` never poisons |
| Rancher | Animals: rats, the Brood, hounds, the turtle | Sees `lax` or `hungry` before choosing; `bait` with advantage; never jumped by an animal |
| Aquafarmer | Anything in water; knots, nets, tanks | Sunken pits show their find before the dive; the turtle is passive unless stepped on |
| Farmer | Growth, rot, air | Smells the `vent` and the Foundry's hazard a room ahead (a `next.*` trait, as tight rooms); spots edible finds |
| Fence | Worth, and whose it was | Sees a locker's tier before choosing a tool; peddler shows his real price |
| Generalist | Customers | `talk_down` and the `stranger` show their odds as one step better: he has sold to these people |
| Rock bottom | The desperate | Squatters and strangers take him for one of theirs: no first strike from Sump people |
| Gunsmith | Guns | Sees a foe's weapon condition (a jam waiting); already rewarded by loot |

- **EF infra:** `game.start.ID` (shared piece E1). Optional: `next.*` traits (already planned in 2611291403-room-traits-ahead-plan.md) for "one room ahead".
- **NE content:** `val.trade_*` values, ~20 `if when` branches in existing events, ~40 text keys × 3.
- **Size:** M for all nine; S for the first three (water merchant, rancher, chemist).
- **Gate risk:** low. Effects are information, alarm and hazard hurt, not attack rolls. The start reads 0 in the sim; twin rows with `"game": { "start.rancher": 1 }` measure each. Watch: "never jumped by an animal" removes first strikes, which is health; measure it or make it `adv` on the first-strike roll instead.
- **Reads the trade:** `val.trade_X` (start, then network key).
- **Add-on fit:** poor as an add-on (it edits the inside of NE's events; a patch per event is brittle). Belongs in NE. **Ruled 2026-12-02 (Q4): in NE.**

#### T3. The counter comes with you (ranked 3)

*Fantasy:* "They're not enemies. They're people who can't get to my shop."

Two halves of one idea: **sell your way past**, and **go down to sell**.

- **Deal** (standoff choice, beside bribe and bait): opens the trade window with the people in front of you, using the peddler's machinery (`carts`, `asks_percent`, `pays_percent`). They buy what the trade sells at a premium (water and food in the Sump at 150%; drugs and smokes in the Annex; meat anywhere), with a purse the size of their drop. If they bought something, the standoff ends friendly and they are **regulars**: `memory` remembers the area has customers, and the next standoff there can open on "you're the water man".
- **Buy them out** (fence): the same window turned around. She pays 40% for what they carry, and takes their drop without a fight.
- **Night rounds:** the squatter's camp and the Commissary's back door become stops, not finds. Carry stock down, sell to people who can't come up. The reward is credits and standing (lower level up), paid for with bag space that would have carried loot home.
- **Orders:** a regular asks for something next time ("bring filters"). One `memory.$` text, one payout. This is the Jobs idea of 2611270440-ne-content-expansion-a-imagine.md, generated by the player's own trade instead of a rumour.

- **EF infra:** none expected: trade carts exist and the peddler opens one from an event. To verify: a cart opened from a standoff, and a cart whose buy list is filtered by tag.
- **NE content:** 1 standoff action, 3–4 carts, 2 stops, regulars memory, ledger line ("dealt"), sim bot rule + rows.
- **Size:** M.
- **Gate risk:** medium. A skipped fight is health. Kept off the gate by the trigger: Deal shows only when carrying `#trade_stock`, which no existing sim kit carries, so no existing row can press it. The real question is the new rows: a trader should clear less than a gun and be knocked out less. Target to set with the user (see Questions). Economy risk: a premium is a money pump; the purse caps it, as it caps the peddler.
- **Reads the trade:** the bag (`#trade_stock`); the trade eye (T2) adds the premium for your own goods.
- **Add-on fit:** ~~good. An add-on adds the action to `standoff` by patch and owns its carts and stops.~~ Superseded 2026-12-02 (Q4): T3 ships in NE.

#### T4. Seams: finds only a trade can see, and things only a trade can take (ranked 4)

*Fantasy:* "Everyone else walked past this."

Each area has a **seam** per trade: a find that is junk, or invisible, unless you know it or carry the tool to take it.

| Area | Water / farm / fish | Animals | Chemistry | Fence |
|---|---|---|---|---|
| Sump | Clean main: fill empties with basewater. Hydroreed, lifeweed, dream cap in the dark → seeds. Sturgeon roe in the deep pool | Brood litters: a live `rat` better than shop stock. Turtle and rat meat dressed with a blade (M4 of the melee proposal) | Solvent sheen on the water → `common_chemical` | The sluice crew's marked stash |
| Annex Nine | The annex's own purifier: filters, UV | Kennel block: old serum, feed | Med bay and evidence room: `restricted_chemical`, precursors, confiscated product | Evidence lockers: goods with an owner upstairs who pays for return, or for silence |
| Foundry | Cooling ponds: fish that should not be alive. Slag-heap gardens the strikers planted | A hound pup. The top find of the pack | Pickling acids, quench oil | Wage packets; plant tooling with a serial |

Rules: a seam is a `when` on a loot entry or a `search` branch (`val.trade_X` or the tool). Taking needs something to take it in: an empty bottle, a cage, a jar, a hand. The seam is the reason to go *deeper* as a non-fighter: the best piece per trade is in the Foundry.

- **EF infra:** none for most: loot `when`, `give_item` with modifiers (a `rat` with `min_age` is already documented), liquid fill. To verify: filling a carried empty container; a rat with better stats than shop stock; roe and fish.
- **NE content:** ~12 loot entries, 6–9 harvest choices, text × 3, docs.
- **Size:** M.
- **Gate risk:** none on knockouts (loot only). Economy: a trade's night should be worth about a gunsmith's in credits-equivalent (Foundry careful finds are about 340 a night, `docs/balance.md`). Draw risk: a `when`-false loot entry must not change anyone else's roll; confirm with digests.
- **Reads the trade:** `val.trade_X` to *see*, the bag to *take*.
- **Add-on fit:** very good, but **ruled 2026-12-02 (Q4): T4 ships in NE.** Loot is the documented patch surface (`docs/extending.md` § Adding to loot), exactly as Gunsmith Expansion's ammo and crates join today.

#### T5. Commissions: your customers send you down (ranked 5)

*Fantasy:* "Somebody who knows my trade asked me, because nobody else could do it."

A job on the night map (or told at the counter with Zoh Framework), offered only to the trade that could do it:

- Water merchant: "The stairwell tap's gone brown." Three samples from three Sump rooms; the answer changes which rumour the lower level hears.
- Chemist: the cartel wants a drum out of the Annex evidence room. It does not fit in a bag (a hand busy, as a ship bay).
- Rancher: "Bring me a breeder from the Brood. Alive."
- Farmer: reed cuttings from below the pump hall, back before they wilt (a room budget).
- Aquafarmer: roe from the deep pool; the Warden notices.
- Fence: a named item, no questions; a second buyer finds you on the way out.
- Gunsmith: a receiver from the Annex armory. He gets one too.

Pay is trade stock, standing with the trade's faction, and a regular.

- **EF infra:** `game.start.ID` in an intel `when` (E1). The Commissary job's shape (a booked night, a card) is the model; 2611291800-night-insert-plan.md gives the homecoming beat. A day-side ask that branches on the trade wants a Zoh verb beside `/ps.perk` (E4), only if the map card is not enough.
- **NE content:** 1 intel slot, 6–7 jobs, `run_end` payouts, text × 3, rumour lines.
- **Size:** M–L. One job is S.
- **Gate risk:** low: jobs pay outside the run. Rows that set a start need a `first_except`-style pin so jobs don't appear in plain rows.
- **Reads the trade:** `val.trade_X` on the offer; the bag during the night.
- **Add-on fit:** very good. One add-on per trade is exactly The Butcher Hunt's shape: a job, a night, a payout. **Ruled 2026-12-02 (Q4): T5 ships as its own pack(s);** the EF pieces it asks for (E1, E4) stay in EF.

#### T6. Trade nerve

*Fantasy:* "This is the one thing down here I'm not scared of."

Each trade has one kind of check it steels for free, once a night, on top of the 1 Nerve of 2611291818-steady-nerve-plan.md: the water merchant on `dive` / `wade` / `valve`; the rancher on `bait`; the fence on `pick`; the farmer on `search`; the chemist on `hazard`; the generalist on `talk_down`. The status row says STEELED (TRADE).

- **EF infra:** none beyond `adv` (2611291759-check-tiers-advantage-plan.md) and E1. **NE content:** 1 status, 6 `adv` terms. **Size:** S, after steady-nerve lands.
- **Gate risk:** none for existing rows (reads 0). Note `bait` and `talk_down` are outside Nerve's list on purpose (user: talk and trade stay as they are); a trade edge there is a design question, not an oversight.
- **Reads:** `val.trade_X`. **Add-on fit:** fair (patches 6 checks).

#### T7. Hire a hand

*Fantasy:* "I sell water. I pay people to be dangerous."

At the entrance: pay 40 / 100 / 160 credits for a hand who walks the night with you. A status, not a companion: soaks the first blow of each fight, swings once a turn (d6), leaves if you are loud or if you rob someone, takes a cut of the jackpot. Kade can be hired, once.

- **EF infra:** none (a status with `on` turn effects, `SpendCredits`). A real second combatant would be EF work; not proposed.
- **NE content:** 1 entrance choice, 1 status, 3 hands with lines. **Size:** M.
- **Gate risk:** medium, isolated: only rows that hire move. Same shape as the drug rows: a band (hired keeps X% to Y% of the twin's knockouts) rather than a gate.
- **Reads:** nothing: credits. It serves non-gunsmiths because they have money and no guns. **Add-on fit:** good.

#### T8. Perks as night traits

*Fantasy:* "The person I made at the new-game screen is the person who goes down."

`intimidating` → `talk_down` +2; `diplomatic` → bribes cheaper; `alert` / `sentinel` → first strikes less likely; `proficient_scavenger` / `careful_scavenger` → `search`; `handy` / `tinkerer` → `pry`, `wire`; `illiterate` → the keypad card's digits don't show; `agoraphobia` → at ease in tight rooms; `nicotine_addiction` → smokes give Nerve as usual, and a night without one starts SHAKY; `convict` → looters know the look.

- **EF infra:** `game.perk.ID` (E2). **NE content:** ~12 terms and lines. **Size:** S.
- **Gate risk:** none for existing rows; perks with health effects (`alert`) get a twin row.
- **Reads:** perks. Not a trade, but it is the cheapest way to make a non-gun build feel seen. **Add-on fit:** fair. **Ruled 2026-12-02 (Q7): later.**

#### T9. Setting out without a weapon

*Fantasy:* "I'm not going down to fight anyone."

~~`packing.needs` accepts a weapon **or a way out**: trade stock, a smoke, a hand hired.~~ **Ruled 2026-12-02 (Q2): yes, with no requirement.** `packing.needs` stops demanding a `#weapon`, and asks for nothing in its place (no trade stock, smoke or hand): any player may set out unarmed. Timing not set. Five starts can then go on night 1, with fists. The card names it: "Going unarmed".

- **EF infra:** none (`needs` is a filter list). **Size:** XS. **Gate risk:** none (no row is unarmed); a new unarmed row documents how bad it is.
- A rule change to the first line of `docs/rules.md`. ~~A user decision more than a build~~: decided (Q2); the build is unscheduled.

#### T10. A place per trade

*Fantasy:* "This one is mine."

A fourth destination per trade on the `night_area` template (`docs/extending.md` § A new destination): **The Headworks** (water: valves, cisterns, almost no people), **The Pens** (rancher: animals, no humans, nothing a bribe works on), **The Cook-House** (chemist: a cartel lab, hazards and people in withdrawal), **The Overgrowth** (farmer: a hydroponic deck gone wild), **The Lost Property** (fence: lockers, owners, nobody to shoot). Open to all; legible to one.

- **EF infra:** none. **Size:** L each. **Gate risk:** none (own rows). **Add-on fit:** best of all: one pack each, like The Butcher Hunt. Last because it is the most text for the fewest players.

#### T11. Trade verbs in a fight

A thrown flask strips plating; a net tangles; a cleaver gets advantage on animals; a name dropped at black market 50+ makes a looter stand down. *Deferred:* it is combat maths, the one place the gate measures, and it answers "how do non-gunsmiths fight" when the better answer is "why must they".

### Ranking

| # | Idea | Trades served | EF | Size | Gate risk | Why here |
|---|---|---|---|---|---|---|
| 1 | T1 Trade tools are keys | All | None | XS–S | None | Works today, fixes real gaps (`chem_scanner`, 2 dead keycards), open to every start |
| 2 | T2 The trade eye | All 10 | E1 | M | Low | The identity: the one idea that makes a trade *feel* different. Carries the shared read |
| 3 | T3 The counter comes with you | Sellers of water, food, meat, drugs; fence | None (verify) | M | Medium | The only idea that is about being a shopkeeper. A new way through a room |
| 4 | T4 Seams | All | None (verify) | M | None (economy) | The reward side: without it a trade survives the night and brings home ammo it can't use |
| 5 | T5 Commissions | All | E1 (+E4) | M–L | Low | The reason to go; needs 2 and 4 to be worth doing; natural add-on packs (ruled: own packs) |
| 6 | T8 Perks as night traits | Any build | E2 | S | None | Cheap, wide; not trade-specific; ruled later (Q7) |
| 7 | T6 Trade nerve | All | — | S | None | Waits for steady-nerve |
| 8 | T9 Unarmed setting out | 5 starts | None | XS | None | ~~A decision, not a build~~ Decided (Q2): yes, no requirement; timing not set |
| 9 | T7 Hire a hand | The rich and unarmed | None | M | Medium | Good, but it buys the gunsmith's night instead of making a new one |
| 10 | T10 A place per trade | One each | None | L × n | None | Best add-on shape, most work; ruled: own packs (Q4) |
| 11 | T11 Fight verbs | — | — | M | High | Wrong question |

Order of work that follows: T1 (no dependencies) → E1 + T2 for three trades → T4 → T3 → T5 as the first add-on. (Q4 ruled 2026-12-02: T1–T4 in NE; T5 and T10 as their own packs.)

### Directions Noted but Not Explored

- **A different door per trade** (water merchant by the headworks hatch): the threshold of 2611270430-ne-content-expansion-b-imagine.md already owns the entrance; a trade would be one more threshold choice there.
- **Night provenance at the counter** ("brought up from the Sump" as a selling point by day): a shop-side mod, nearer ProbablySecondHand than NE.
- **Trade-specific knockouts** (a chemist who is carried out loses product, not kit): interesting, touches `lose_found`.
- **Coming-soon starts** (organ trader, street food, moonshiner, pharmacist): no kit in the game yet; design when they ship. The organ trader and a body on the floor is an obvious and uncomfortable fit.

---

## Texture & Detail

### Shared EF infra

| # | Piece | Shape | Needed by | Reflection-free how |
|---|---|---|---|---|
| E1 | `game.start.ID` | 1 if the save's start is ID, else 0 | T2, T5, T6 | One arm in `GameValues.Get`: `StartingScenario.ResolveId(p.startType, p.startScenarioId) == id`, behind `PlayerStore.HasInstance`. Public statics and public fields, compiled against the game; a rename breaks the build instead of reading 0. Vanilla ids in a `GameReads.Starts` list so lint can warn on a typo; a mod's scenario id passes as text (the same comparison covers `StartType.MODDED`) |
| E2 | `game.perk.ID` | 1 if the starting perk is active | T8 | `StartingPerk.IsPerkActive(id)`, the call Zoh Framework's `/ps.perk` makes. `game.maimed` stays as the same read |
| E3 | `game.save.networkUpgrade.KEY` | The upgrade's state | `val.trade_X` for trades taken up mid-save | One line in `SaveReads.KeyedFields` with its key list: the existing keyed-entry pattern, `(p, d, key) => ...state` |
| E4 | Zoh `/ps.start "ID"` | The same read in a story | T5's day-side ask only | Mirror of `/ps.perk` |
| E5 | `ef-sim` | `"game": { "start.chemist": 1, "perk.alert": 1 }` | Every twin row | `bridge.game` already takes dotted names (`rep.F`) |

E1 and E2 are a few lines each plus docs and a `tests/Sim` case. T1, T3, T4, T7 and T9 need none of them.

### Measuring a trade

Sim kits to add (content, not framework): `water` (satchel, 3 bottled water, strips, tablets, 2 bandages, kitchen knife), `ranch` (cleaver, nutrifruit, serum, pen), `chem` (scanner, 2 dream dust, fabric, knife), `fence` (heavy handmade, 2 ammo, 3 keycards, lamp), `unarmed`. Each runs against the knife row on the same seed, with and without `game.start.X`.

A first target to argue about: **a trade kit in the Sump, careful, should clear about as often as the handmade pistol does today (47.5%) and be knocked out no more (8%)**, where knife-only is 16% / 16%. In the Annex and Foundry a trade should *survive* like a gun and *clear* less: it goes for the seam, not the boss.

`tools/matched.py` stays the gate for existing rows (digests identical is the proof for T1, T4, T8); trade rows get their own information block, as the `steadier` rows do.

### A water merchant's night, end to end

Pack: satchel (light load, −1 on every get-away), 4 bottled water, 2 empties, strips, tablets, a kitchen knife, a marking pen. Card on the map: "The stairwell tap's gone brown" (T5).

1. Entrance. *Mark the way* (T1): `head_home` DC 4 → 3.
2. `tainted`. Hint as today, plus the eye (T2): "Rustwater, solvent on top. Shallow on the left." *Test it* → sample 1 of 3. Tablets → cross dry.
3. Standoff, two scavs. *Deal* (T3): they buy two bottles at 150%; they sit; one names the boss. Regulars +1.
4. `sunken`. Strip says the water is foul: skip the dive. A seam (T4): the cracked main → fill both empties, basewater.
5. Rats. No trade answers rats. Knife, or *steel yourself* and run (trade nerve does not cover `flee`).
6. Sample 3 in the pump hall. Home at DC 3, light.

Home with: 2 basewater, 30 credits of sales, 3 samples (lower level +, a rumour changes tomorrow), no jackpot. A gunsmith's night it is not. It is a night.

---

## Challenges & Tensions

### A trade locked at the new-game screen vs. a shop that changes
Start-gated content is unseen by most saves and wrong for a gunsmith who took up chemistry. Hence "knowledge is free, access is carried" and `val.trade_X` as one patchable definition. The cost: a bought tool gives the gunsmith the chemist's door too. That is intended; the eye (T2) is what stays the chemist's.

### Soft trades cluster in the Sump
Water, reed, fish and rats are all Sump things, and the Sump pays least. Without seams in the Annex and Foundry a non-gunsmith has no reason to unlock them, and nothing to survive them with. T4's table puts the best piece of each trade in the Foundry; T3 and T7 are how they get there.

### "You don't have to shoot" is already NE's promise
Bribe, bait, smokes and talk exist. Deal (T3) must not be a fifth button with the same odds. Its difference: it *pays* instead of costing, takes bag space instead of credits, and leaves someone who remembers. If it reads as bribe-with-extra-steps it should be cut down to the regulars memory alone.

### Skipping fights is health
Everything that removes a fight lowers knockouts for the rows that use it. Existing rows are safe by trigger (they carry nothing that shows the new buttons), but a trade that is *safer than an SMG* would be the new best kit. Trade rows need a ceiling as well as a floor.

### Draws and digests
A `when`-false loot entry, a hidden choice, a hint line: each is expected to leave other players' dice untouched. Expected is not measured. T1 and T4 should land behind an identical-digest run before any number is argued.

### Three locales
T2 alone is about 40 keys × 3. The ideas that are cheapest in logic are the dearest in text.

### Overlap with the queue
- Tight rooms (2611291403-tight-rooms-plan.md) already favours the cleaver and kitchen knife: the rancher and aquafarmer get that for free.
- Guard (2611291839-cover-and-guard-plan.md) gives a blade a defensive turn: again theirs.
- Margin tiers give T2 its vocabulary ("the bad tier is gone").
- The hidden-rolls memo: T1's black lamp turns one hidden roll (the locker's claimant) into a known one, for one trade. Compatible; should follow whatever that memo becomes.
- The two content-expansion imaginations own Jobs, Conditions, the threshold and the paper trail. T5 is their Jobs with a trade filter; T3's orders are the same slot.

### Open Unknowns
- `PlayerStore.networkUpgrade` is saved and `NetworkUpgrade.state` is an int; the start code sets 2. That 2 means "owned" for upgrades bought in play is assumed, not read.
- The rancher's and aquafarmer's blades are tagged `melee` by EF; that they pass `packing.needs` in the game is not played.
- Can a cart open from a standoff, and filter what it buys by tag (T3)?
- Can a pack fill a carried empty container, or give a rat with chosen stats, or fish and roe (T4)? `give_item` with `min_age` on a rat is documented; the rest is not checked.
- Do `when`-false loot entries and hidden choices leave digests identical?
- Which of NE's nine drugs the chemist start can cook on day 1.
- What a mod-registered start (`StartType.MODDED`) should count as: nothing, unless its pack sets `val.trade_X`.

### Questions for the user
1. **What is a trade:** the start only, or what the shop has become (start + network upgrade + a carried guide)? The doc assumes the wider one. → **Answered 2026-12-02: the wide reading.**
2. **Unarmed setting out (T9):** may a player go down with no weapon if they carry trade stock or a smoke? → **Answered 2026-12-02: yes, with no requirement** (no stock or smoke needed); timing not set. T9 revised.
3. **How safe may a trade night be?** Proposed: Sump careful about the handmade pistol's 47.5% clear / 8% knocked out; deeper areas survive like a gun, clear less. Or should a trade be able to take the boss room at all? → Not ruled as asked. Ruling 1b (2026-12-02) accepts the Sump trade rows' miss of the 47.5% clear floor and lets T4 carry the reward side.
4. **In NE or as add-ons?** Proposed: T1 and T2 in NE (they fix NE's own events); T4 onward as a "Trades" add-on or one pack per trade, as The Butcher Hunt. → **Answered 2026-12-02: split at T5.** T1–T4 content in NE; T5 commissions and T10 places ship as their own packs; infra stays in EF.
5. **Which trades first?** Proposed: water merchant, rancher, chemist (most distinct kits, clearest Sump hooks). The generalist is the new-player start and has the least; should it go first instead? → **Confirmed 2026-12-02: those three first, then six.**
6. **Deal vs. the "talk and trade stay as they are" ruling** made for Nerve: is a new standoff action that opens a trade window inside that ruling or outside it? → **Confirmed 2026-12-02: outside.** Nerve never helps Deal.
7. **Perks (T8):** wanted, or a distraction from trades? → **Answered 2026-12-02: later.**
8. **E1's name:** `game.start.chemist` (the scenario id) or `game.start.drug_dealer` (the game's enum)? The doc uses the scenario id, because mods register scenarios by id. → **Confirmed 2026-12-02: the scenario id** (`game.start.<scenario id>`).

---

## Connections

### Feeds Into
- A proposal or plan for T1 (tags and choices; NE only).
- An EF plan for E1 + E2 (`game.start.ID`, `game.perk.ID`), with T2's first three trades as the NE consumer.
- A preplan for T3 (can a standoff open a cart) and T4 (fill, live cargo).
- ~~A first trade add-on pack (T4 + T5 for one trade).~~ A first trade pack: T5 commissions for one trade (T4 seams ship in NE, Q4 ruling 2026-12-02). T10 places as their own packs.

### Draws From
- The game's `StartingScenario`, `NewGameData.HandleInitialItem`, `StartingPerk` (decompile).
- NE `README.md`, `docs/{rules,balance,melee,extending}.md`, `ExpeditionFramework/{rules,events,loot,areas,main}.json`, `sim.json`.
- EF `docs/{game,items}.md`, `src/Game/GameBridge.cs`, `src/Core/Model.cs`.
- 2611290350-melee-purpose-proposal.md | 2611270440-ne-content-expansion-a-imagine.md | 2611270430-ne-content-expansion-b-imagine.md | the NE and EF plan queue named in the header.

---

## Seeds for Further Imagination

- **Regulars below:** T3's memory grown into a customer base per area that changes who is in the rooms.
- **The trade war:** the sluice crew sells water too. A water merchant who sells in the Sump has a competitor with a pipe.
- **A hound pup, raised:** T4's top find as a store-side story.
- **The apprentice's night:** the new-player start as the tutorial night NE lacks, taught by the Mentor's contract already in the dossier.
- **What the organ trader sees** in a room with a body in it.

---

## Revision Log

- **2026-12-02:** Recorded the user's answers in Questions for the user (Q1 wide reading; Q2 unarmed with no requirement; Q4 split at T5; Q5, Q6, Q8 confirmed; Q7 later; Q3 noted against ruling 1b). T9 rewritten for Q2 (old "weapon or a way out" struck through). Q4 marked on Dimensions, T1–T5 add-on fit lines, T8, Ranking, order of work, Feeds Into (old "T4 + T5 add-on" struck through). Header links the memo. — trigger: user ruling, decisions interview 2026-12-02 (2611302101-decisions-to-review-memo.md).
