# Extending and patching Night Expeditions

[All docs](README.md)

Another mod can add to these nights or change them without editing Night Expeditions. Ship your own
`ExpeditionFramework/main.json` — which makes your mod a pack — and reach into Night Expeditions through Expedition
Framework. This page shows the entry points and Night Expeditions' IDs. Expedition Framework's Packs documentation is
the full reference for the schema used here.

Night Expeditions' pack ID is `night_expeditions`. From another pack, qualify Night Expeditions definitions with it,
for example `night_expeditions:ne_enemy_looter`.

## Which way in

| You want to | Use |
|---|---|
| Give an item from your mod its melee numbers or make it non-lethal | `item_stats` in your own pack |
| Add your items to Night Expeditions' loot | A `patch` that adds to a loot table |
| Add an enemy, a fight, or a room event to the Sump, Annex, or Foundry | Define it in your pack, then `patch` the area's pools |
| Retune a number, an enemy, or a check | A `patch` with `set` or `replace` |
| Take something out | A `patch` with `remove` |
| Add a fourth destination that plays like these | An area that extends Night Expeditions' `night_area` template |
| Add a place of your own with its own rooms, fought NE's way | Your own area on the `night_base` template. [Below](#an-area-of-your-own) |

## A pack beside Night Expeditions

```text
MyMod/
  manifest.xml
  MyMod.dll
  ExpeditionFramework/
    main.json
  Localization/
    en.csv
```

The game lists a mod only if it ships a DLL with an `IMod` class, so a data-only pack still needs one; Night
Expeditions' own `src/ModEntry.cs` is that and little else. Your mod does not have to list Night Expeditions or the
framework as a prerequisite: a patch targeting a pack that isn't installed is skipped. To keep Night Expeditions-only
definitions out of the way when Night Expeditions is absent, put them in a conditional include:

```json
{
  "include": [
    { "file": "with_night_expeditions.json", "requires": ["night_expeditions"] }
  ]
}
```

Mod-list order does not matter for reaching Night Expeditions, because every pack is read before any is compiled. Order
matters only when two mods patch the same target (the later one wins).

## Items: no patch needed

`item_stats` from every pack merge per item, so a mod describes its own items in its own data:

```json
"item_stats": {
  "my_taser":  { "tags": ["non_lethal"] },
  "my_maul":   { "sides": 10, "bonus": -1 },
  "my_hammer": { "sides_adj": 2 }
}
```

- A melee weapon from any mod automatically receives a damage die and hit bonus from its size, reach, price, and other
  uses. `sides` (with `bonus`) replaces those numbers, and `sides_adj` / `bonus_adj` add to them. See Expedition
  Framework's Items documentation (Melee numbers).
- The `non_lethal` tag makes a gun, round, or melee weapon knock people out; add `soft_shells` for a `non_lethal` gun
  that loads any round of its caliber and fires it soft. See [Non-lethal takedowns](non-lethal.md).
- `burst_fire` and `auto_fire` choose a suppressed gun's sound (a silenced burst or silenced full-auto instead of a
  single silenced shot). Unsuppressed, a gun plays its own `item_stats` `sound`. The three sounds are
  `night_expeditions:silenced_shot`, `night_expeditions:silenced_burst`, and `night_expeditions:silenced_auto`, free for
  any pack's attacks too.
- The framework's `cut` tag makes a melee weapon's hits slash in Night Expeditions; every other melee hit plays a punch.
  See [Melee weapons](melee.md).

## Making another pack's drug work

The drug buttons find their items by tag, so a pack makes its own item a dose by giving it one of the tags below with
`item_tags` (or `item_stats` `tags`). Give it `tool` too, so the HUD's kit line lists it:

```json
"item_tags": { "painkiller": ["my_morphine"], "tool": ["my_morphine"] }
```

| Tag | Button | What it does |
|---|---|---|
| `stimulant` | `take_stimulant` | Wired: +1 to hit and to searches |
| `painkiller` | `take_painkiller` | Numb: enemy blows do 1 less, -1 to hit |
| `dream_dust` | `snort_dream` | A d6 gamble: bad trip, nothing, a small heal, or High |
| `nightmare_dust` | `throw_nightmare` | Thrown at the target: it chokes and loses its next move |
| `adrenal` | `inject_adrenal` | Surge, then a crash |
| `smelling_salts` | `crack_salts` | Alert: survive one knockout on 1 health, once a night |
| `cleanser` | `inject_cleanser` | Stops bleeding; clears sickness, shakes, a crash, numb and a bad trip; heals to full, then Clean; once a room |
| `immune_booster` | `inject_immune` | Cures sickness, heals, then Immune for the night |
| `regen_injector` | `inject_regen` | Heals, then Mending |

Each consumes one item per use. Exact numbers are in [Drugs and injectors](consumables.md). Don't also tag a dose
`medicine`: that puts it on the heal button as well.

## Adding to loot

```json
"patch": [
  { "target": "night_expeditions:loot.ne_arms",
    "add": { "items": [ { "item": "my_gun", "weight": 20 } ] } }
]
```

The tables, all in `ExpeditionFramework/loot.json`:

