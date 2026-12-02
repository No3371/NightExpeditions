# Night Expeditions

The shop closes, the shutters come down, and the city you sell to all day is still out there. This mod for Probably
Stolen lets you go and take a look.

At night, three places open on the map. You pack a bag, pick one, and go down room by room. Some rooms have people in
them, and some of those people can be reasoned with. Some have a locker nobody has cracked, or a stranger bleeding in
the dark, or a man with a cart who somehow sells down here. At the bottom there is someone who runs the place, and
whatever they have been sitting on.

Now and then the food thief asks you along on a job at the Commissary stores, on a night of their choosing.

Every room asks the same question: go deeper, or go home with what you have. The bag gets heavier, the place gets
louder, and nothing you found is yours until you carry it back out.

## Where you can go

- **The Sump.** The drowned underbelly beneath the city: warm black water, rats, and the people desperate enough to
  live there. It is where everyone starts, and the water has its own surprises.
- **Annex Nine.** An old security annex still running on emergency power. Looters, drones and enforcers who stopped
  answering to anyone. The armory is still half full, which is why people keep going in. Kill the Precinct's people
  there and it is taped off for a few days.
- **The Foundry.** A smelter that never cooled down after the walkout. The workers who stayed, their machines, their
  dogs, and a strongroom nobody has opened.

Each one opens once you have seen the last through. Each has more than one boss it might be hiding, and you won't know
which until you are standing in front of them, unless someone tells you first.

## What makes a night

- **You don't have to shoot.** Sneak past, pay them off, throw them something they want more than you, or talk them
  down. When it does come to a fight, people who are losing run, call for help, or give up, and what you do with
  someone who gives up is your call.
- **You don't have to kill.** Stun weapons, soft rounds and your own fists leave people breathing. What happens to
  them after that is also your call.
- **Anything can be a weapon, and it shows.** A machete is not a box cutter. A weapon is as good as its size, its
  reach and its make, including the ones other mods add.
- **Some rooms are tight, and you'll usually hear it before you go in.** A pipe that narrows to a crawl leaves no
  room for a long gun or a long blade, and nobody backs off: the pistol and the knife are what work there.
- **Steel yourself before the roll that matters.** The buttons tell you the number to roll on the d20. One point of
  Nerve a night, two with a smoke, turns the next risky roll (running, getting in, searching) into the better of two
  dice. Which roll gets it is up to you.
- **Drugs help, at a price.** Pills, dust and injectors from your shop work down there: a sharper eye, a dulled blow,
  a gamble, a choking cloud, a second wind, a flush. Most wear off, the white stim crashes hard, and smelling salts
  only pull you up once a night.
- **The night remembers how you played it.** Merciful, greedy, loud, in debt: the boss has something to say about
  the kind of person who just walked in, and more to say if you make a habit of it.
- **Someone remembers you.** Sooner or later an enforcer walks away from a fight with you. He has a name, he keeps
  score, and he will find you again.
- **The city hears.** Word of what you did down there gets around, to the people it helped and the people it cost.
  Your standing with them changes how you are met next time, and who is waiting for you.
- **Your customers talk.** With Zoh Framework installed, the people you trade with pass on what they have heard:
  who is holding the bottom of the Annex tonight, what was left behind in the Sump. Listen before you pack.

## Before you go

- Bring a weapon. A blade will do; a gun is no use without rounds that fit it. Some things down there turn rounds
  aside but not a blade, so carry one even with a gun.
- Medicine, a light, something to pry with, something to eat or smoke: none of it is required, and all of it opens
  a door somewhere.
