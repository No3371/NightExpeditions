# Customer rumors

[All docs](README.md)

## How customer rumors work

With **Zoh Framework** enabled, all of the areas' map cards (boss rumors, room tips, and the standing cards of
[The city hears](reputation.md)) come from people instead of appearing automatically at the start of the day. A regular
customer who lives on the station and whom you have traded with mentions one rumor — either after the finished deal, or
on the way out when you send them away with business still open — and that card appears on the area's map card from
that moment.

- A customer you make no deal with says nothing.
- Tourists (`cluelessTouristBuyer`, `touristJunkSouvenirBuyer`, `touristWeaponSouvenirBuyer`) never pass a rumor on:
  they are only passing through. Every other regular customer can. Zoh Framework does not roll a tourist for this story
  at all, so a tourist may still talk for another story that day.
- Every intel slot in `ExpeditionFramework/areas.json` is marked `told`, so on a day nobody passes anything on, nothing
  shows on the map.
- The [keypad card](rules.md#keypad-lockers)'s line says the digits: its `{0}` is that area's code for the day,
  filled in by Expedition Framework (the slot's `told_args`). The card it puts on the map then says the code came by
  word of mouth and leaves the digits out, so the conversation is the one place to get them. Needs a Zoh Framework that
  ships `ZohFramework.Api2`; with an older one the line shows `{0}` as written and the card keeps the digits.
- Each customer talks at most once a day, and roughly 30 in 100 eligible customers you trade with pass on a rumor.
- The framework never hands out more cards than the day's roll would have: each slot's own odds act as its daily budget
  and `intel_max` still caps each area. A quiet shop day simply reveals fewer cards.

When the customer talking is the food thief (`foodThief`, the one who says they hit the Commissary), the after-deal
and send-away entries first try the [Commissary job](commissary.md) offer. A rumor is passed on only when no offer
was made, so a talk is either the offer or a rumor, never both.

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

### Who passes rumors on (`customers`)

The same header line says who may pass a rumor on:

```zoh
smalltalk: { "at": { "done_after_deal": 30, "dismiss_after_deal": 30 }, "customers": { "include": ["locals"] } };
```

`locals` is this mod's customer list, defined in `ZohFramework/customer_lists.txt` (Zoh Framework knows it as
`night_expeditions:locals`):

```text
[locals]
base: regular
-cluelessTouristBuyer
-touristJunkSouvenirBuyer
-touristWeaponSouvenirBuyer
```

It starts from Zoh Framework's regular customers (`base: regular`) and removes the three tourists. Zoh Framework rolls a
customer for this story only when the customer is in the list, so a customer left out keeps their one talk of the day
for other stories.

- Who is left out is written in three places that change together: the `-<id>` lines of `[locals]`, `TOURISTS` in
  `tools/rumour_keys.py`, and `Tourists` in `src/SelfTest.cs` (self-test check 28 expects the story's customers to be
  exactly the regular customers minus those). To keep another customer quiet, add a `-<id>` line to `[locals]` and
  the id to `TOURISTS` and `Tourists`; to let the tourists talk again, delete their ids in all three.
- `"except": ["<id>"]` beside `include` leaves customers out in the header itself, and `include` and `except` may also
  name `regular`, another mod's list as `<mod_id>:<name>`, or a customer id.
- A list only narrows: a customer who is not one of Zoh Framework's regular customers never talks, whatever the list says.
- `tools/rumour_keys.py` fails when a tourist is no longer left out (see
  [Testing](testing.md#customer-rumor-key-check-toolsrumour_keyspy)).

Lists, `include` and `except` are described in Zoh Framework's *Regular customers and customer lists* doc. A Zoh Framework
without customer lists loads the story with one `smalltalk: unknown key "customers"; only "at" is read` warning, and
every regular customer, tourists included, passes rumors on.

### Localization keys and adding lead-ins

The text lines live in `Localization/*.csv` under `# Customer rumours`:

- **Rumor lines:** One per card, formatted `rumour_<area>_<slot>_<pick>` (the peddler the street talks about and the
  peddler asking after you are separate cards). Every new pool entry needs its rumor line in all three languages.
- **Lead-in lines:** Spoken before the rumor, picked randomly from `rumour_lead_<moment>_1` through `_5` (where
  `<moment>` is `arrive`, `done`, or `dismiss`).

For adding or removing lead-ins and verifying localization key parity with `tools/rumour_keys.py`, see
[Testing](testing.md#customer-rumor-key-check-toolsrumour_keyspy).