| Table | Used for |
|---|---|
| `ne_supplies` | Medicine (bandages) and ammo |
| `ne_arms` | Weapons, heavy pistol ammo, and Gunsmith parts/weapon crates |
| `ne_core0`, `ne_core1`, `ne_core2` | Generic stock, what any area may draw at that tier; each core nests the one below it at a smaller share |
| `ne_core3` | Tier 3's generic stock: `ne_deep_goods`, `ne_deep_kit`, a few plain guns, and `ne_core2` nested |
| `ne_tier0`, `ne_tier1`, `ne_tier2` | What a search finds in the Sump, the Annex, and the Foundry: the tier's core plus area slices, entries with `when: run.area_no == …` that appear in one area only (a deeper find rolls the next table up) |
| `ne_tier3` | The table above the Foundry's, reached only by an area with `top_tier: 3` (see [A new destination](#a-new-destination)) |
| `ne_deep_goods`, `ne_deep_kit` | Tier 3's luxury goods and top kit (with Gunsmith crates when Gunsmith Expansion is loaded) |
| `ne_sump_water`, `ne_sump_food` | The Sump's bottled ghostwater and basewater (filled through `with.liquid`, each bottle a random amount through `normalized_min_volume` and `normalized_max_volume`), purification supplies and cheap food, rolled in the Sump only, from `ne_tier0` and `ne_tier1` |
| `ne_bays` | The rare ship bay that can come with any find (see [Ship bays](rules.md#ship-bays)) |
| `ne_drop_*` | What each enemy drops, such as `ne_drop_looter` or `ne_drop_foreman` |
| `ne_peddler_kit` (in `events.json`) | The peddler's stock |

**Core or slice.** A generic item, one any area may turn up, goes in an `ne_coreN`: it reaches every area at that tier
and, through the nesting, every tier above. An area's own item goes in that tier's `ne_tierN` behind
`"when": "run.area_no == N"`, and stays in that area: slices sit only in tier tables, never in a core, so a deeper find
never carries another area's goods. An entry added to an `ne_tierN` with no `when` acts as an ungated slice: every area
at that tier draws it, but the tiers above do not. The paper's news entries (`val.news_*`, each naming its area) are
slices too. `tools/loot_worth.py --check` ([Testing](testing.md#loot-worth-tool-toolsloot_worthpy)) fails when a slice
reaches another area.

Item IDs belong to the base game (or another mod) rather than a pack, so `my_gun` is written bare. Lint cannot check
them: a misspelled item ID still loads, gives nothing in play, and logs `Unknown item id` once.

## Adding an enemy or a fight

Define the enemy and an encounter in your pack, then add the encounter to an area's `fights` pool. Anything a patch adds
is compiled as part of Night Expeditions, so a bare ID inside a patch refers to Night Expeditions; write your own
definitions with your pack ID.

```json
{
  "enemies": {
    "my_enemy_smuggler": {
      "name": "my_enemy_smuggler",
      "tags": ["ranged_style", "human"],
      "stats": { "hp": 14, "defense": 11, "attack": 4, "dice_count": 1, "dice_sides": 6, "armor": 0, "bleeds": 0,
                 "bribe": 100, "drop_chance": 85, "drop_credits": 40 },
      "behavior": "night_expeditions:person_ranged",
      "attacks": {
        "pistol": { "tags": ["projectile", "kinetic", "semi_auto"], "hit": "my_mod:my_smuggler_hit", "miss": "my_mod:my_smuggler_miss" }
      },
      "drops": "night_expeditions:ne_drop_looter",
      "opening": "night_expeditions:surprised"
    }
  },
  "encounters": {
    "smuggler":        { "weight": 20, "enemies": ["my_enemy_smuggler"] },
    "smuggler_looter": { "weight": 20, "enemies": ["my_enemy_smuggler", "night_expeditions:ne_enemy_looter"],
                         "when": "run.depth >= 3" }
  },
  "patch": [
    { "target": "night_expeditions:areas.ne_annex",
      "add": { "pools.fights": ["my_mod:smuggler", "my_mod:smuggler_looter"] } }
  ]
}
```

That enemy is Night Expeditions' looter with different numbers (`ne_enemy_looter` in `enemies.json`). Copy the closest
Night Expeditions enemy and modify it. Night Expeditions' behaviors (`melee`, `ranged`, their `_boss` and `hurt_` forms,
`person_melee`, `person_ranged`, `rival`, and `rival_hurt`) and intents live in `ExpeditionFramework/combat.json`. Your
name key (`my_enemy_smuggler`) and any other text keys go in your own `Localization/*.csv`.

Night Expeditions' regular fights have `weight` 20 and each area's plated one has 10, so an encounter left at the
default weight of 10 turns up half as often as a regular one. Give it 20 to match. Night Expeditions' weights are on
Expedition Framework's scale with a default of 10: a pack written for the old default of 1 multiplies its weights by 10
(see Expedition Framework's changelog).

`plating` is armor against shots only: a shot loses `armor` plus `plating` (an armor-piercing round ignores both), a
melee blow loses only `armor`. With `plating` above 0 a shot that lands says it glanced (a critical hit keeps its own
line), and the enemy's status line reads "shot-proof" when it has no `armor` to show. The Sump's snapping turtle, the Annex's riot frame and the Foundry's
slag scraper use it (`plating` 8, 8 and 9, `armor` 0). Breaking armor (`armor_broken`) strips plating too.

The `security` tag marks the Precinct's people and machines (the enforcer, the sergeant, the Commissary guard, the riot
frame, the Lockdown Unit). Only a tagged person (`security` and `human`) killed in Annex Nine or the Commissary opens
the Precinct's inquiry, which shuts that area for a few days; a tagged enemy of yours does the same in those two areas,
and nowhere else. Another pack reads the inquiry with `lockdown(night_expeditions:ne_annex, investigation)` (see
[Lockdowns](lockdowns.md)).

Distance is per enemy (Expedition Framework's `close`): `target.close` / `self.close` are 1 when that enemy is on the
player. A `melee_style` enemy using Night Expeditions' `melee` behaviors charges while `!self.close`; a `ranged_style`
one never moves. Give an enemy `"close": 1` in `stats` to start close; after a `muster`,
`{ "night_expeditions:close_all": {} }` puts everyone present close. Night Expeditions no longer has `run.close`;
Expedition Framework from its per-enemy distance release on answers it as 1 while any enemy is close, so an add-on that
read it keeps working.

Night Expeditions' intents pick one of the enemy's `attacks`: a heavy blow prefers one tagged `heavy`, an aimed shot
prefers one tagged `single_shot`, and when none has the tag any attack will do. The combat log shows the attack's `hit`
or `miss` key — except a heavy blow or aimed shot that lands, a shot that misses into cover, and a blow a guard turns,
use Night Expeditions' own lines instead. Because Night Expeditions resolves unqualified keys in its own pack, qualify yours as
`"my_mod:my_smuggler_hit"` (Expedition Framework 1.2.0 or later looks such a key up in your pack; older versions show
the key). Attack sounds follow tags: `full_auto` plays a burst; `projectile`, `beam`, or `spray`
plays a shot; then on a hit `cut` slashes and `blunt` punches, while on a miss `heavy` + `blunt` plays a hammer smash
and other `blunt`/`cut` attacks whoosh; anything else plays a thud on a hit and stays silent on a miss. An attack's own
`sound`, `hit_sound`, or `miss_sound` overrides those rules. An enemy without `attacks` falls back to `{id}_hit_0`,
`{id}_hit_1`, `{id}_miss_0`, and `{id}_miss_1`. See Expedition Framework's Combat documentation (`Attacks`).

A move Night Expeditions has no intent for (two blows in one turn, a blow after a feint) is an intent in your own pack
that makes Night Expeditions' attack roll with `{ "night_expeditions:enemy_attack": {} }` in its `do`, once per blow.
Each call is one attack by the enemy in `self` with the attack its intent picked: the d20 plus its `attack` against
the player's defense (with cover and a guard, below), its `dice_count` d `dice_sides` on a hit (doubled on a natural 20), the
attack's `hit` or `miss` line and sound, a chance to start bleeding when it `bleeds`, and the knock-out. `kind` is `0`
for a plain blow (the default), `1` for a heavy one (+2 to hit, double damage, bleeds more often) and `2` for an aimed
shot (+5 to hit, +2 damage). A `melee_style` enemy that is not on the player yet spends the call closing in instead,
as Night Expeditions' own attack does. Once a call knocks the player out nothing after it in the `do` runs, so a
second blow needs no guard. Mix the intent into Night Expeditions' behaviors by nesting one, so its other moves stay
Night Expeditions' as they change (`self.close`, which `melee_boss` reads too, is 1 once the enemy is on the player):

```json
"intents": {
  "my_two_blows": {
    "label": "my_intent_two_blows", "tone": "bad", "interruptible": true, "attack": true,
    "tell": { "text": "my_tell_two_blows", "args": ["self.name"], "tone": "bad" },
    "do": [ { "night_expeditions:enemy_attack": {} }, { "night_expeditions:enemy_attack": {} } ]
  }
},
"behaviors": {
  "my_brute": [
    { "behavior": "night_expeditions:melee_boss", "weight": 800 },
    { "intent": "my_two_blows", "weight": 200, "when": "self.close" }
  ]
}
```

`interruptible` lets Night Expeditions' hits break it (a hit of 3 or more staggers an interruptible intent), and an
action of yours can break any move with `{ "intent": { "who": "target", "id": "night_expeditions:staggered" } }`.

Cover and the player's *Guard* ([Melee weapons](melee.md#guard)) apply inside `enemy_attack`, so an intent that calls it
gets both. A call is a **blow** when the
attack has no ranged delivery tag (`projectile`, `beam`, `spray`, `thrown`) and is a damage form (`blunt`, `cut`,
`pierce`, `natural`) or comes from a `melee_style` enemy (`values.melee_blow`; an enemy without `attacks` is judged
by its tag alone), and a **close blow** when that enemy is close (`close_blow`). *Guard* is offered only while a close
enemy's coming attack is a blow (`coming_blow`, read inside `any_enemy`, where `attack.*` is that enemy's coming
attack): an enemy without `attacks` never offers it. The roll's DC is the player's
defense, less cover's 4 against a close blow (`cover_blow`), plus the guard's 4 or 5 against one while the player is
guarding (`guard_vs`, from `run.guard_def`). A blow the guard turned (`blocked`) gives the attacker the `opened`
status, which `values.melee_mod` reads as +3 to the player's swing at it: a pack that replaces `melee_mod` keeps
`+ (target.opened ? 3 : 0)` or loses the counter. An intent that rolls its own attack against `player.defense` keeps
cover's flat +4 against everything and ignores a guard. Tag a thrown weapon's attack `thrown` and a shot's
`projectile`, so cover still stops them.

Each area's pools in `ExpeditionFramework/areas.json`:

| Pool | Holds | Picked for |
|---|---|---|
| `fights` | Encounters | A room's fight |
| `bosses` | Enemies | The final room, and the boss rumor on the map |
| `events` | Events | A room's event, and the room tips on the map |
| `set_pieces` (Sump only) | Rooms | The night's one set-piece floor; `sump_plain` is the entry for "none" |
| `word_security`, `word_black`, `word_lower` | Events | The room a [city card](reputation.md) puts on the way. The cordon card (`word_cordon`, while Annex Nine's inquiry runs) has no pool of its own: it picks from `word_black` ([Lockdowns](lockdowns.md#the-cordon-card)) |
| `keypad` | Events | The locker the [keypad card](rules.md#keypad-lockers) puts on the way, the night's one keypad locker (`locker`; empty for no keypads) |
| `branch_trappers` | Enemies | The leader at the end of a trapped [side passage](side-passages.md); needs the boss keys except `_rumor`, plus `<id>_toll` (`{0}` = price) and `<id>_paid` |
| `branch_elites` | Enemies | The boss at the end of an untrapped side passage (60%); needs the boss keys except `_rumor` |

## Adding a room event

Define the event in your pack and add it to an area's `events` pool. Expedition Framework's Rooms and events and Actions
documentation cover the schema, and Night Expeditions' `ExpeditionFramework/events.json` has twelve room-pool events to
copy from (`locker` is a short one), alongside seven internal follow-up scenes.

```json
"patch": [
  { "target": "night_expeditions:areas.ne_foundry", "add": { "pools.events": ["my_mod:furnace"] } }
]
```

The `events` and `bosses` pools also feed the map's cards, whose text keys are assembled dynamically from the picked ID:

- **Events in `pools.events`:** The `night_area` template's `rooms` intel slot builds `ne_forecast_{run.$pick}_title`,
  `ne_forecast_{run.$pick}_desc`, and `ne_forecast_{run.$pick}_help`, while `run_start` (`kit.json`) and sparing a foe
  (`rules.json`) build `ne_forecast_{run.$pick}_name` / `ne_forecast_{run.$scheduled}_name`. Because those key templates
  live on `night_area` (inside `night_expeditions`), they resolve against the picked event ID as `ne_forecast_<id>_*`
  (and events not listed in the `rooms` slot's `good` array render with the default/non-good card tone). With Zoh
  Framework installed, a room event also needs its [customer rumor line](rumours.md) (`rumour_<area>_rooms_<pick>`).
- **Bosses in `pools.bosses`:** Need `<id>_intro`, `<id>_rumor`, a name key (`<id>`) for the boss card title, and its
  `texts.weak` keys (`<weak>_tell`, `<weak>_hit`, `<weak>_lost`) if it uses `read_boss`.
- **Bosses in `pools.branch_trappers` and `pools.branch_elites`:** No map card or customer rumor names them, so they
  need the same keys minus `<id>_rumor`; a trapper leader also needs `<id>_toll` (his price, `{0}` = credits) and
  `<id>_paid` (the seal opening). Add one with
  `{ "target": "night_expeditions:areas.ne_annex", "add": { "pools.branch_elites": ["my_mod:my_boss"] } }`.

Because these keys are constructed at run time, lint cannot verify them. After adding an event or a boss, inspect that
area's map cards over several days to confirm all lines resolve cleanly. Encounters in `fights` have no map cards and
need none of these keys.

## Changing what is there

```json
"patch": [
  { "target": "night_expeditions:enemies.ne_enemy_looter", "set": { "stats.hp": 14 } },
  { "target": "night_expeditions:values.sneak_dc", "replace": "12 + run.alarm / 2" },
  { "target": "night_expeditions:loot.ne_drop_scav", "remove": { "items": ["cup_noodle"] } },
  { "target": "night_expeditions:areas.ne_sump", "set": { "vars.jackpot": 300 } },
  { "target": "night_expeditions:areas.*", "add": { "kits": ["my_mod:my_kit"] } }
]
```

| Operation | What it does |
|---|---|
| `replace` | Replaces the whole definition |
| `remove` | Takes entries out of a list, or keys out of an object |
| `set` | Sets each dotted path |
| `add` | Appends to the list at each dotted path |

Where the numbers live:

| To change | Patch |
|---|---|
| A check or formula: `sneak_dc`, `home_dc`, `flee_dc`, `fall_back_dc`, `bribe`, `bait_dc`, the rush refund `melee_reach`, the load's cells and cost `load_cells` and `load` (a patch replacing `sneak_dc`, `home_dc` or `flee_dc` drops `+ val.load` unless it writes it back) | `values.NAME` (`rules.json`) |
| The melee die and hit bonus, for every pack | `expedition_framework:values.melee_sides` and `melee_bonus` |
| An area's length, hazard, search difficulty, loot tier, jackpot, or tight-room chance (`tight`) | `areas.ne_sump`, `areas.ne_annex`, `areas.ne_foundry`, under `vars` |
| The highest table an area's finds reach (`top_tier`: unset reads 0, which caps finds at tier 2; 3 lets them reach `ne_tier3`) | the area's `vars` |
| Which rooms can be tight at all (the boss room and the Commissary's shop floor never are) | `values.tight_chance` (`rules.json`) |
| An enemy's health, defense, damage, bribe, or drops | `enemies.ne_enemy_NAME` |
| Who fights together, and from which room on | `encounters.NAME` (`areas.json`) |
| What the player can always do | `kits.night` (`kit.json`) and `kits.fighting` (`combat.json`) |
| The shot itself: its round, alarm, plated tally, suppressed sound, wear and brass; what a miss says; a blade's landed blow | `effects.shot_prep`, `effects.shot_miss`, `effects.blade_hit` (`combat.json`), shared by `shoot`, `melee` and the dual buttons |
| The two-weapon shot penalty (3) | `values.dual_shot_pen` (`rules.json`) |
| A status such as `bleeding` or `sick` | `statuses.NAME` (`rules.json`) |
| A drug's effect: `wired`, `numb`, `high`, `bad_trip`, `surge`, `crash`, `alert`, `clean`, `immune`, `mending`, `choking` | `statuses.NAME` (`rules.json`) |
| What each drug button does and when it shows | `kits.consumables` (`consumables.json`) |

An area that changes its `floors` should update its `intel_max` to match: half the total rooms, rounded down
(`floor((floors + 1) / 2)`, counting the final room).

A patch that replaces `values.shot_mod`, `values.melee_mod` or `effects.hurt` must keep what the drugs rely on:
`player.hit_mod` in both values and their `target.close` terms (the heavy gun's range and the rush), and in `hurt` the
`blow` param with the Numb soak and the Alert knockout save. Without them the drugs' to-hit, painkiller and smelling
salts stop working. Likewise a patch replacing `values.melee_reach` or `values.flee_dc` drops its `room.tight` term
(the long blade's -1, the load counted twice) unless it writes it back; the long gun's two dice live in
`values.long_gun_tight` and the `shoot` check's `adv`, so a `shot_mod` patch keeps them.

`shoot`'s `do` is a single call to `effects.shot_prep` and its miss a call to `effects.shot_miss`; `melee`'s landed
blow is `effects.blade_hit`. The two-weapon buttons (`dual_shoot`, `dual_swing`, `dual_mixed` in `kits.fighting`)
call the same effects for each weapon, so a patch of `interactions.shoot.do` now patches a one-call list: change
`effects.shot_prep` instead and both buttons follow. A bot in another pack's `sim.json` that should fight two-handed
names the three ids before `shoot` and `melee`, as Night Expeditions' own bots do ([Testing](testing.md)).

To add a kit to every area, as in the last patch example above, define the kit in your pack: its actions then appear
beside Night Expeditions' own in all three areas.

## Trades

A [trade](rules.md#trades) is one value per game start in `rules.json`: `trade_water_merchant`, `trade_chemist`,
`trade_rancher`, `trade_aquafarmer`, `trade_hydroponic_farmer`, `trade_fence`, `trade_apprentice`,
`trade_rock_bottom`, `trade_gunsmith`. Each is 1 or 0, built from the start (`game.start.ID`), the trade's network
upgrade (`game.save.networkUpgrade.KEY`) and its guide book (`carried(...)`). Night Expeditions' own content reads
only these values, never the start itself.

- **Read one** from your pack as `val.night_expeditions.trade_chemist`, so your room knows a chemist when this pack
  does.
- **Widen one** with a patch; write the whole expression, since `replace` drops the old one:

  ```json
  { "target": "night_expeditions:values.trade_chemist",
    "replace": "game.start.chemist || game.save.networkUpgrade.RETIRED_CHEMIST || carried(chemistry_guide) > 0 || carried(my_mod_lab_notes) > 0" }
  ```

- **A mod's own start** reads 0 for all nine (its scenario id is its own). To make it a trade, patch that trade's
  value with `|| game.start.my_start` (the id as the game knows it).
- **Hook points:** `eye_tainted` (who is not sickened by tainted water), `eye_unjumped` (a met group that never strikes
  first: the rancher's animals, the aquafarmer's water animals, rock bottom's Sump people), `eye_sneak` (the standoff
  sneak bonus against the rancher's and the aquafarmer's animals), `eye_dive` (the aquafarmer's sunken-pit dive) and
  `eye_smell` (the hydroponic farmer's vent dash and Foundry hazard) are values too; the shared effects
  `trade_eye_standoff` (after a standoff's foes are described) and `trade_eye_unjumped` (when `eye_unjumped` spares the
  first strike) hold each trade's lines there. A patch that replaces one of them must write back the lines already in
  it, or those trades go quiet; one that replaces `eye_unjumped` or `eye_sneak` must keep the leading
  `!any_enemy(target.#boss)`, or a boss's group is spared too.
- **A water animal of your own** joins the aquafarmer's eye by carrying the tag `aquatic` (as `ne_enemy_snapper` does):
  a group that is all `aquatic` never strikes first on an aquafarmer, and her sneak against it is 3 easier. Tag it
  `animal` as well if the rancher should read it too.

## A new destination

An area in your own pack can build on the shared `night_area` template:

```json
"areas": {
  "my_docks": {
    "extends": "night_expeditions:night_area",
    "title": "my_docks_title",
    "unlocked_by": "night_expeditions:ne_foundry",
    "intel_max": 3,
    "vars": { "floors": 5, "hazard_dc": 12, "hazard_die": 6, "search_dc": 9, "loot_tier": 2, "tip": 80,
              "jackpot": 1200, "area_no": 6 },
    "pools": {
      "fights": ["dock_guard"],
      "bosses": ["my_enemy_harbormaster"],
      "events": ["night_expeditions:locker", "night_expeditions:peddler"],
      "word_security": [], "word_black": [], "word_lower": [], "keypad": []
    }
  }
}
```

This is the largest step and the least forgiving one. `ne_foundry` in `ExpeditionFramework/areas.json` is the best
model: an area needs every var and every pool the template's rooms and intel read, and the template's rooms, kits, and
text keys belong to Night Expeditions, so they resolve inside Night Expeditions rather than in your pack. Expect to
work through lint's reports.

Key details when extending `night_area`:

- **Required `{area}_*` localization keys:** The template's rooms, HUD, and combat hooks construct keys from the area
  ID (`{area}`); with Expedition Framework 1.2.0 or later they are looked up in your pack's `Localization`:
  - `{area}_title` (area title and HUD header)
  - `{area}_intro` (run start)
  - `{area}_jackpot` (boss cleared)
  - `{area}_room_stash` (natural 20 room roll)
  - `{area}_room_quiet_0` .. `_4` (5 variants)
  - `{area}_room_cache_0` .. `_4` (5 variants)
  - `{area}_room_hazard_0` .. `_4` (5 variants)
  - `{area}_room_fight_0` .. `_4` (5 variants)
- **`intel_max` default:** `night_area` defaults `intel_max` to `3` (matching 5 floors + 1 final room = 6 rooms). If
  your area uses a different floor count, set `intel_max` explicitly to `floor((floors + 1) / 2)`.
- **`ambience` and `audio` defaults:** `night_area` inherits `"ambience": "dumping_ground"` with no custom `audio`
  rails. If you supply your own `audio` array (as the Sump, Annex, and Foundry do), set `"ambience": ""` so the base
  game ambience does not play underneath it.
- **Reputation and rival vars:** `area_no` is what `memory.rep_last_area` stores (`1` Sump, `2` Annex, `3` Foundry);
  `turf_lower`, `turf_security`, `turf_upper`, and `rival_turf` control whether [the city hears](reputation.md) more
  easily here and whether [Kade](rival.md) can appear.
- **`area_no`:** pick a number no area uses. Night Expeditions uses 1 to 4 (the Sump, the Annex, the Foundry, the
  Commissary), and 5 once the Substation lands; check `ExpeditionFramework/areas.json`. Your area's own loot goes in a
  tier table behind `"when": "run.area_no == N"` ([Adding to loot](#adding-to-loot)).
- **Tier 3 (optional):** an area past the Foundry draws the table above with `"loot_tier": 3, "top_tier": 3` in its
  `vars` (and a jackpot near 1100): every find there rolls `ne_tier3`, its boss's finds included. Its own goods go in
  `ne_tier3` by patch `add` as a table `ne_deep_<area>`, `{ "loot": "ne_deep_<area>", "weight": 25, "when":
  "run.area_no == N" }`; a machine-themed area could ship `ne_deep_salvage` (`metal_ingot` 30, `common_electronic` 20,
  `advanced_flux_agent` 10, `rare_electronic` 8, `system_module_overclock` 10, `furnace_module_blast` 5,
  `system_capped_neural_core` 2). A patch that replaces `find_loot`'s tier `give_loot` (`rules.json`) must keep
  `ne_tier3` in its `from` list and the `top_tier` cap.
- **No deep merge:** Extending a template replaces whole top-level keys — giving your area its own `intel` or `texts`
  drops the template's entirely.
- **Every intel pool:** the template's intel slots name the pools `word_security`, `word_black`, `word_lower` and
  `keypad`, so an area extending `night_area` needs all four (an empty list is fine), or it fails to load with "must
  name one of this area's pools". With Zoh Framework, a keypad card in your area also needs its customer line
  `rumour_<area>_keypad_<pick>` (`rumour_my_docks_keypad_locker` for a `locker` pick), which must hold `{0}`, the
  area's code (`tools/rumour_keys.py` checks it). Your area gets its own code: the locker code is rolled per area.
  While Annex Nine's inquiry runs, your area can also show the cordon card (`word_cordon`), which picks from your
  `word_black` pool, so an empty `word_black` keeps it off; with Zoh Framework it is told by
  `rumour_<area>_word_cordon_<pick>`. The [paper's cards](news.md#the-papers-map-cards) borrow pools too: a non-empty
  `word_lower` shows the Sump's paper card in your area, `word_security` the Annex's, and `keypad` the city's, each
  only while its story runs and before every other card. Their effects on the night read `run.area_no` 1 to 4, so they
  stay off in your area unless you patch the `news_*` values; your nights still file the night kit's stories (knocked
  out, Kade), with the generic headline.
- **Tight rooms (optional):** An area extending `night_area` has no [tight rooms](melee.md#tight-rooms) unless it sets
  `"tight"` in its `vars` (the percent chance of each room but the boss's) and adds `{area}_ahead_tight`, the log
  line warning of a tight room ahead. The room traits are named `tight` (the truth) and `heard_tight` (what the
  player was told); another pack can read them as `room.tight`, `next.tight` and `next.heard_tight` (Expedition
  Framework's room traits), for instance to put an info line on its own button, but should not decide them itself:
  `night_expeditions:decide_ahead` already does, once a room.
- **Side passages (optional):** An area extending `night_area` has no [side passages](side-passages.md) unless it sets
  `"branch": 1` in its `vars` and adds `{area}_branch_offer` (the offer), `{area}_branch_take` (taking it: the way back
  seals) and `{area}_branch_out` (the boss room dealt with: the way home opens). Add pools `branch_trappers` and
  `branch_elites` (enemy IDs; empty lists are fine) for side-passage bosses in place of your night's boss. Trappers
  are a second option on top: a `branch_trappers` var (the percent of noticed passages that are a lure) also needs
  `{area}_branch_lure`, `{area}_branch_trap` and a non-empty `pools.branch_trappers`, whose leaders each need
  `<id>_toll` and `<id>_paid` lines.

## An area of your own

A place that is not one of these nights (a short job, a hunt with no way out) can still look and fight like Night
Expeditions without taking on `night_area`'s floors, boss room, intel and pools. Build it on the smaller `night_base`
template, which holds only the player (health, defense), luck, the button groups, Night Expeditions' framework lines and
what to pack:

```json
"areas": {
  "my_hunt": {
    "extends": "night_expeditions:night_base",
    "title": "my_hunt_title",
    "kits": ["night_expeditions:fighting", "night_expeditions:consumables", "my_mod:my_kit"],
    "layout": [ { "room": "my_mod:hunt_room", "count": 3, "unique": false } ]
  }
}
```

- **Kits:** list `night_expeditions:fighting` (attacks, tactics, the fight's hooks) and
  `night_expeditions:consumables` (the drug buttons), then your own. Leave out `night_expeditions:night`: its press-on,
  side passage, searches, head-home, boss jackpot and `{area}_*` keys belong to `night_area`'s rooms. Your kit moves the
  player on and ends the night.
- **Rows of buttons:** `night_base` lays the tactics group out as a row and the supplies group as icons
  (`"group_layout": { "tactics": "row", "supplies": "icons" }`, Expedition Framework 1.2.0), so a button of yours in
  either group shows all its lines, odds and costs included, only in its hover tooltip. In supplies, a button whose
  action `uses` an item is that item's picture, its label the tooltip's title; one with no item is a text button. Put a button whose cost or
  warning the player must see before pressing in `explore`, `attack` or `move`, or give your area its own
  `group_layout`, which replaces the template's whole object.
- **Getting ready:** call `{ "night_expeditions:ready_up": {} }` from your kit's `run_start`. It draws a weapon when
  nothing is in hand, shows the hands hint, and loads the guns in hand from carried ammo, as a Night Expeditions night
  does. `{ "use": "night_expeditions:heal" }` and `{ "use": "night_expeditions:reload" }` place Night Expeditions' heal
  and reload buttons in your kit.
- **A fight nobody runs from:** set `run.no_escape` to 1 and the fighting kit's `flee` and `smoke_run` are not offered;
  set it back to 0 after the fight. Night Expeditions never sets it.
- **Nerve (optional):** the fighting kit's `flee` and `fall_back` (and a boss's `read_boss`) take the
  [Nerve](rules.md#nerve) edge: their checks carry `"adv": "val.steady"` and their `after` runs `unsteady`. *Steel yourself* and *Have a
  smoke* are in the `night` kit, so an area of your own without it never gives the `steadied` status: those checks
  roll one die as before, and your rows' digests stay as they were. To offer Nerve, set `run.nerve` from your kit's
  `run_start` (Night Expeditions sets 1 there rather than as an area var, since an area's `vars` replace a template's
  whole `vars`) and give the player a button of your own that does what the night kit's `steady` does: Nerve -1 and
  `{ "status": { "to": "player", "id": "night_expeditions:steadied" } }`. A check of yours takes the edge with
  `"adv": "val.night_expeditions.steady"` and `"after": [ { "night_expeditions:unsteady": {} } ]`; a check without
  the pair never spends it. Areas extending `night_area` get all of it with the `night` kit. A `random` row of yours
  needs `"random_never": ["steady", "calm"]` in your `sim.json` to keep its digest when it offers the buttons.
- **Margins:** the shared checks your area uses through Night Expeditions' kits carry [tiers](rules.md#margins):
  `search` (two finds on a total of 16), `hazard` (a find, by 5), `flee` (no alarm, by 5), `aim` (+5, by 11). Your
  own check takes tiers with `strong` / `bad` and its outcomes read `run.tier` (2 clean, 1 pass, -1 fail, -2 badly)
  and `run.margin`; keep `run.natural` for natural-1 and natural-20 rules. A shot check of yours gets the tight-room
  long-gun rule with `"adv": "-val.night_expeditions.long_gun_tight"`.
- **Ending the night:** three shared effects are what Night Expeditions' own nights do at the end, and the `night`
  kit calls them too, so calling them keeps your area in step when Night Expeditions retunes them:
  - `{ "night_expeditions:knocked_out_cue": {} }` from your kit's `knocked_out`: the thud and the knocked-out sound.
    It says nothing; say your own line first (Night Expeditions says `ne_knocked_out`).
  - `{ "night_expeditions:knockout_cost": {} }` in your `run_end` when `run.outcome_knocked_out`: a major wound and a
    tenth of the kit lost per cell, up to 90%, the player's own things on the ground included, with the night-log line
    `ne_night_kit_lost` naming what went. It does not take the found items (call `lose_found` yourself) or write a
    knocked-out line: Night Expeditions writes `ne_night_knocked_out` first and then calls this, so the log reads
    knocked out, then what was lost. Leave it out for a lighter knock-out.
  - `{ "night_expeditions:night_end_wound": {} }` in your `run_end` on any other ending: a minor wound when the player
    is bleeding or at half health or less, unless `game.roll_luck` holds.
- **Shared effects** usable by full name: `night_expeditions:find_credits` (`amount`, and `deeper: 0` for an exact
  figure), `night_expeditions:fight_now`, `night_expeditions:alarm`, `night_expeditions:hurt`,
  `night_expeditions:start_bleeding`, `night_expeditions:win_cue` (the success sound Night Expeditions plays when a
  check or a fight goes your way) and, from an intent of your own, `night_expeditions:enemy_attack`
  ([above](#adding-an-enemy-or-a-fight)). Night Expeditions' values read as `val.night_expeditions.NAME` (`search_mod`,
  `flee_dc`, …).
- **Sounds and lines:** Night Expeditions' sounds play by full name (`{ "audio": "night_expeditions:search_drawer" }`):
  `search_drawer` and `search_metal` (a search), `knocked_out`, `success` and the others in its `Sounds` folder. Its
  text keys work the same way (`night_expeditions:ne_night_kit_lost`).
- **Bosses and rewards:** a fight the fighting kit treats as a boss fight (`run.boss_fight` at 1) pays `night_area`'s
  jackpot through `{area}_jackpot` and `run.jackpot`. An area of your own leaves `run.boss_fight` at 0 and pays its
  winner in the `fight`'s `won` effects.
- **Hidden when:** `night_base` hides the area while the player is maimed (`game.maimed`). An area that sets its own
  `hidden_when` replaces that, so keep `game.maimed` in it.
- **HUD:** `night_base` has none, because `night_area`'s reads its floor count and `{area}_title`. Without a `hud` the
  framework's default info window shows; give your area its own `hud` to change that.
- **Text:** with Expedition Framework 1.2.0 or later, your enemy's keys live in your own `Localization`: its name,
  `<id>_down_0` and `<id>_down_1` (Night Expeditions' line when it falls), `<id>_look`, and its attacks' `hit` and
  `miss` written `my_mod:key`. Older frameworks look these up in Night Expeditions and show the key.
- **A boss knocked out cold:** when a fist, gun butt or stun weapon drops a `#human` `#boss`, the fighting kit says
  `ne_down_soft_boss` ("Whatever protection racket they ran down here…"), which is written for Night Expeditions' area
  bosses. Give your boss the tag `own_down_soft` and it says its own `<id>_down_soft` instead (with its name as `{0}`),
  from your `Localization` (Expedition Framework 1.2.0, as above). The rest is unchanged: the boss still counts as down and drops, and `hit.soft` still reads
  1 in its `defeated`.
- **Framework lines and packing:** `night_base`'s `texts` and `packing` name Night Expeditions' keys in full
  (`night_expeditions:ne_roll`), so your area shows Night Expeditions' lines without copying them. `extends` merges
  top-level fields only: a `texts` or `packing` of your own replaces `night_base`'s whole, and its keys are looked up in
  your pack unless written `night_expeditions:key`.
- **Night Expeditions required:** an area on `night_base` cannot load without Night Expeditions, so put it in a file
  included with `"requires": ["night_expeditions"]` ([above](#a-pack-beside-night-expeditions)) and list Night
  Expeditions as your mod's prerequisite.

Check it with Night Expeditions loaded beside your pack (Expedition Framework 1.2.0):

```powershell
dotnet run -c Release --project tools/EfSim -- lint ../MyMod --strict --with ../NightExpeditions
dotnet run -c Release --project tools/EfSim -- run ../MyMod --with ../NightExpeditions
```

## Text

Your pack's text keys are looked up in your mod's `Localization/*.csv`; Night Expeditions' keys are written
`night_expeditions:ne_key`. Text is not a patchable kind, so a mod cannot reword Night Expeditions' lines directly
through `patch`; instead, point a definition at your own key:

```json
{ "target": "night_expeditions:events.locker", "set": { "text": "my_mod:my_locker_intro" } }
```

## Memory

Night Expeditions keeps its save memory under its own pack: the ledger totals (`memory.ledger_*`), Kade
(`memory.rival_*`), and the weekly reputation budget (`memory.rep_*`), each documented on its own page. Another pack
reads them as `memory.night_expeditions.NAME`. They are read-only from another pack and evaluate to `0` when Night
Expeditions is not installed.

## Checking it

From the Expedition Framework source folder:

```powershell
dotnet run -c Release --project tools/EfSim -- lint ../MyMod --strict --with ../NightExpeditions
```

Lint with `--with ../NightExpeditions` (Expedition Framework 1.2.0) to load Night Expeditions beside your pack, so
references to its ids, kits and text are checked; `--mod night_expeditions` only counts it as installed, without
loading it. Patches are validated when the game loads them, and validation is all-or-nothing: if any patch of yours leaves a problem
anywhere, all of your patches are dropped and your pack adds no areas while Night Expeditions loads unchanged.

After enabling your mod, check Unity's `Player.log` for the framework's report before testing in play:

```text
%USERPROFILE%\AppData\LocalLow\Questing Goose Studio\Probably Stolen\Player.log
```

To see how a change shifts the odds, apply it to a copy of Night Expeditions and run `ef-sim` as described in
[Testing](testing.md); compare against [Balance](balance.md).
