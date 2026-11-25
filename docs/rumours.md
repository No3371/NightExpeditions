# Customer rumors

[All docs](README.md)

## How customer rumors work

With **Zoh Framework** enabled, all of the areas' map cards (boss rumors, room tips, and the standing cards of
[The city hears](reputation.md)) come from people instead of appearing automatically at the start of the day. A regular
customer you have traded with mentions one rumor — either after the finished deal, or on the way out when you send them
away with business still open — and that card appears on the area's map card from that moment.

- A customer you make no deal with says nothing.
- Every intel slot in `ExpeditionFramework/areas.json` is marked `told`, so on a day nobody passes anything on, nothing
  shows on the map.
- Each customer talks at most once a day, and roughly 30 in 100 eligible customers you trade with pass on a rumor.
- The framework never hands out more cards than the day's roll would have: each slot's own odds act as its daily budget
  and `intel_max` still caps each area. A quiet shop day simply reveals fewer cards.

Without Zoh Framework nothing changes: cards roll automatically at the start of the day as described in
[The city hears](reputation.md). Zoh Framework is optional and not a prerequisite; it discovers the story automatically
from `ZohFramework/main.zoh`.

## Configuring and extending

### Adjusting when customers talk (`at` map)

When customers talk, and how often, is controlled by the `at` map in the header of `ZohFramework/main.zoh`:

```zoh
smalltalk: { "at": { "done_after_deal": 30, "dismiss_after_deal": 30 } };
```

Each key names a moment of the visit and its value is the percent chance (0 to 100) that a customer reaching that moment
passes on a rumor:

- `done_after_deal` runs `@smalltalk_done` at the customer's goodbye, only if a deal was made.
- `dismiss_after_deal` runs `@smalltalk_dismiss` when you send the customer away, only if a deal was made.
- Because a visit with a deal ends through one or the other, setting both to `30` means about 30% of deal customers
  talk.
- Setting a moment to `0` (or omitting it) disables it.
- To let rumors arrive without requiring a deal, use the plain moment names instead — for example
  `{ "arrive": 10, "done": 30, "dismiss": 30 }`. The five valid names are `arrive`, `done`, `dismiss`,
  `done_after_deal`, and `dismiss_after_deal` (listing both `done` and `done_after_deal` makes the second redundant and
  causes Zoh Framework to warn).

Editing the `at` map is all that is required: `@smalltalk_arrive` and its five lead-ins are already in place and simply
stay unused while `arrive` is omitted.

### Localization keys and adding lead-ins

The text lines live in `Localization/*.csv` under `# Customer rumours`:

- **Rumor lines:** One per card, formatted `rumour_<area>_<slot>_<pick>` (the peddler the street talks about and the
  peddler asking after you are separate cards). Every new pool entry needs its rumor line in all three languages.
- **Lead-in lines:** Spoken before the rumor, picked randomly from `rumour_lead_<moment>_1` through `_5` (where
  `<moment>` is `arrive`, `done`, or `dismiss`).

For adding or removing lead-ins and verifying localization key parity with `tools/rumour_keys.py`, see
[Testing](testing.md#customer-rumor-key-check-toolsrumour_keyspy).