- What your own trade stocks counts too: a chemist's scanner, a fence's keycards, a rancher's rats, a marking pen
  ([Trade tools](docs/rules.md#trade-tools)).
- What your trade knows counts as well: a water merchant reads the water, a chemist the vials and the one who needs a
  dose, a rancher the animals, an aquafarmer the pit and the snapper, a hydroponic farmer the steam and the rot, a fence
  a locker's mark and the peddler's prices, an apprentice the customer in the dark, rock bottom the Sump's own people,
  a gunsmith the guns. Your start, your network upgrade or the trade's guide book makes it yours
  ([Trades](docs/rules.md#trades)).
- Once in a long while a find is a ship's Storage Bay or Machine Bay. It won't go in a bag, so keep a hand free.
- Getting carried out costs you. The bigger the thing you were hauling, the less likely it made the trip back.
- Pack light to run light. What is in your hands and the size of your backpack weigh on running, hiding and getting
  home: a pistol and a satchel slip away more easily, two long guns and a big pack don't. A smoke grenade covers any
  load.
- Noise adds up. The louder the night, the less likely anyone is surprised to see you, and the harder it is to leave
  quietly.
- Limping home hurt can leave a mark that lasts past morning.

## Install

1. Install and enable **Expedition Framework**, a version that reads `game.start` and the network upgrades and has
   area lockdowns (`lockdowns`, see its changelog) or later. This mod needs it.
2. Copy the built `NightExpeditions` folder into the game's `Mods` folder and enable it.

Optional:

- **Zoh Framework** lets customers tell you the night's rumors. Without it, they simply show on the map.
- **Gunsmith Expansion**'s ammo and crates turn up in the loot, and its less-lethal guns and stun weapons work as you would hope.

The text is in English, Japanese and Chinese. Status: 1.0.1, for game version 0.46.

## Documentation

If you would rather know the odds than find them out, every rule and number is documented in [`docs/`](docs/README.md).

> [!NOTE]
> **Spoilers:** The mechanics pages below explain hidden rules, exact odds, save memory keys, and late-run surprises. If you prefer to discover them in play, stop here.

| Doc | Covers |
|---|---|
| [Core rules](docs/rules.md) | Setting out, heading home, first strikes, running, ammo, the jackpot, ship bays, Gunsmith loot |
| [Melee weapons](docs/melee.md) | The framework's melee numbers in Night Expeditions: the rush refund, stun weapons, hit sounds, the weapon table |
| [Drugs and injectors](docs/consumables.md) | What each drug and injector does on a night, and how long it lasts |
| [Non-lethal takedowns](docs/non-lethal.md) | Soft hits, the choice after a fight, making another pack's item non-lethal |
| [Ledger of the Night](docs/ledger.md) | The four counts, what raises them, where they are read back, totals across nights |
| [The city hears](docs/reputation.md) | Reputation changes, the chance a faction hears, standing-gated scenes and map cards |
| [The rival](docs/rival.md) | How a recurring rival forms, returns, and fights, plus save memory |
| [Set pieces](docs/set-pieces.md) | Special floors in the Sump and how they interact with map cards |
| [The Commissary job](docs/commissary.md) | The food thief's offer, the booked night, the five rooms, the guards, the stolen loot, and the cost of being seen |
| [Lockdowns](docs/lockdowns.md) | The Precinct's inquiry and the blackout that shut an area, and the cordon card |
| [Customer rumors](docs/rumours.md) | Telling intel through Zoh small talk, the `at` map, rumor and lead-in lines |

## For modders and developers

All of the content is in `ExpeditionFramework/*.json`, `ZohFramework/main.zoh`, `Localization/` and `Sounds/`. `src/` holds an
`IMod` class (the game lists a mod only if it ships a DLL with one) and the optional debug-panel self-tests, which compile only with `-p:SelfTests=true` (see [In-game self-tests](docs/self-tests.md)).

Close the game before building (the game locks mod DLLs while running):

```powershell
dotnet build -c Release
```

This builds the mod (without self-tests) and installs it to the game's `Mods/NightExpeditions` folder.

### Files

| File | Contents |
|---|---|
| `ExpeditionFramework/main.json` | Lists the other files and the debug panel's test kit |
| `ExpeditionFramework/rules.json` | Item groups, item stats, shared values (the melee rush refund among them) and effects, statuses |
| `ExpeditionFramework/kit.json` | What you can always do: press on, search, heal, reload, head home |
| `ExpeditionFramework/combat.json` | Fighting: attacks, enemy intents and behaviors |
| `ExpeditionFramework/enemies.json` | The 29 enemies, including each boss's weak point and the rival |
| `ExpeditionFramework/loot.json` | Loot tables |
| `ExpeditionFramework/events.json` | Room events and the peddler |
| `ExpeditionFramework/areas.json` | Rooms, encounters, the shared area template, and the Sump, Annex and Foundry |
| `ExpeditionFramework/consumables.json` | Drugs and injectors: what each does when used on a night |
| `ZohFramework/main.zoh` | The Zoh Framework story: ordinary customers pass on the pack's intel as small talk |
| `ZohFramework/customer_lists.txt` | The customers who pass rumors on: the regular customers without the tourists |
| `Localization/*.csv` | Every line of text, in English, Japanese and Chinese |
| `Sounds/*.ogg` | Each area's loops and far-off noises, the sounds of a fight (a suppressed gun's silenced shots among them), a short buzz when a try fails, and a chime when one pays off. The game loads them as `night_expeditions:FILE_NAME`. Not kept in the repo; their sources are in [CREDITS.md](CREDITS.md) |
| `sim.json` | The simulator's kits, players and rows (see [Testing](docs/testing.md)) |
| `tools/` | `matched.py`, `rumour_keys.py` and `zoh_members.py`, the checks beside the pack (see [Testing](docs/testing.md)) |

### Modding, testing, and balance

| Doc | Covers |
|---|---|
| [Extending and patching Night Expeditions](docs/extending.md) | Adding items, loot, enemies, events and areas from another pack, and patching Night Expeditions' numbers |
| [Testing](docs/testing.md) | Running `ef-sim`, what each `sim.json` row checks, `matched.py`, `rumour_keys.py`, `zoh_members.py` |
| [In-game self-tests](docs/self-tests.md) | `-p:SelfTests=true` debug-panel checks for customer rumors and day rolls |
| [Balance](docs/balance.md) | Knock-out and clear rates per area and kit, and the Foundry against the Annex |

For the pack format itself, see Expedition Framework's `docs/`.
