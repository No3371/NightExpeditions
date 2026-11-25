# Extending and patching Night Expeditions

Another mod can add to these nights or change them without editing this one. It ships its own
`ExpeditionFramework/main.json`, which makes it a pack, and reaches into Night Expeditions through the Expedition Framework. This page
shows the ways in, with Night Expeditions' own ids. Expedition Framework's Packs documentation is the
reference for everything used here.

Night Expeditions' pack id is `night_expeditions`. From another pack, every Night Expeditions definition is written with it:
`night_expeditions:ne_enemy_looter`.

## Which way in

| You want to | Use |
|---|---|
| Give an item from your mod its melee numbers or make it non-lethal | `item_stats` in your own pack |
| Add your items to Night Expeditions' loot | A `patch` that adds to a loot table |
| Add an enemy, a fight or a room event to the Sump, Annex or Foundry | Define it in your pack, then `patch` the area's pools |
| Retune a number, an enemy or a check | A `patch` with `set` or `replace` |
| Take something out | A `patch` with `remove` |
| Add a fourth destination that plays like these | An area that extends Night Expeditions' `night_area` template |

## A pack beside Night Expeditions

```
MyMod/
  manifest.xml
  MyMod.dll
  ExpeditionFramework/
    main.json
  Localization/
    en.csv
```

The game lists a mod only if it ships a DLL with an IMod class, so a data-only pack still needs one; Night Expeditions' own
`src/ModEntry.cs` is that and little else. Your mod does not have to name Night Expeditions or the framework as a prerequisite: a
patch for a pack that isn't installed is skipped. To keep Night Expeditions-only definitions out of the way when Night Expeditions is absent, put
them in their own file:

```json
{
  "include": [
    { "file": "with_night_expeditions.json", "requires": ["night_expeditions"] }
  ]
}
```

Mod-list order does not matter for reaching Night Expeditions, because every pack is read before any is compiled. It matters only
when two mods patch the same thing: the later one wins.

## Items: no patch needed

`item_stats` from every pack merge per item, so a mod describes its own items in its own data.

```json
"item_stats": {
  "my_taser":  { "tags": ["non_lethal"] },
  "my_maul":   { "sides": 10, "bonus": -1 },
  "my_hammer": { "sides_adj": 2 }
}
```

- A melee weapon from any mod already gets a damage die and a hit bonus from its size, reach, price and other uses.
  `sides` (with `bonus`) replaces those numbers, and `sides_adj` and `bonus_adj` add to them. See Expedition
  Framework's Items documentation (Melee numbers).
- The `non_lethal` tag makes a gun, a round or a melee weapon knock people out. See
  [Non-lethal takedowns](non-lethal.md).
- `burst_fire` and `auto_fire` pick a suppressed gun's sound: a silenced burst or a silenced full-auto instead of the
  single silenced shot. Unsuppressed, a gun plays its own `item_stats` `sound`. The three sounds are
  `night_expeditions:silenced_shot`, `silenced_burst` and `silenced_auto`, free for any pack's attacks too.
- The framework's `cut` tag makes a melee weapon's hits slash in Night Expeditions; every other melee hit is a punch. See
  [Melee weapons](melee.md).

## Adding to loot

```json
"patch": [
  { "target": "night_expeditions:loot.ne_arms",
    "add": { "items": [ { "item": "my_gun", "weight": 2 } ] } }
]
```

The tables, all in `loot.json`:

