# The paper

[All docs](README.md)

> [!NOTE]
> **Spoilers:** This page reveals which of the game's news stories change a night and how, the stories your nights
> put in tomorrow's paper and the order they are picked in, and the save keys.

The game's newspaper and Night Expeditions' nights talk both ways. A story the game is running shows as a map card and
changes tonight's run; a night worth reporting puts one story of its own in the next morning's paper. Everything here
reads and writes the game's own news through Expedition Framework (`news(ID)` and the `news` effect); nothing
starts or ends a game story. The text is English only for now: the Japanese and Chinese files carry the English lines
until they are translated.

## The paper's map cards

While one of these stories runs, a card headed **The paper:** shows on the map of the areas it touches, before every
other card. It is not told: with Zoh Framework installed it still shows on the map, since the paper already told you.

| Card | Story (game id) | Shows on |
|---|---|---|
| The paper: treatment plant down | `water_treatment_breakdown`, `scheduled_treatment_maintenance` | The Sump |
| The paper: nutrifruit harvest failed | `badNutrifruitHarvest` | The Sump |
| The paper: no dressings in the city | `medicalSuppliesShortage`, `oxymoreWave` | The Sump, Annex Nine |
| The paper: Precinct evidence locker broken into | `evidenceLockerBreakIn` (the game's day-7 news) | Annex Nine |
| The paper: station-wide blackout | `stationWideBlackout` | Every open area |
| The paper: power rationed | `powerShortage`, `powerPlantMaintenance` | Every open area (the text names the Foundry) |
| The paper: builders buying metal | `construction_project` | Every open area (the text names the Foundry) |

There are three cards, each telling one story a day when several run: the Sump's (`paper_sump`) water, then
hunger, then medicine; the Annex's (`paper_annex`) evidence, then medicine; the city's (`paper_city`) blackout, then
power, then scrap. The cards take a place in the day's card budget (`intel_max`) first, so on the Sump, which shows two cards a
day, a paper card can push out a [city card](reputation.md#standing-map-cards) or a room tip. In a station-wide
blackout the keypad card never shows: the keypads are dead, so there is no code to pass on.

The Foundry-only stories ride the city card because no pool of the template is the Foundry's alone; a card needs a pool
of its area, and the cards borrow `word_lower` (the Sump), `word_security` (the Annex) and `keypad` (all three)
to pick where they show. Their pick is never read.

## What a story does to the night

Each effect reads one value in `ExpeditionFramework/rules.json` (`val.news_water`, `news_dark`, `news_scrap`,
`news_medicine`, `news_hunger`, `news_evidence`), which holds both the story and the area, so an add-on widens a
story by patching one value.

| Story | Where | Tonight |
|---|---|---|
| Water | The Sump | Water finds double (a second `ne_sump_water` entry in the Sump's two find tables, as heavy as the first: weight 30 in `ne_tier0`, 22 in `ne_tier1`). The stranger takes water as a gift: **Share your water**, DC 8 (2 less for the apprentice), the same tip and thanks as medicine |
| Dark (blackout; power rationing in the Foundry) | Every area in a blackout, the Foundry on rationed power | Hiding from a patrol (**Melt into the dark**) is 2 easier. The Sump's and the Foundry's watch offer the hide only while hunting you (security -50 or less); Annex Nine's patrol always does, but the Annex is shut in a blackout |
| Scrap | The Foundry | Scrap metal and ingots double in the deepest finds, and a crew of two looters joins the Foundry's fights from the second floor (weight 20) |
| Medicine | The Sump, Annex Nine | Bandages of all three kinds are half as likely in the supplies table; giving the stranger medicine is 2 easier |
| Hunger | The Sump, the Commissary stores | Luring one off in a standoff (**Lure one off**) is 2 easier; giving the stranger food is 2 easier |
| Evidence (day 7) | Annex Nine | The alarm starts at 2 ("Lamps on every landing..."), set as the security sweep sets it, so it adds no ledger noise. Arms finds gain a second entry (weight 37) carrying the Precinct's heat (stolen 60) |

## The night's story

At the end of a night, after the standing has settled, the night kit files at most one story for the next morning's
paper: the first of these that holds. An ordinary night files nothing. Each story's id is `night_expeditions:ID` to
`news()`, so another pack (or Zoh Framework's customers) can read it while it runs.

| Order | Story (`ID`) | When | Importance | Runs for |
|---|---|---|---:|---|
| 1 | `annex_dead` | A night in Annex Nine killed one of the Precinct's people (the [inquiry](lockdowns.md#the-inquiry)'s rule) | 7 | as long as the inquiry (1 to 3 days) |
| 2 | `commissary_raid` | The Commissary job was seen (a fight, caught, or the alarm at 6) | 6 | 2 days |
| 3 | `boss_down` | One of the nine area bosses went down for the first time in this save | 5 | 2 days |
| 4 | `commissary_short` | The Commissary job went unseen and took stock | 4 | 1 day |
| 5 | `kade` | [Kade](rival.md) walked away again (ran, or was let go) on a night after the one he first appeared | 4 | 1 day |
| 6 | `found_alive` | You were knocked out; the headline names the area | 3 | 1 day |

The Annex story also queues `annex_reopens` (importance 3) for the morning the Annex opens again, the Precinct's notice
rather than a night's story, so it can share a paper with another story of yours. The Commissary story's headline names
a dead guard when there is one.

**The angle.** The Annex, Commissary and boss stories end on one sentence picked from tonight's counts, the first that
holds: a close call (officers dead while security is hunting you: a shopkeeper questioned about ammunition); someone
left alive and nobody killed, or a boss put down softly ("alive and bound"); a loud night (ledger noise 12 or more:
gunfire); a greedy one (greed 3 or more: "stripped to the pipework"); a quiet one (noise 3 or less, not knocked out);
else the Precinct's appeal for information. The counts are the [ledger](ledger.md)'s; no die is rolled.

**Boss stories are first kills only.** A boss's flag (`memory.ne_news_boss_<boss>`) is set at its first defeat,
whether or not its story is printed: on a night that also killed officers in the Annex the Annex story wins and the
boss's first kill is never reported. Side-passage bosses (the trappers, the elites) file nothing.

The paper shows at most four stories, the most important first; the game's own news uses 4 to 9. A story is written in
the language the game is in when the night ends and keeps it.

## Where the people went

While the Precinct's inquiry keeps Annex Nine shut, the Foundry's night watch is at the cordon: the watch post is
empty, its locker unwatched, and you search it once and move on. No talk, no payment, no smoke, no walk to the gate.
A watch hunting you (security -50 or less) is not the night watch and still comes. See
[Lockdowns](lockdowns.md#where-the-people-went).

## Other packs

An area that extends `night_area` shows the paper's cards where its `word_lower`, `word_security` or `keypad` pools
are non-empty, with the Sump's or the Annex's text. Its nights file the stories the night kit reads everywhere (knocked
out, Kade); the area-bound effects read `run.area_no` 1 to 4, so they stay off unless a pack patches the values
([Extending](extending.md)).

## Save keys

| Key | What it is |
|---|---|
| `memory.ne_news_boss_<boss>` | 1 once that boss has gone down in this save (`pump_warden`, `brood_mother`, `sluice_boss`, `lockdown`, `riot_captain`, `drone_swarm`, `foreman`, `crane_operator`, `slag_leader`) |

The stories themselves are the game's, saved with the day; a night quit before sleeping files nothing.

## Testing it

`ef-sim` rows `175–188` ([Testing](testing.md)): each story pinned on a base row (`game.news:ID`), the cards' areas
(`184–187`), and the boss flags over 300 nights (`188`). Tallies `news_story` (the case filed: 1 to 6, 0 for none;
its mean is not a rate) and `watch_pulled`. Numbers in [Balance](balance.md#the-paper).
