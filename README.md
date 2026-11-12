# Night Expeditions Reborn

Night Expeditions rebuilt as data on the [Expedition Framework](../ExpeditionFramework/README.md). Everything that makes
it Night Expeditions is in `ExpeditionFramework/*.json` and `Localization/`. `src/ModEntry.cs` is an empty IMod class, there only
because the game lists a mod only if it ships a DLL with one. `dotnet build -c Release` builds it and installs the mod.

Status: 0.1.0. The content loads and plays in the simulator. It has not been played in the game.

The original Night Expeditions mod is separate and unchanged. Both add the same three destinations, so enable only one.

## Files

| File | Contents |
|---|---|
| `ExpeditionFramework/main.json` | Lists the other files and the debug panel's test kit |
| `rules.json` | Item groups, shared values and effects, statuses |
| `kit.json` | What you can always do: press on, search, heal, reload, head home |
| `combat.json` | Fighting: attacks, enemy intents and behaviors |
| `enemies.json` | The 22 enemies, including each boss's weak point |
| `loot.json` | Loot tables |
| `events.json` | Room events and the peddler |
| `areas.json` | Rooms, encounters, the shared area template, and the Sump, Annex and Foundry |

## Testing

From the `ExpeditionFramework` folder:

```bash
dotnet run -c Release --project tools/EfSim -- run ../NightExpeditionsReborn --runs 4000
```

`ef-sim` reads this pack's `sim.json`: the kits, the careful and greedy (boss-pushing) players, and which area, kit and
player combinations to play. It loads the pack through the real loader, fails on any missing text key, plays every
row, and checks that each listed option gets offered, plus the packing and Gunsmith loot cases. Use at least the
default 2000 runs: with few runs, a rare option can go unoffered by chance. The simulator rolls luck at 50%; in the
game it's usually 0 to 15%.

In the game, the debug panel's Modding category has a test kit and an unlock for each locked area.

## Balance against the original

Percent of runs, from 4000 simulated runs per row. The original's numbers are from its README. Each simulated player
brings 8 to 16 rounds: SMG and shotgun 4 ammo items, handmade gun 3, at 4 rounds an item.

| Area and gun | Careful KO | Careful clear | Pushing KO | Pushing clear | Original (same order) |
|---|---|---|---|---|---|
| Sump, SMG | 2 | 92 | 2 | 97 | 2, 91, 3, 96 |
| Sump, handmade | 7 | 42.5 | 21 | 62 | 9, 36, 23, 58 |
| Annex, SMG | 15 | 41 | 30 | 53 | 14, 40, 30, 54 |
| Annex, shotgun | 13 | 46 | 25.5 | 61 | 13, 44, 25, 62 |
| Annex, handmade | 18 | 3.5 | 47 | 5.5 | 21, 2, 49, 3 |
| Foundry, SMG | 20.5 | 32 | 37.5 | 45 | 19, 32, 35, 47 |
| Foundry, shotgun | 17 | 39 | 30 | 56 | 17, 39, 30, 56 |

The Sump with a handmade gun is somewhat easier than the original. Other rows are within a few points.

## Differences from the original

- The peddler's unreachable buy and haggle branches are gone.
- The arms loot table's weights are doubled to whole numbers. The odds are the same.
- The status line's "spare mags" counts all ammo carried.
- Each ammo item is worth 4 rounds in any gun, and a reload takes as many rounds as fit (the original: one item
  refilled any gun). A partly used item stays in the bag and is drawn from first. Topping up keeps the rounds already
  loaded; only changing ammo type dumps them.
- Getting knocked out loses each carried piece with 10% per grid cell it takes up, up to 90% (the original: 50% each).
- A shot from a gun with no playable sound always falls back to the pistol sound.
- Only a weapon is needed to set out: a blade, or a gun with ammo that fits it. Medicine is optional, like any other
  tool (the original: a gun, ammo and medicine, all in a backpack).
- Enemies in a room can spot you first and attack before you act: 10%, plus 2% per point of alarm. In the original
  every fight room opened with a standoff, so the player almost always struck first.
- Coming home at half health or less risks a minor wound (the original: a third). The health bar turns red at the same point.
- The boss jackpot is lower (Sump 200, Annex 600, Foundry 1000; the original: 300, 1000, 1500) and is rolled between
  50% and 150% of that, instead of always paying it in full.
- A gun tagged `non_lethal` fires soft rounds whatever it is loaded with. With Gunsmith Expansion installed, that is its
  less-lethal pistol and riot gun, even after the conversion kit, which data can't see.
- With Gunsmith Expansion installed, its loot joins the tables in `loot.json`: reload and steel ammo in supplies and
  scavenger and enforcer drops, its ammo, parts and weapon crates in drops and the arms table, and a rare collector crate
  from the Foundry bosses. Crates open at home with Gunsmith's own odds. Without Gunsmith these entries never roll.
