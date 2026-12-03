# Testing

[All docs](README.md)

From the `ExpeditionFramework` folder:

```powershell
dotnet run -c Release --project tools/EfSim -- run ../NightExpeditions --runs 4000
```

`ef-sim` reads this pack's `sim.json`: the kits, the careful and greedy (boss-pushing) players, and which area, kit, and
player combinations to run. It loads the pack through the real loader, fails on any missing text key, plays every row,
and verifies that each listed option gets offered, plus the packing, Gunsmith loot, and ship bay loot cases, and the
Commissary loot case (every shelf and guard-drop item rolls, each `with stolen=25`). Because a
simulated kit item has no in-game shape or price, each kit's combat knife carries the game's reported facts as props
(5 cells, reach 5, breadth 1, price 75, no other kinds or purposes) and swings the same d5 +1 as in the game. Each gun
carries the game's size facts too (a pistol-class gun 10 cells, reach 4, breadth 3; the SMG and shotgun 17, 7, 3) and
every kit a medium backpack (`bag_space` 54), so `run.hands_cells` and `run.bag_space` read what a usual kit would. Use
at least the default 2000 runs — with fewer runs, a rare option can go unoffered by chance. The simulator rolls luck at
50%; in the game it is usually 0% to 15%. The pack uses day codes and the `code_entry` keypad, so `ef-sim` must come
from an Expedition Framework that has them ([keypad lockers](rules.md#keypad-lockers)); an older one fails to load the
pack. The same goes for the `reroute` effect and `lose_found` with `percent`, which [side passages](side-passages.md)
use, and for loot entries' `with` with its `liquid` modifier and its `normalized_min_volume` and
`normalized_max_volume` range, which fill each of the Sump's bottles of water with its own amount. The pack's weights
are written for Expedition Framework's default `weight` of 10; with an older one (default 1) the entries without a
weight, such as the Sump's set pieces, come up ten times less often and every row moves. `bag_space` needs an
Expedition Framework that has `run.hands_cells` and `run.bag_space`; an older `ef-sim` rejects the key. The same goes
for area lockdowns ([Lockdowns](lockdowns.md)): the areas' `lockdowns`, the `lockdown` effect and `lockdown()` read,
and the rows' `lockdowns` and `expect.locked`. [Tight rooms](melee.md#tight-rooms) need an Expedition Framework with
room traits: the `traits` effect, the `next.` and `room.` reads (in the pack and in the bots' rules) and the rows'
`traits` pin; an older one fails to load the pack. [Nerve](rules.md#nerve) needs one with check tiers and advantage:
`adv` on the 21 checks that take the edge, `"odds": "dice"` on `night_base` and `random_never` in `sim.json`; an older
one fails to load the pack. From that Expedition Framework on, the area luck rule's rerolls are lines in the log by
default, so they are part of every digest; `--checks` prints its per-row block after the tally, and `matched.py`
stops reading the tally there. [Margins](rules.md#margins) use the same framework's `strong` / `bad` tiers and
`run.tier` on ten checks and `shoot`'s `adv` for a long gun in a tight room; `--checks` gives each check's pass,
clean (`strong%`) and badly (`bad%`) rates per row, the numbers in [Balance](balance.md#margins). The
[two-weapon buttons](melee.md#two-weapons) need an Expedition Framework with two hands: `uses.with` that never pairs an
item with itself, `bind` with `item` / `with`, `item_sound` and the `odds` info piece; an older one fails to load
the pack. The rows of buttons (`group_layout` on `night_base`) and the actions' tooltip lines (`tip`) need Expedition
Framework 1.2.0; an older `ef-sim` warns that each is an unknown key, which fails `lint --strict`.

**Loot cases (`expect.loot`)** roll tables without starting a night, so an area's `vars` never apply there:
`run.area_no` reads 0, an entry gated `run.area_no == N` never rolls and one gated `!= N` always does. The Sump's
water and food are checked by rolling `ne_sump_water` and `ne_sump_food` themselves, the generic stock through
`ne_core2`, and the gated slices by `tools/loot_worth.py --check` ([below](#loot-worth-tool-toolsloot_worthpy)).

Tier 3's two loot cases roll `ne_tier3` (every deep good, every deep kit item but the Gunsmith crates, the plain guns
and a bandage) and `ne_deep_kit` with Gunsmith Expansion (its crates).

## What `sim.json` rows check

| Rows (`runs[i]`) | Seeds | Coverage |
|---|---|---|
| `0–22` | `998–1092` | Baseline balance rows across Sump, Annex, and Foundry (empty save, reputation 0, day 0, no map cards). Feeds [Balance](balance.md). |
| `23–30` | `2001–2005`, `20006`, `2007–2008` | Save-memory carry and seeding: ledger accumulation and "again" boss lines; Kade's origin, returns, non-surrender (`rival_spared` stays 1 — a surrender would count as a second spare), and `rival_soft` (0 with a lethal knife-and-gun kit, which never puts him down softly; 1 with non-lethal `pack_baton`); weekly reputation gain budgets; and non-lethal Annex security gain vs. finisher bot. |
| `31–38` | `2009–2016` | Reputation, standing map cards, and weekly rollover using the row keys `game`, `days`, `intel`, `expect`, or `memory.expect`: Annex security/black-market cards at ±80, Sump lower-level card at 150 (no gain above 100) and -80, day 6 → week rollover, Foundry upper-level gain / revolution loss, day 14 budget reset (`rep_week == 2`, `rep_gain_upper == 0`), and same-week budget clamping at 150–200. |
| `39–41` | `2017–2019` | Pinned Sump set pieces (dry ledge, rising water, rat warren; handmade kit, careful player) via `memory.ne_sim_set_piece` set to `1`, `2`, or `3`. |
| `42–56` | `1092` careful / `1091` pushing (plain), `2020–2022`, `20023` (baton, Kade spared), `2024–2030` | Foundry twins of the remaining Annex rows (handmade/knife kits with both bots, plus twins of Annex rows seeded `2002–2016`), giving every Annex row a like-for-like Foundry counterpart for [Foundry against the Annex](balance.md#foundry-against-the-annex). |
| `57` | `2040` | [Keypad lockers](rules.md#keypad-lockers): Sump, `smg` kit, bot `coder`, `intel`, `codes.locker` pinned to `4071` for the Sump (the code is rolled per area, and `ef-sim` pins it for the row's area), `code_entry` weights right 20 / wrong 10 / cancel 10 (right, wrong-then-right, dead keypad, and backing away then trying again), and `expect` `intel.keypad ≥ 1`. Only the card's locker has a keypad. |
| `58–60` | `2031–2033` | Pinned [side passages](side-passages.md): Sump `smg`, Annex `smg-5med`, Foundry `smg-5med`, bot `delver`, `memory.ne_sim_branch` set to `1` (the passage is offered in room 1 of every night); the passage is taken on every night (tally `branched` 1.00). |
| `61–63` | `999`, `1092`, `1091` | Drugs and injectors: kits `hm-dose` / `smg-dose` (the `handmade` / `smg-5med` kits plus one or two of each dose) with bots `doser` (`careful` behind seven drug rules) and `doser_p` (`greedy` behind the same rules). Each shares its seed with a twin without drugs (`runs[3]`, `[8]`, `[18]`) for [Combat consumables](balance.md#combat-consumables). They check that every drug button is offered and pressed, that a crash follows a surge, and that the knockout save fires at most once a night (each kit carries one smelling salts, so the once-a-night guard itself is not yet put to the test). Sump and Foundry only, so `matched.py` needs no new pair. |
| `64` | `2041` | Keypad lockers in the Foundry: row `57`'s keys with kit `smg-5med` and `codes.locker` pinned to `5308` for the Foundry, so a second area's code and keypad floor are played. Appended after the Annex pairs, so `matched.py` needs no new pair. |
| `65–70` | `2042` (Sump), `2043` (Foundry) | [Plated enemies](melee.md#plated-enemies): `memory.ne_sim_foe` set to `1`, so every room fight is the area's plated enemy. Per area, on one seed: the gun kit with `shooter` (shoots them), the same kit with `careful` (swings at them), and `knife` with `careful`. Measured by tally `plated_met` and `plated_shots` for [Balance](balance.md#plated-enemies). Sump and Foundry only, so `matched.py` needs no new pair. |
| `71–73` | `3001–3003` | [The Commissary job](commissary.md), kit `smg`: `71` bot `lifter` (careful for this job), `72` bot `greedy` (pushes all five rooms); both feed [Balance](balance.md#the-commissary-job). `73` is the booking row: bot `lifter`, `days`, `game.day` 2, `memory.start` `commissary_day` 3 with `carry`, and `expect` `shown 1`. Day 2 is not shown, day 3 is shown and its run clears the booking, day 4 is not shown, so the area shows exactly once: "that night only" and the guarded clear in one row. Not Annex rows, so `matched.py` needs no new pair. |
| `74–81` | `999`, `1092`, `1091`, `3001`, `3002` | [Carried load](balance.md#carried-load): kits `light` (handmade, satchel 18: −1), `heavy` (shotgun, large backpack 72: +1), `laden` (shotgun, modular backpack with two pouches 102: +2) and `smg-large` (smg, 72: +1), each on its twin's seed (74↔3, 75↔42, 76↔44, 77↔9, 78–79↔19, 80↔71, 81↔72), so only the load differs. Tally `load_cost` shows each row's cost. Sump, Foundry and Commissary only, so `matched.py` needs no new pair. |
| `82–98` | `999`, `998`, `1092` | [Trade kits](balance.md#trade-kits) and [trade tools](rules.md#trade-tools): kits `water`, `ranch`, `chem`, `fence`, `farm` in the Sump with `careful` (`82–86`, seed 999) and `greedy` (`87–91`, 998), and in the Foundry with `careful` (`92–96`, 1092); then `chem-dust` (the `chem` kit plus two `dream_dust`) in the Sump (`97`, 999) and the Foundry (`98`, 1092), both `careful`. Each shares its seed with a knife twin (`runs[10]`, `[20]`, `[43]`) and a handmade twin (`[3]`, `[13]`, `[42]`). No `game` pins: rows that pin `game.start.*` are added after these. Sump and Foundry only, so `matched.py` needs no new pair. |
| `99–111` | `999`, `998`, `1092` | [The trade eye](balance.md#the-trade-eye) and [trades](rules.md#trades): twins of the trade kit rows with the trade's start pinned (`"game": { "start.water_merchant": 1 }`, `start.rancher`, `start.chemist`), each on its base row's kit, area, bot and seed: `99–101` (bases `82–84`, Sump careful), `102–104` (`87–89`, Sump greedy), `105–107` (`92–94`, Foundry careful), `108` and `109` (`chem-dust`, bases `97` and `98`). `110`: kit `chem-guide` (`chem-dust` plus `chemistry_guide`), Sump careful 999, no `game`: the book alone makes the chemist, so it plays as `108` exactly. `111`: `ranch` Sump careful 999 with `"game": { "save.networkUpgrade.RETIRED_RANCHER": 1 }`: the upgrade alone makes the rancher, so it plays as `100` exactly. Tally `eye_reads` is above 0 in each and 0 in rows `0–98`; `doses_given` is above 0 only in `108–110`, the rows that carry dream dust. |
| `112–120` | `5101–5108` | [Lockdowns](lockdowns.md): `112–114` Annex `smg-5med` careful, 300 nights in a row (`days`, `memory.carry`) at security 80, 0 and -80, `expect.locked` min 50 / 90 / 110 (the inquiry's length follows standing); `115` Annex with `news:stationWideBlackout` pinned and `intel`: locked every night (200), no room, boss or keypad card; `116` Commissary booking row (row `73`'s keys) with a stored inquiry on its first 2 nights: shown once, locked 2, the booked night lapses; `117` / `118` Foundry `smg-5med` careful `intel` on one seed, with and without a stored Annex inquiry: the cordon card shows (`intel.word_cordon` ≥ 1) and not; `119` Foundry at black market 80 with the inquiry: no cordon card, the black-market card instead; `120` Sump `handmade` at lower level 80 with the inquiry: the cordon and the stranger's card together. `112–115` are in `matched.py`'s `EXCLUDED`. Tally `inquiry` is 0.00 on every Sump and Foundry row. |
| `121–130` | `999`, `1092` | [The trade eye](balance.md#the-trade-eye), the other six trades: twins with the trade's start pinned, each on its base row's kit, area, bot and seed. `121–123` knife Sump careful (base `10`) with `start.aquafarmer`, `start.apprentice`, `start.rock_bottom`; `124` / `125` the `farm` kit, Sump and Foundry careful (bases `86`, `96`), `start.hydroponic_farmer`; `126` / `127` the `fence` kit, Sump and Foundry careful (bases `85`, `95`), `start.fence`; `128` handmade Sump careful (base `3`) and `129` `smg-5med` Foundry careful (base `8`), `start.gunsmith`: the gunsmith's line draws nothing, so each plays as its base row exactly. `130`: knife Sump careful 999 with `"game": { "save.networkUpgrade.AQUACULTURE": 1 }`: the upgrade alone makes the aquafarmer, so it plays as `121` exactly. Tally `eye_reads` is above 0 in each and 0 in every row before `99`. |
| `131–142` | `999`, `1030`, `1092`, `3101` | [Dealing](rules.md#dealing), bot `trader`: `131–135` the Sump (999): `water` as the water merchant, `chem-dust` with no trade and as the chemist, `ranch-meat` (the `ranch` kit plus 2 fat meat and 2 meat scraps) as the rancher, `fence` as the fence; `136–138` Annex Nine (1030) and `139–141` the Foundry (1092): `water`, `chem-dust` and `fence` with their starts pinned. Each Sump and Foundry row shares kit, area and seed with a `careful` row (`99`, `97`, `108`, `100` for `ranch`, `126`; `105`, `109`, `127`), the same player without the two new rules. `142`: the water merchant in the Sump on seed 3101 with `memory.carry`, the only row where regulars, orders and sales at the night round's camp can happen (they start the night after a sale), with `memory.expect` `ne_regulars_sump` ≥ 1. Deal and the camp open the buyers' counter: ef-sim sells every unit it takes, dearest first, within the purse, priced at `bridge.trade.value_stat` (`stock_price`) times the line's percent. Tallies `deals`, `deal_units`, `deal_credits`, `buyouts`, `round_sales` and `orders_filled`; `round_sales` and `orders_filled` are 0 in `131–141`, the proof that a sale eases nothing on its own night. `136–138` are in `matched.py`'s `EXCLUDED`. |
| `143` | `1030` | [Dealing](rules.md#dealing): the Annex fence reference, `fence` kit, bot `careful`, fence start pinned: the no-dealing twin of `138` (the Sump's and the Foundry's are `126` and `127`), the row the Annex Buy them out row is judged by in [Balance](balance.md#trade-nights-dealing). In `matched.py`'s `EXCLUDED`. |
| `144–146` | `999`, `1030`, `1092` | [Trade tools](rules.md#trade-tools): the black lamp. Kit `fence-lamp` (`fence` plus the fence start's two `black_lamp`), bot `trader`, fence start pinned, in the Sump, Annex Nine and the Foundry: the lamp beside the fence trader rows `135`, `138` and `141`. Tally `lamp_calls` (nights the lamp called sellers); `expect.offered` includes `lamp` and `lamp_browse`. `145` is in `matched.py`'s `EXCLUDED`. |
| `147–155` | `2044–2052` | [Tight rooms](balance.md#tight-rooms): `147–153` pin `"traits": { "tight": 1 }`, so every room the pack decides is tight (the boss room never is): `147` Sump `smg`, `148` Sump `handmade`, `149` Sump `knife`, `150` Foundry `smg-5med`, `151` Foundry `knife`, all `careful`; `152` / `153` are `147` / `150` with `memory.ne_sim_foe` too (every room fight plated, to read how plated and tight stack against rows `66` and `69`). `154`: Foundry, kit `smg-noblade` (`smg-5med` without its knife), bot `wary` (`careful` plus one rule: head home on a heard tight room ahead with a long gun, no blade and a scratch), no pin: the warning read and acted on. `155`: Commissary `smg` `lifter`, tight pinned (both stock aisles). Tallies `tight_fights`, `tight_swings` and `heard_ahead`. Sump, Foundry and Commissary only, so `matched.py` needs no new pair. |
| `156–161` | `999`, `1030`, `1092`, `1029`, `1091` | [Nerve](balance.md#nerve): twins of rows `3`, `6`, `8` with bot `steadier` (`156` Sump `handmade`, `157` Annex `smg-5med`, `158` Foundry `smg-5med`) and of rows `16`, `18` with `steadier_p` (`159` Annex, `160` Foundry, `smg-5med`), on their twin's seed; `161`: Foundry, kit `smg-smokes` (`smg-5med` plus 2 `packet_red_cigarette`), `steadier`, seed `1092`. Tallies `steadies`, `steadied_used`, `calms`. The Annex rows `157` and `159` are in `matched.py`'s `EXCLUDED` and read in its steadier gap block. |
| `162` | `2043` | [Margins](balance.md#margins): Foundry, kit `smg-5med`, bot `shooter` (no tight-room blade rule, so it keeps shooting), tight pinned: the long gun's two dice, keep the worse, measured on the `--checks` `shoot` line. Foundry only, so `matched.py` needs no new pair. |
| `163–166` | `1092`, `999` | [Cover and guard](balance.md#cover-and-guard): twins of row `8` (Foundry `smg-5med` careful, 1092) with bot `careful_oldcover` (`163`) and `careful_noguard` (`164`), and of row `10` (Sump `knife` careful, 999) with the same two (`165`, `166`). `careful_oldcover` takes cover against heavy blows and aimed shots, as every named player did before guard, and never guards; `careful_noguard` takes cover against aimed shots only and never guards. With the final `careful` (rows `8`, `10`) they split the cover change from the guard. Tally `guards` and `blocks` are 0 in all four. Sump and Foundry only, so `matched.py` needs no new pair. |
| `167–174` | `999`, `998`, `1092` | [Dual attack](balance.md#dual-attack): kits `dual-hm` (`handmade` with its combat knife swapped for a second `gun`: two pistols) and `dual-knife` (`knife` plus a second `combat_knife`), each with `careful` in the Sump (`167`, `170`; 999) and the Foundry (`169`, `172`; 1092) and with `greedy` in the Sump (`168`, `171`; 998), on the seed of its one-weapon twin (`3`, `13`, `42`; `10`, `20`, `43`). `173` / `174`: `handmade` with bot `careful_nodual` in the Sump (999) and the Foundry (1092), which reproduce rows `3` and `42`. Tallies `duals` and `dual_seconds`. Sump and Foundry only, so `matched.py` needs no new pair. |
| `175–188` | `999`, `1030`, `1092`, `6101–6105` | [The paper](news.md): one story pinned (`"game": { "news:ID": 1 }`) on a base row's kit, area, bot and seed: `175` water, `177` hunger, `178` medicine, `183` blackout in the Sump (base `3`); `176` the water merchant (`water` kit, bot `trader`, base `131`) with water news, where `expect.offered`'s `give_water` is met; `179` medicine and `180` evidence in Annex Nine (base `6`); `181` builders and `182` power in the Foundry (base `8`). `184–187`: 200 `intel` nights each with `expect`: the Sump's card with water news (`184`), the Annex's with the evidence story (`185`), the city card in the Foundry with builders (`186`), and the city card in a Sump blackout with no keypad card (`187`). `188`: 300 Sump nights in a row (`days`, `memory.carry`) whose `memory.expect` holds each Sump boss's first-kill flag at 1. Tallies `news_story` (the night's story filed, 1 to 6, 0 for none) and `watch_pulled`. `179`, `180` and `185` are in `matched.py`'s `EXCLUDED`. |

### Special row notes

- **`pack_baton` (rows `28–30` and twins `49–51`):** A fictional melee item tagged `non_lethal` (not `stun`) standing in
  for another pack's weapon (6 cells, reach 5, breadth 2, price 300 → d6 +2). Rows `28` and `49` (`careful`, Kade met
  and spared) run 4000 nights rather than 2000: their `rival_beaten` ≥ 1 and `rival_soft` 1 checks need a rare soft win
  over Kade, which a 2000-run window can miss by luck. Both rows keep the same `runs`, so `matched.py` still pairs them.
- **`coder` (rows `57` and `64`):** A copy of `careful` with one rule more, `keypad` on any event, placed before `careful`'s
  `spare`/`search` rule. The other named bots never press `keypad`, and nights without intel have no keypad, so no other
  row meets it except the `random` bot on intel rows. Copied rules that never fire in these two rows print
  `WARN sim.json: bots.coder[i] never picked an option`; only `bots.coder[14]` (the `keypad` rule) has to fire.
- **`delver` (rows `58–60`):** A copy of `greedy` with three rules more: `side_passage`, placed before `greedy`'s plain
  `search` rule, so it takes any side passage offered; and before `greedy`'s first event rule the trappers' price,
  paid (`toll_pay`, else `toll_hand`) at half health or less and refused (`toll_fight`) otherwise. The other named bots
  never press `side_passage`, so the baseline rows only see offers go up (tally `branch_offered`) and stay a
  like-for-like balance table; the `random` bot takes one now and then. Copied rules that never fire in these three rows
  print `WARN sim.json: bots.delver[i] never picked an option`; only `bots.delver[14]` and `[15]` (the toll rules) and
  `bots.delver[25]` (the `side_passage` rule) have to fire.
- **Plated enemies and the named bots:** Every named bot but `shooter` and `lifter` has one rule just before its shoot rule: in a
  fight whose focused enemy has `plating`, `melee` (else `gun_butt`). They play as someone who reads the "shot-proof"
  mark and closes in; the rule picks what their shoot rule would for a knife or baton kit, which has no gun.
- **`shooter` (rows `65` and `68`):** A copy of `careful` without that rule: it shoots plated enemies like any other,
  for the gun-against-blade comparison in [Balance](balance.md#plated-enemies). Its rules that never fire in these
  two rows print `WARN sim.json: bots.shooter[i] never picked an option`.
- **Plated pin (`memory.ne_sim_foe`):** Exists for `ef-sim` only; in play it is always 0. At `1` every room fight
  (`muster_room`: the room roll's fight and ambush, and a blown door's hot room) is the area's plated enemy; fights
  from events and side passages still come from the pool, and the boss is the night's boss. `run_end` resets it to 0
  after each night.
- **`lifter` (rows `71` and `73`):** Careful for the Commissary job: heal or run at half health in a fight, otherwise
  shoot the weakest; `commissary_hide` when a guard comes (`commissary_watch`, from room 2); `bribe`, else `sneak`, else `ambush` in
  a standoff; both searches in every room; `head_home` after the third room, once seen (`run.commissary_seen`), or at
  half health. `careful` was not reused: it has no rule for the watch event's choices. `expect.offered` lists both
  watch choices, `commissary_hide` and `commissary_bolt`, so a guard walk-past that stops offering either fails the run.
  It has no plated-enemy rule: the Commissary has no plated enemy.
- **Side passage pin (`memory.ne_sim_branch`):** A test pin; in ordinary play it is always 0. At `1` the first room of
  the night offers the side passage (`enter_floor`); `run_end` resets it to 0 after each night. `ef-sim` seeds it in
  rows `58–60`, and in the game a DevTools build's debug panel button sets it for the next night (see
  [In-game tools](#in-game-tools)).
- **Trade kits (rows `82–98`):** Each kit is the knife row's 3 bandages and medium backpack (54) plus a start's weapon
  and trade tools, so it differs from its twin only by those. The kitchen knife carries Expedition Framework's own
  sample facts (5 cells, reach 5, breadth 1, d5 +0). The rancher's `kitchen_cleaver` has no game facts in any data:
  the `ranch` kit pins `sides` 6 and `bonus` 0 (the framework's documented d6 +0) and estimates 6 cells, reach 5,
  breadth 2 (the load stays 0 either way). The `fence` kit's `heavy_handmade_pistol` uses the game's numbers for that
  gun (firepower 30, reliability 34, recoil 30, ergonomics 40, accuracy 40) at Good, where the start's is Fair, which
  `ef-sim` does not model; its 2 `heavy_pistol_ammo` are 2 rounds. No Annex rows: each would need a `matched.py` pair,
  and a new pair moves the gate's mean. Only `careful` and `greedy` know the new choice ids (`decoy` in the standoff
  rule beside `smoke_slip`; `med_card`, `eng_card`, `seeds`, `test_water` in the event pick list); the other bots
  never press them. Those two bots pick `clean` before `test_water`, and the `water`, `chem`, `chem-dust` and `farm`
  kits carry water, so the bots rarely spend a test strip or read the water with a scanner at the tainted room: with
  the water taken out of the `water` kit, its Sump careful row barely moves (15.7% against 15.6% cleared). The order is
  left as it is, so a carried bottle is still washed with first.
- **Trade eye twins (rows `99–111`, `121–130`):** The eight bots' shared standoff rule is `["feed", "dose", "smokes"]`: `dose`
  is offered only to a chemist facing someone in withdrawal, so the rule picks as before in every row without a
  trade, and `expect.offered` lists `dose` so a run where no chemist ever offers one fails. Every trade edge sits behind
  a `val.trade_X` that reads 0 without a pin, and its dice are drawn only when it is 1 (the fence's locker owner
  draws its die for everyone, as before, and only the bar moves), so every row without a trade pin keeps its table
  line and digest byte for byte. A twin follows its base row's runs until the first edge changes a draw;
  after that its runs are on other dice, so a twin and its base differ by about a point from that alone.
- **`trader` (rows `131–142`, `144–146`):** A copy of `careful` with three rules more: `deal`, else `buy_out`, in a
  standoff, right after `careful`'s standoff reload rule (`bots.trader[10]`); `sell`, else `lamp_browse`, in an event,
  right before `careful`'s first event rule (`bots.trader[15]`); and `lamp` right before `careful`'s `search`
  (`bots.trader[25]`). No other bot knows the five ids, so every other row sees Deal offered (a trade kit
  or a doser kit carrying stock) and never pressed, and no other row writes regulars. Copied rules that never fire in
  these rows print `WARN sim.json: bots.trader[i] never picked an option`; only `bots.trader[10]` and `[15]` have to
  fire. `expect.offered` lists `deal`, `buy_out` and `sell`.
- **`steadier` and `steadier_p` (rows `156–161`):** four rules, then every rule of `careful` (`steadier`) or `greedy`
  (`steadier_p`): *Have a smoke* in any quiet room (`calm`), then `steady` at half health or less in any scene, fights
  included, or in a standoff with 3 shots or fewer left, or in an event once a smoke has made it 2 Nerve. So the bot
  keeps the night's point for the way out and spends a second point on an entry; a hurt bot whose next eligible roll is a
  search spends it there, and `--checks` shows how often. `steadier_p[0]` and `[3]` never fire (its rows carry no
  smokes); the other never-picked warnings are copied rules `careful` and `greedy` leave unpicked too. **Identity
  guards:** no other bot names `steady` or `calm`; every `first_except` list (the event rule of `careful`, `shooter`,
  `coder`, `greedy`, `delver`, `finisher`, `doser`, `doser_p`, `trader` and `wary`, and `lifter`'s last rule) lists
  both, so "the first option not listed" stays what it was; and `"random_never": ["steady", "calm"]` keeps the `random`
  bot off them before it draws. With those, rows `0–155` keep their table lines and digests byte for byte.
  `expect.offered` lists `steady` and `calm`.
- **Cover and guard:** every named bot with a cover rule (`careful`, `shooter`, `coder`, `greedy`, `delver`,
  `finisher`, `doser`, `doser_p`, `trader`, `wary`, `steadier`, `steadier_p`) takes cover only against an aimed shot
  (`val.intent_ends.aimed_shot`), on its coin flip as before; cover no longer helps against a blow from someone close.
  Right after that rule, every one of them but `shooter` (the gun-only control) has
  `{ "when": "val.scene.combat && val.intent_ends.heavy > 0 && player.guarding == 0 && val.coin", "pick": ["guard"] }`:
  *Guard* against a telegraphed heavy blow, on the same coin. `wary`'s guard rule never fires (its row's kit has no
  blade), so it prints `WARN sim.json: bots.wary[6] never picked an option`. `careful_oldcover` and `careful_noguard`
  (rows `163–166`) are `careful` without the guard rule, with the old cover rule (heavy blows and aimed shots) and the
  new one; their copied rules that never fire in those rows print the same warning. `expect.offered` lists `guard`.
- **Dual attack:** every named bot presses a two-weapon button first whenever one is offered: its combat rule is
  `["dual_shoot", "dual_mixed", "shoot", "reload", "dual_swing", "melee", "gun_butt", "flee"]` (`lifter`'s
  `["dual_shoot", "dual_mixed", "shoot", "reload", "dual_swing", "melee"]`), its plated rule
  `["dual_swing", "melee", "gun_butt"]` (a mixed press would spend a round on plating) and its tight-room rule
  `["dual_swing", "melee"]`. A kit pairs only two short guns, two blades, or a blade and a short gun in hand; the SMG
  and shotgun kits (reach 7) and the one-weapon kits never do. So a weapon rule like this one can move only the rows of
  kits `handmade`, `random1`, `random2`, `hm-dose` and `light`, the `random` bot's rows (it presses whatever is
  offered) and rows `167–172`: 31 of rows `0–166`. The other 136 keep their table lines and digests byte for byte.
  `careful_nodual` (rows `173–174`) is `careful` without the dual ids, the floor beside the eager policy; it plays
  rows `3` and `42` exactly. `expect.offered` lists `dual_shoot`, `dual_swing` and `dual_mixed`.
- **The night round's camp on the forecast (`intel` rows):** the camp is in the Sump, Annex and Foundry event pools,
  and the forecast's rooms card picks from that pool by position, whatever its `when`, so an `intel` row can draw the
  camp as a card. With no sale behind them those rows have no regulars, and the camp is met closed (it buys nothing).
  Adding it moved every `intel` row (`31–34`, `52–53`, `57`, `64`, `117–120`; `115` drew the same) and the matched gate
  (+3.27 → +3.20 pp); they were re-measured, see [Balance](balance.md#trade-nights-dealing).
- **Stranger standing reads:** Checked manually on a scratch copy with a bot that acts only in the stranger's scene
  (given its own scene name) at lower-level standing 80, -80, and 0.
- **Set-piece pin (`memory.ne_sim_set_piece`):** Exists for `ef-sim` only; in play it is always 0. `run_end` resets it
  to 0 after each night so a pin never outlives its run.
- **Foundry twin `expect` blocks:** Six twins (`runs[46]`, `[47]`, `[49]`, `[51]`, `[52]`, `[56]`) keep their Annex
  row's `expect` unchanged; the other five (`runs[48]`, `[50]`, `[53]`, `[54]`, `[55]`) omit `expect` because their
  Annex assertions test Annex-specific turf (`rep_last_area`, `word_security`, etc.).
- **Tally counters (`--tally`):** Appends a per-row mean table for forty-two `run.*` variables: `fights` (every fight
  entered, boss included; skipped standoffs excluded), `kills`, `found_items`, `credits_found`, `bays_found` (see
  [Ship bays](rules.md#ship-bays)), five for [side passages](side-passages.md): `branched` (a passage was taken),
  `branch_offered` (at least one offer went up that night; its mean over the baseline gun-kit rows is the share of
  nights with an offer), `branch_new_boss` (the passage ended at a side-passage boss), `branch_trap` (a trappers' lure
  was taken and its leader cast) and `branch_paid` (the trappers were paid); rows `58–60` measure the last three (see
  [Balance](balance.md)), and three for [drugs and injectors](consumables.md): `surges` (white stims injected),
  `crashes` (crashes that followed), and `ko_saves` (knockouts the smelling salts turned into 1 health), measured by
  rows `61–63`, two for [plated enemies](melee.md#plated-enemies), `plated_met` and `plated_shots`, measured by rows
  `65–70`, two for the [Commissary job](commissary.md): `commissary_spotted` (1 when a night was seen: a fight,
  caught going home, or found by a guard or the alarm; the area's `run_end` sets it and books the cost from it) and
  `commissary_fought` (1 when that night had a fight, which books the higher cost), measured by rows `71–73`, and
  `load_cost` (the load's cost as the night starts; 0 on every row before 74), and two for [trades](rules.md#trades):
  `eye_reads` (trade eye lines shown) and `doses_given` (doses handed to someone in withdrawal), measured by rows
  `99–111` and `121–130`, and `inquiry` (1 when a night started a [Precinct inquiry](lockdowns.md); the Annex's and the
  Commissary's `run_end` set it), measured by the baseline Annex and Commissary rows and `112–114`, and seven for
[dealing](rules.md#dealing): `deals` (Deals that stood), `deal_units` (units the buyers' counter took at those Deals
and at the camp), `deal_credits` (credits they and the camp paid, order bonuses included), `buyouts`, `round_sales`
(counters that sold at the night round's camp), `orders_filled` and `lamp_calls` (nights the black lamp called
sellers), measured by rows `131–146`; the deal counters are also read by `run_end` (regulars), and three for
[tight rooms](melee.md#tight-rooms): `tight_fights` (fights in a tight room), `tight_swings` (melee swings there) and
`heard_ahead` (warnings of a tight room ahead in the log), measured by rows `147–155`, and three for
[Nerve](rules.md#nerve): `steadies` (times *Steel yourself* was pressed), `steadied_used` (rolls the status was
spent on) and `calms` (smokes had for Nerve), measured by rows `156–161`, and two for [cover and guard](melee.md#guard):
`guards` (times *Guard* was pressed) and `blocks` (blows a guard turned), 0 in every row whose kit has no blade or
whose bot has no guard rule (`shooter`, `lifter`, rows `163–166`), and two for the [dual attack](melee.md#two-weapons):
`duals` (two-weapon presses) and `dual_seconds` (second rolls that found someone), 0 in every row whose kit can't
pair two weapons and in rows `173–174`, and two for [the paper](news.md): `news_story` (the night's story
filed, 1 to 6 in the order of [The paper](news.md#the-nights-story), 0 for none; its mean is not a rate) and
`watch_pulled` (nights the Foundry's watch post stood empty, above 0 only in rows `117` and `119`), and two for
[deeper finds](rules.md#what-searches-find): `finds_rolled` (finds that could go a table up) and `deeper_found` (finds
that did), 0 in the Foundry and Commissary rows (the top table; shelves of their own) and read in
[Balance](balance.md#loot-ladder). The drug counters,
  `inquiry`, `news_story`, `watch_pulled`, `finds_rolled` and `deeper_found` are written only for the tally; nothing in play reads them. A counter that stays 0
  in every run prints `WARN tally: run.<name> was 0 in every run`. `--digest` ignores run variables, so adding a tally
  counter never alters digests.

## Matched Annex vs. Foundry check (`tools/matched.py`)

Every Annex row is paired with one Foundry row whose config differs only in `area`, `seed`, and `expect` blocks. The 20
pairs (`runs[Annex]` / `runs[Foundry]`): `1/2`, `5/42`, `6/8`, `7/9`, `11/43`, `15/44`, `16/18`, `17/19`, `21/45`,
`24/46`, `25/47`, `27/48`, `28/49`, `29/50`, `30/51`, `31/52`, `32/53`, `35/54`, `37/55`, `38/56`. Twelve Annex rows are
in `EXCLUDED` instead: `59`, the pinned side passage night, a coverage row with no balance meaning; `112–115`, the
[lockdown](lockdowns.md) rows (the inquiry's length by standing, the blackout), which carry their own checks; and
`136–138`, `143` and `145`, the Annex [dealing](rules.md#dealing) rows, the fence reference and the Annex black lamp
row, read in
[Balance](balance.md#trade-nights-dealing) rather than in the gate; and `157` and `159`, the Annex [Nerve](balance.md#nerve)
rows, read in the steadier gap block.

From the `ExpeditionFramework` folder (in PowerShell, pipe to `Set-Content -Encoding utf8` rather than using `>` —
Windows PowerShell 5.1 writes UTF-16LE for `>`, which `matched.py`'s UTF-8 reader will reject):

```powershell
dotnet run -c Release --project tools/EfSim -- run ../NightExpeditions --runs 4000 --digest --tally | Set-Content -Encoding utf8 run.txt
python ../NightExpeditions/tools/matched.py ../NightExpeditions/sim.json run.txt
```

Optional regression arguments:

```powershell
python ../NightExpeditions/tools/matched.py <sim.json> <run.txt> [<ref_table> [<ref_digest>]]
```

- **Reference checks:** When `ref_table` (and optionally `ref_digest`) is supplied, `matched.py` also verifies that the
  first `len(ref)` table rows and digest lines are byte-identical to the reference.
- **Exit codes:** `0` = KO gap gate met (`>= +3.0 pp`) and any reference files identical; `1` = matched Foundry-over-Annex
  KO gap under `3.0 pp` or a reference line differs; `2` = structural error (missing `--tally`, unpaired Annex row,
  config mismatch beyond `area`/`seed`/`expect`, or invalid arguments).
- **Trade eye twins:** after the gate line, `trade eye twins (information)` prints each `EYE_TWINS` pair (base row,
  twin row; see rows `99–111` and `121–130`) with both rows' cleared and KO and the twin's difference. Information only: it never
  changes the exit code.
- **Steadier gap:** `steadier gap (information)` prints each `INFO_PAIRS` pair (`157/158` `steadier`, `159/160`
  `steadier_p`) as the gate pairs are, and their mean: the Foundry-over-Annex gap when the player uses Nerve. Information
  only: the gate is defined on the rows that never steady.
- **Positional coupling:** `PAIRS`, `EXCLUDED`, `FIRST_NEW = 42`, `EYE_TWINS` and `INFO_PAIRS` in `tools/matched.py` index `sim.json` rows by
  position; adding or reordering rows in `sim.json` requires updating them. `tools/` is never installed into `Mods/NightExpeditions`.

## Loot worth tool (`tools/loot_worth.py`)

`ef-sim` knows no item's value, and a found item goes to the ground pile, never to a bot, so a loot change moves the
sim's rows only through the dice. `tools/loot_worth.py` measures loot instead, exactly (no sampling): it expands each
tier table into leaf probabilities and prices them at the game's base unit values (`VALUES`, read from the game's item
factories) and the mean of each of the game's own loot tables it names (`TABLE_MEANS`, from its `LootTable` assets).
It prices an ordinary night: news entries (`val.news_*`) read false and mods absent. From the `NightExpeditions`
folder:

```powershell
python tools/loot_worth.py ExpeditionFramework
python tools/loot_worth.py ExpeditionFramework --run run.txt --sim sim.json
python tools/loot_worth.py ExpeditionFramework --check
```

- **`worth`:** the mean value of one find from a table at an area (`ne_tier0` in the Sump, `ne_tier1` in the Sump and
  the Annex, `ne_tier2` in the Annex and the Foundry, `ne_arms`, then each core).
- **`share`:** how much of a table's draw goes through `ne_supplies`, `ne_arms`, keycards, the Sump's water and food
  and the nested core of the tier below.
- **`night`:** a cleared night's items: 6 room finds rolling deeper at the floor average of `val.deeper`, 3 boss finds
  a table up, and the jackpot's mean (75%).
- **`careful`** (with `--run` and `--sim`, a `--digest --tally` run): each area's careful SMG row (`4`, `6`, `8`), its
  credits beside the jackpot, and the cleared night's total. The numbers are in [Balance](balance.md#loot-ladder).
- **`--check`:** no core (`ne_coreN`) holds an entry gated on `run.area_no` or reaches the Sump's water and food, and no
  area's slice reaches another area's finds; prints `check slices: ok`.
- **Exit codes:** `0` = ok; `1` = a `--check` violation; `2` = a table, condition or item the tool cannot price (a new
  item needs its value in `VALUES`).
- **Tier 3:** `worth ne_tier3 area=6` (and `ne_core3`) prices the table above the Foundry's; `--check` covers it too.

## Customer rumor key check (`tools/rumour_keys.py`)

From the `NightExpeditions` folder:

```powershell
python tools/rumour_keys.py
```

Verifies that every `told` intel card has its rumor line in `en.csv`, `zh.csv`, and `ja.csv`, that each moment has all
five lead-ins, and that `ZohFramework/main.zoh`, `tools/rumour_keys.py`, and `src/SelfTest.cs` agree on the lead-in
count (lint cannot check dynamically assembled keys). Its second output line reports the active `at` map read from the
story header (for example, `done_after_deal 30%, dismiss_after_deal 30%`).

It also checks the header's `customers`: it must be there, a `night_expeditions:<name>` it includes must be in
`ZohFramework/customer_lists.txt`, and no tourist (`cluelessTouristBuyer`, `touristJunkSouvenirBuyer`,
`touristWeaponSouvenirBuyer`) may be left in. As in Zoh Framework, a bare name in `include` or `except` is a list of
that file when it has one and a customer id otherwise (reported as `<id> (customer id)`); another mod's list cannot be
read here, so in `include` it counts as holding the tourists and in `except` as removing none. The third output line
reports who passes rumors on (for example,
`locals (base regular, removes cluelessTouristBuyer, touristJunkSouvenirBuyer, touristWeaponSouvenirBuyer)`).

When adding or removing a lead-in, update its lines in all three `Localization/*.csv` files and keep all three of these
places in sync so `rumour_keys.py` passes:

1. `/rand 1, 6;` in all three `@smalltalk_*` entries of `ZohFramework/main.zoh` (`/rand` is exclusive of its upper
   bound, so `N` lead-ins requires `/rand 1, N + 1;`)
2. `LEAD_INS_PER_MOMENT` in `tools/rumour_keys.py`
3. `LeadIns` in `src/SelfTest.cs`

## Zoh Framework member check (`tools/zoh_members.py`)

From the `NightExpeditions` folder, with Zoh Framework's source beside it (or its folder as the argument):

```powershell
python tools/zoh_members.py [../ZohFramework]
```

`src/ZohStory.cs` reaches Zoh Framework by reflection only, so a renamed member or a changed parameter list in Zoh
Framework still builds and fails only when the in-game self-test runs (for example, `simulated days:
TargetParameterCountException`). The check reads `ZohStory.cs` and Zoh Framework's `src/` as text and verifies that
every type it names exists, that each `GetField`/`GetProperty`/`GetMethod` names a member of that kind (one method, not
overloads), and that each `Invoke` passes as many arguments as the method has parameters, optional ones included
(`MethodInfo.Invoke` fills none in). A `DynamicInvoke` of the delegate a method returns is checked against its
`Func`/`Action` type. Argument types are not compared. `StoryRegistry.SmallTalkCustomers` missing (a Zoh Framework
without customer lists) is printed as a note, since the self-test skips that check there. Exit `1` lists the problems;
`2` means the folder has no `src/`. Run it against the Zoh Framework the self-test build will meet in the game.

## In-game tools

In the game, the debug panel's Modding category (`F9 > Modding`) exposes a test kit, area unlocks, a side passage
pin and a Commissary job switch when Expedition Framework is built with `-p:DevTools=true`. For `-p:SelfTests=true` in-game rumor checks, see
[In-game self-tests](self-tests.md).

- **`Expeditions: give test kit (night_expeditions)`:** The `debug_kit` items in `main.json`.
- **`Expeditions: offer a side passage in the next night's first room (night_expeditions)`:** The `debug_memory` entry in
  `main.json`. Sets `memory.ne_sim_branch` to 1 in the loaded save and writes `Debug memory: set memory.ne_sim_branch
  of night_expeditions to 1 (was 0)` to `Player.log` and the screen. Run a night in the Sump, the Annex or the
  Foundry: the first room past the entrance offers the side passage (a found one, so it can be a trappers' lure).
  That night's `run_end` sets it back to 0, so press it again before each night you want one. With no save loaded
  the line says nothing was written.
- **`Expeditions: put the Commissary job on the night map (night_expeditions)`:** The second `debug_memory` entry in
  `main.json`. Sets `memory.ne_commissary_test` to 1, which puts [the Commissary job](commissary.md) on the night map
  whatever the day; the job's `run_start` sets it back to 0, so each press gives one job. In play it is always 0. (A
  flag rather than the booking itself: a button sets a fixed number, and `memory.commissary_day` needs the day it is
  pressed on.)
