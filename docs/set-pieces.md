# Set pieces

[All docs](README.md)

> [!NOTE]
> **Spoilers:** This page reveals the Sump's hidden special floors and how they interact with map cards.

About one night in three, one floor of the Sump is a set piece instead of a normal room roll: the second, third, or
fourth floor (never the first), and at most one per night. The map never hints at them. Only the Sump has set pieces
(`ne_sump` layout and `set_pieces` pool in `ExpeditionFramework/areas.json`).

| Set piece | Effect | Notes |
|---|---|---|
| **Dry ledge** | Takes 2 off the alarm and gives 1 search, but adds +2 to the next plain floor's room roll because the water carries sound ahead. | On the last floor before the boss it is a plain rest (the boss room never rolls the floor table). |
| **Rising water** | Triggers the Sump's hazard at +1 DC; clearing the hazard by 5 or more (a clean roll, modifiers counted: see [Margins](rules.md#margins)) grants 1 search. | Uses the area's hazard die and bleeding-on-1 rule (see [Core rules](rules.md)). |
| **Rat warren** | Immediate fight that skips the standoff (rats, or rats and a scav from the third room on), followed by 2 searches of their hoard if you win. | You act first; no ambush turn. |

## Precedence with map cards and carried-over rooms

- **Scheduled forecast room (`forecast_room`)** or **blown-door crowd (`next_hot`):** Takes the floor instead, and that
  night gets no set piece. (The Sump has no blown doors, but with map cards in play, slightly fewer than one night in
  three gets a set piece; see [The city hears](reputation.md).)
- **Late arrival (`late`)** or **peddler's quiet stretch (`next_quiet`):** Waits for the next plain floor rather than
  replacing the set piece.
- **Free searches:** A carried-over free search still lands on a set piece (unless it opens into combat), just as on a
  plain floor.
- **Side passage:** A side passage taken before the set-piece floor replaces the rest of the way, set piece included,
  so that night has none (see [Side passages](side-passages.md)). One already entered stays behind you.
- **Testing:** `ef-sim` pins each Sump set piece individually via `memory.ne_sim_set_piece` (see [Testing](testing.md)).