| Table | Used for |
|---|---|
| `ne_supplies` | Medicine (bandages) and ammo |
| `ne_arms` | Weapons, heavy pistol ammo, and Gunsmith parts/weapon crates |
| `ne_tier0`, `ne_tier1`, `ne_tier2` | What a search finds in the Sump, the Annex and the Foundry |
| `ne_bays` | The rare ship bay that can come with any find (see [Ship bays](rules.md#ship-bays)) |
| `ne_drop_*` | What each enemy drops, such as `ne_drop_looter` or `ne_drop_foreman` |
| `ne_peddler_kit` (in `events.json`) | The peddler's stock |

Item ids are the game's and belong to no pack, so `my_gun` is written bare. Lint cannot check them: a misspelled item
id loads, and in the game gives nothing and logs `Unknown item id` once.

## Adding an enemy or a fight

Define the enemy and an encounter in your pack, then add the encounter to an area's `fights` pool. What a patch adds is
compiled as part of Night Expeditions, so a plain id in it means Night Expeditions'. Write your own with your pack id.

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
    "smuggler":        { "enemies": ["my_enemy_smuggler"] },
    "smuggler_looter": { "enemies": ["my_enemy_smuggler", "night_expeditions:ne_enemy_looter"],
                         "when": "run.depth >= 3" }
  },
  "patch": [
    { "target": "night_expeditions:areas.ne_annex",
      "add": { "pools.fights": ["my_mod:smuggler", "my_mod:smuggler_looter"] } }
  ]
}
```

That enemy is Night Expeditions' looter with other numbers: the fields are the ones `ne_enemy_looter` has in `enemies.json`. Copy
the Night Expeditions enemy nearest to yours and change it. Night Expeditions' behaviors (`melee`, `ranged`, their `_boss` and `hurt_` forms, `person_melee`, `person_ranged`, `rival` and `rival_hurt`) and intents are in `combat.json`. The name key (`my_enemy_smuggler`) and any other
text key go in your own `Localization/*.csv`.

Night Expeditions' intents pick one of the enemy's `attacks`: a heavy blow prefers one tagged `heavy`, an aimed shot one tagged
`single_shot`, and when none has the tag any of them will do. The line shown is the attack's `hit` or `miss` key (a heavy blow or aimed shot that lands, and a
miss into cover, get Night Expeditions' own line instead). Night Expeditions'
line looks the key up in Night Expeditions' pack unless it names one, so write `"my_mod:my_smuggler_hit"`. The sound follows the
tags: `full_auto` a burst; `projectile`, `beam` or `spray` a shot; then on a hit `cut` a slash and `blunt` a punch, on a
miss a whoosh (a hammer smash for a `heavy` blunt blow); anything else a thud on a hit and nothing on a miss. The
attack's own `sound`, `hit_sound` or `miss_sound` comes before all of that. An enemy without `attacks` uses the lines
`{id}_hit_0`, `{id}_hit_1`, `{id}_miss_0` and `{id}_miss_1`. See Expedition Framework's Combat documentation (`Attacks`).

Each area's pools, in `areas.json`:

| Pool | Holds | Picked for |
|---|---|---|
| `fights` | Encounters | A room's fight |
| `bosses` | Enemies | The final room, and the boss rumour on the map |
| `events` | Events | A room's event, and the room tips on the map |
| `set_pieces` (Sump only) | Rooms | The night's one set-piece floor; `sump_plain` is the entry for "none" |
| `word_security`, `word_black`, `word_lower` | Events | The room a [city card](reputation.md) puts on the way |

## Adding a room event

An event goes in the same way: define it in your pack and add it to an area's `events` pool.
Expedition Framework's Rooms and events and Actions documentation describe the format, and Night Expeditions' `events.json`
has twelve room-pool events to copy from (`locker` is a short one), alongside seven internal follow-up scenes.

```json
"patch": [
  { "target": "night_expeditions:areas.ne_foundry", "add": { "pools.events": ["my_mod:furnace"] } }
]
```

The `events` and `bosses` pools also feed the map's cards, and those cards build their text keys from the id that was
picked:

- an event in `events` needs `ne_forecast_<id>_name`, `ne_forecast_<id>_title`, `ne_forecast_<id>_desc` and
  `ne_forecast_<id>_help`, and with Zoh Framework a [rumour line](rumours.md) for customers to say;
- a boss in `bosses` needs `<id>_intro`, `<id>_rumor`, a name for the boss card's title, and its `texts.weak` keys
  (`<weak>_tell`, `<weak>_hit`, `<weak>_lost`) if it uses `read_boss`.

Those keys are built while the game runs, so lint does not check them. After adding an event or a boss, look at that
area's map cards over several days to see its lines show. An encounter in `fights` has no card and needs none of this.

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
| A check or a formula: `sneak_dc`, `home_dc`, `flee_dc`, `bribe`, `bait_dc`, the rush refund `melee_reach` | `values.NAME` (`rules.json`) |
| The melee die and hit bonus, for every pack | `expedition_framework:values.melee_sides` and `melee_bonus` |
| An area's length, hazard, search difficulty, loot tier or jackpot | `areas.ne_sump`, `areas.ne_annex`, `areas.ne_foundry`, under `vars` |
| An enemy's health, defense, damage, bribe or drops | `enemies.ne_enemy_NAME` |
| Who fights together, and from which room on | `encounters.NAME` (`areas.json`) |
| What the player can always do | `kits.night` (`kit.json`) and `kits.fighting` (`combat.json`) |
| A status such as `bleeding` or `sick` | `statuses.NAME` (`rules.json`) |

An area that changes its `floors` should set its `intel_max` with it: half the rooms, rounded down, where the rooms are
the floors plus the final room.

To add a kit to every area, as in the last line above, define the kit in your pack: its actions then show beside
Night Expeditions' own in all three places.

## A new destination

An area in your own pack can build on the template the three share:

```json
"areas": {
  "my_docks": {
    "extends": "night_expeditions:night_area",
    "title": "my_docks_title",
    "unlocked_by": "night_expeditions:ne_foundry",
    "vars": { "floors": 5, "hazard_dc": 12, "hazard_die": 6, "search_dc": 9, "loot_tier": 2, "tip": 80,
              "jackpot": 1200, "area_no": 4 },
    "pools": {
      "fights": ["dock_guard"],
      "bosses": ["my_enemy_harbourmaster"],
      "events": ["night_expeditions:locker", "night_expeditions:peddler"],
      "word_security": [], "word_black": [], "word_lower": []
    }
  }
}
```

This is the largest step and the least certain one. `ne_foundry` in `areas.json` is the model: an area needs every
var and every pool the template's rooms and intel read, and the template's rooms, kits and text keys are Night Expeditions', so
they resolve inside Night Expeditions rather than in your pack. Expect to work through lint's reports. `area_no` is what
`memory.rep_last_area` stores (1 Sump, 2 Annex, 3 Foundry), and the turf vars (`turf_lower`, `turf_security`,
`turf_upper`) and `rival_turf` decide whether [the city hears](reputation.md) more easily here and whether
[Kade](rival.md) can turn up. Extending a template replaces whole keys with no deep merge: giving your area its own
`intel` or `texts` drops the template's.

## Text

Your pack's text keys are looked up in your mod's `Localization/*.csv`; Night Expeditions' are written
`night_expeditions:ne_key`. Text is not a patchable kind, so a mod cannot reword Night Expeditions' lines through `patch`.
It can point a definition at its own key instead:

```json
{ "target": "night_expeditions:events.locker", "set": { "text": "my_mod:my_locker_intro" } }
```

## Memory

Night Expeditions keeps its save memory under its own pack: the ledger totals (`memory.ledger_*`), Kade (`memory.rival_*`) and the
weekly reputation budget (`memory.rep_*`), each listed on its page. Another pack reads them as
`memory.night_expeditions.NAME`. They can be read but not written from another pack, and they read 0 when Night Expeditions is not installed.

## Checking it

From the framework's source folder:

```bash
dotnet run -c Release --project tools/EfSim -- lint ../MyMod --strict --mod night_expeditions
```

Lint loads only the framework and your pack. `--mod night_expeditions` makes it read the files that require
Night Expeditions, but it checks them against nothing from Night Expeditions, so it finds mistakes in your own definitions and none in your
patches. The patches are checked when the game loads them, and the rule there is strict: if any patch of yours would
leave a problem anywhere, all your patches are dropped and your pack adds no areas, while Night Expeditions loads as written. After
enabling your mod, read `Player.log` for the framework's report before judging anything by play.

To see what a change does to the odds, apply it to a copy of Night Expeditions and run the copy through `ef-sim` as in
[Testing](testing.md); [Balance](balance.md) has the numbers to compare against.
