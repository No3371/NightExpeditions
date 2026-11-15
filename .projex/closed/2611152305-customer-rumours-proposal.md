# Customer Rumours

> **Status:** Complete (Accepted)
> **Author:** Claude Opus 5.5 (Agent)
> **Parent:** 2611151847-customer-small-talk-intel-proposal.md
> **Related Projex:** 2611152343-customer-rumours-plan.md (the plan) | 2611152343-customer-rumours-walkthrough.md (its walkthrough) | 2611152305-told-intel-and-zoh-verbs-proposal.md (EF: told slots, `/ef.rumour`) | 2611152305-customer-small-talk-proposal.md (ZohFramework: small talk, `uses:`) | 2611140132-ef-ner-capability-boundaries-explore.md

Accepted by the user 2026-11-15 ("split and plan them"). Split from the parent (in ZohFramework's `.projex/closed/`).

---

## Summary

With ZohFramework (ZF) installed, NER's street intel reaches the map through ordinary customers' small talk: a customer mentions a rumour at a random moment of their visit and the card appears. NER stays **data-only**: `told: true` on its intel slots, a `Stories/main.zoh` that uses EF's `/ef.rumour`, and rumour lines in `Localization/`. No C#, no manifest change, no ZF prerequisite. Without ZF, NER plays exactly as today.

---

## Problem Statement

### Current State
- NER intel slots roll and show on the map once a day (EF `IntelCards`), capped by `intel_max`. Cards just appear.
- NER is data-only (`ModEntry` is an empty `IMod` stub).

### Need
- User: intel should come from customers, not appear by itself; with the frameworks linked, telling is the **main** source of intel.

---

## Proposed Change

- **Slots:** `told: true` on NER's street-intel slots (all of them unless a slot is a non-rumour forecast that reads wrong as gossip; the plan lists each slot and its choice).
- **Story** `Stories/main.zoh` (exact ZoH 0.20 header and label forms fixed in the plan):

```zoh
Night Expeditions Reborn
uses: ["expedition_framework"];
smalltalk: {"chance": 60, "at": ["arrive", "done", "dismiss"]};
required_verbs: ["ef.rumour"];
===
@smalltalk_arrive
/ef.rumour; -> *line;
/if *line, is: nothing, /end;;
/converse *line;
```

  - One entry per moment, so the same rumour can come at arrival, after a finished deal, or on dismiss (ZF picks the moment at random: varied timing, user).
  - Moment-specific lead-in lines (a greeting before the rumour at arrival, a parting remark at done/dismiss) so it reads naturally.
  - `chance` set high (telling is the main source); tuned in play against today's cards per day. EF's per-slot budget means a high chance can't produce more cards than today's roll would.
  - `required_verbs` lists `ef.rumour` explicitly; ZF keeps `"*"` strict, and the verb exists only when EF is loaded (it always is for NER).
- **Localization:** `rumour_<pick>` keys for every pick of every told slot (EF's default key template), plus the lead-in lines. Text in NER's existing voice.

---

## Impact Analysis

### Affected Areas
- NER area JSON (intel slots: `told`)
- new `Stories/main.zoh`
- `Localization/` (rumour + lead-in keys)
- README / docs: rumours need ZF; without it intel shows as before

### Dependencies
- **Requires:** EF told slots + `/ef.rumour` (2611152305-told-intel-and-zoh-verbs-proposal.md) and ZF small talk + `uses:` + discovery by file (2611152305-customer-small-talk-proposal.md).
- Plan last, after both framework plans fix the verb and header syntax.

### Risks
| Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|
| Too few talks → fewer cards per day | Med | Med | high `chance`; check in play; EF budget caps the top |
| Rumour key missing for a pick → raw key shown | Med | Low | plan's check lists every pool entry against `Localization/` |
| Verb/header syntax drifts from the framework plans | Med | Low | plan this last, against the landed framework docs |

### Breaking Changes
None. Without ZF (or without EF's provider), told slots show at the roll as today.

---

## Open Questions
None.

---

## Next Steps
Plan in `NightExpeditionsReborn/.projex/` after the ZF and EF plans exist.
