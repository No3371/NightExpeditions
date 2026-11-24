# Customer rumours

With [Zoh Framework](../../ZohFramework/README.md) enabled, the map cards of [The city hears](reputation.md) come from people instead of appearing
on their own: a regular customer you have traded with mentions one rumour, after the finished deal or, when you send
them away with business still open, on the way out, and that card is on the area's map card from that moment. A
customer you make no deal with says nothing. Every intel slot in `areas.json` is `told`,
so on a day nobody passes anything on, nothing shows. Each customer talks at most once a day, about 30 in 100 of the
eligible ones you trade with do, and the framework hands out no more cards than the day's roll would have: the slot's
own odds are its daily budget and `intel_max` still caps the area. A day with little trade shows fewer cards.

When customers talk, and how often, is the `at` map in the header of `ZohFramework/main.zoh`:

```zoh
smalltalk: { "at": { "done_after_deal": 30, "dismiss_after_deal": 30 } };
```

Each name is a moment of the visit and its number is the percent chance that a customer who reaches that moment passes
a rumour on there. `done_after_deal` runs `@smalltalk_done` at the customer's goodbye and `dismiss_after_deal` runs
`@smalltalk_dismiss` when you send the customer away, each only if a deal was made with that customer during the
visit. A visit with a deal ends through one or the other, so with both at 30 about 30 in 100 such customers talk.

- To make rumours rarer or more common at one moment, change its number (1 to 100). 0, or leaving the name out, turns
  that moment off.
- To let rumours come at any time, name the plain moments instead, for example
  `{ "arrive": 10, "done": 30, "dismiss": 30 }`. Customers then also open the visit with a rumour, before any
  business, and pass one on when sent away without a deal, so more of the day's rumours get told. The five names are
  `arrive`, `done`, `dismiss`, `done_after_deal` and `dismiss_after_deal`; `done` beside `done_after_deal` makes the
  second pointless and Zoh Framework warns about it.

Editing the map is all it takes: `@smalltalk_arrive` and its five lead-ins stay in place, unused while `arrive` is not
in the map, and `tools/rumour_keys.py` and the in-game self-test read the map. The map needs a Zoh Framework that reads
this shape; an older one does not, and this story's small talk is then off.

Without Zoh Framework, or with an Expedition Framework that does not offer `/ef.rumour`, nothing changes: the cards
roll at the start of the day as described in [The city hears](reputation.md). Zoh Framework is not a prerequisite of this mod; it finds the story by
the file.

The lines are in `Localization/*.csv` under "Customer rumours", one per card: `rumour_<area>_<slot>_<pick>` (the
peddler the street talks about and the peddler asking after you are different cards). Before the rumour the customer
says a lead-in, one of five per moment picked at random: `rumour_lead_<moment>_1` to `_5`, with `arrive`, `done` or
`dismiss` for the moment. A new pool entry needs its line: `python tools/rumour_keys.py` lists what is missing. Another
lead-in needs its line in all three languages, the `/rand 1, 6;` of all three entries in `ZohFramework/main.zoh` raised, and the
count in `tools/rumour_keys.py` and `src/SelfTest.cs`; the script fails when they disagree.
