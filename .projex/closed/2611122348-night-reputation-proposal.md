# Night Reputation: NER Nights Answer to the City's Factions

> **Status:** Complete (Accepted)
> **Author:** Claude Opus 5.5
> **Parent:** User
> **Related Projex:** 2611130143-night-reputation-plan.md | 2611130143-night-reputation-walkthrough.md | 2611132234-night-reputation-reads-plan.md | 2611132234-night-reputation-reads-walkthrough.md | 2611122249-night-ledger-sprint.md | 2611120240-content-expansion-synthesis-eval.md | 2611120214-room-events-npcs-narrative-imagine.md

---

## Summary

The framework can now read (`game.rep.FACTION`) and change (`reputation` effect) the game's faction reputation. Proposed: NER nights *settle* into reputation at night end through the Ledger (a few points per faction, capped per night, one night-log line each). Each faction only hears with some chance ("word gets around": noise and home turf raise it). Gains are throttled by a weekly per-faction budget kept in pack memory, so nights can't be farmed; losses are not throttled. A small set of NER scenes *reads* reputation, so the city's opinion of you shows up underground. At reputation 0 everything plays exactly as today, which keeps the balance table intact. Recommended: Option C (ledger settles + a few reads), built after the ledger sprint closes.

---

## Reputation Scale (revised 2026-11-12, user correction)

The first draft thought in whole points. The game doesn't:
- `StoreReputation.amount` is a `double`. `GetReputation()` truncates it to the whole number the reputation screen shows, and `GetReputationExact()` returns the double.
- **Trades** move reputation by `value / 400` (`REP_TRADE_DIVISOR`): a 200-credit sale is **+0.5**. That's the everyday drift (what the "Reputation Pop" mod shows).
- **Client events** move whole points: ±1, −3, −4, −5, +3; a story beat +15. Those are the big swings.
- Game-side modifiers apply inside `StoreReputation.ModReputation(double)`: Blabbermouth halves black market and revolution gains, Sycophant ×1.25 upper level gains, and **black market losses are doubled**.

**Framework gap:** `reputation`'s `value` is an `int`, and `GameBridge.Reputation(string, int)` calls `ModReputation(faction, int)`. So a pack can't give +0.5. `game.rep.FACTION` reads the truncated int: fine for thresholds like ≥ 50, blind to fractions. Fix needed in the framework before this ships:
- `reputation.value` accepts a decimal (or hundredths, `"value_x100": 50`; the expression language is integer-only), and passes it as a `double` to `StoreReputation.ModReputation(double)` for the faction, keeping the wild-favor and log behaviour;
- optionally `game.rep_exact.FACTION` in hundredths, for anti-farming math that needs fractions.

**Numbers below are on the trade scale:** a night is worth about a few good trades, never a client event.

---

## Problem Statement

### Current State

- Framework `main` @ `06308ba`: `game.rep.{lower_level, upper_level, security, black_market, revolution, cartel}` (−200..200; cartel only on the drug-dealer start, else 0). The `{"reputation": {"faction", "value", "night_log"?, "color"?, "quiet"?}}` effect scales by the game's difficulty gain/loss rates, logs the game's own gained/lost line, and shows no popup. ef-sim: `game` seeds `"rep.security": -40`, and changes stay in a per-run copy.
- In vanilla, reputation is a big lever. Each faction carries perks (`StoreReputation.perks`), trade prices with that faction's customers (`REP_TRADE_DIVISOR`), and security report penalties and vandalism. 10 points is a big swing; 2–3 is small.
- NER touches no reputation. Its nights are sealed off from the store game: what you do in the Sump, Annex or Foundry never reaches the city.
- The ledger sprint (`2611122249-night-ledger-sprint.md`) is building per-run `run.ledger_{mercy,greed,noise,debts}` (done, iteration 1), carried `memory.ledger_*` totals (iteration 2, planning), and a rival.

### Gap / Need / Opportunity

- **No consequence:** robbing the peddler, sparing a starving stranger, or kicking down the security annex's doors costs nothing outside the night. Reputation is the game's own currency for "who you are in this city". NER can spend it.
- **No context:** the city's view of you can't color the night. A known black-market regular could get better peddler terms. Someone security hates could find the Annex's rogue enforcers less willing to talk.
- **Ledger fit:** the ledger already counts mercy, greed, noise and debts. Settling those into factions at night end is the natural "the city heard about it" step, and it reuses work in flight.

### Why Now?

The framework surface landed today (`06308ba`). The ledger counters exist, so the hard part (counting the right choices) is done. Choosing the mapping now also lets the sprint's rival piece be designed with factions in mind.

---

## Proposed Change

### Overview

Map NER's places and people onto the game's factions, then wire two directions:

**Who's who (proposed mapping; needs your check against the game's lore):**

| NER thing | Faction | Why |
|---|---|---|
| Sump strangers, scavs, the starving, claimants | `lower_level` | The flooded underlevel is the lower city's back yard |
| Peddler (`ne_enemy_peddler`), cart, haggling, fencing | `black_market` | Trades off-books at night |
| Annex Nine (old security annex), rogue enforcers, riot captain, lockdown | `security` | It's their building and their deserters |
| Foundry (dead ore smelter), foreman, crane operator | `upper_level` | Owners of the dead plant |
| Foundry slag leader / squatter crews | `revolution` | Workers who took the plant back |
| (none) | `cartel` | Leave out; it only exists on one start |

**Writes (night → city):** settle once at `run_end`, never per kill.
- **mercy** → `lower_level` + (Sump/Annex mercy) ; **greed** → `lower_level` − when it came from robbing people (stranger rob, surrender finish), not from slot pulls.
- **debts** → `black_market` + (deals on their terms); **robbing the peddler** → `black_market` −, a big one.
- **noise** (alarm) in Annex → `security` −; clearing the Annex boss → `security` + ("you cleaned up their mess").
- Foundry boss outcome → `upper_level` + / `revolution` −, or the reverse if a spare/parley path exists later.
- **Amounts (trade scale):** a typical settlement is **+0.25 to +0.75** (one to three ordinary sales' worth). Robbing the peddler is **−1.0** (the game doubles black market losses, so −2.0 effective). Clearing the Annex boss is +0.5 security.
- **Cap:** at most **±1.5** per faction per night, well under a single client event (±3–5).
- **Log:** one line per faction that moved, in NER's voice through the effect's `night_log` override ("Word gets around the underlevel. (+0.5)").

**Word gets around (chance, not certainty).** A faction only hears about a night with some chance. Each faction that has a pending change rolls once at `run_end`:
- **Base:** 40%.
- **Witnesses:** +5% per point of the night's `noise` (alarm), up to +30%. Quiet nights mostly go unheard.
- **Home turf:** +15% when the faction owns the area (security in the Annex, lower level in the Sump, upper level / revolution in the Foundry); the peddler's own business is +20% for `black_market`.
- **Clamp:** 10%–90%. Nothing is certain, and nothing is impossible.
- **Amount** is rolled too: the counter-derived amount ×0.75–1.25, before the cap, so two similar nights don't read identically.
- **When unheard:** nothing changes and nothing is logged, or optionally a quiet line, "Nobody saw. This time." (open question). The pending change is not kept for later. A night either reaches the city or it doesn't.

**Anti-farming (gains only; losses are never throttled, so consequences stay real):**
1. **Weekly budget:** each faction has a gain budget per 7 game days, e.g. **+2.0**. Pack memory tracks it in hundredths, since memory is integer: `memory.rep_week` (= `game.day / 7` when last written) and `memory.rep_gain_<faction>` (gain so far that week ×100, reset when the week changes). Once the budget is spent, that faction's gains stop until next week. Losses still apply.
2. **Fading interest:** each gain this week also lowers that faction's hear-chance by 10%. The second good deed in a week is less likely to be noticed than the first.
3. **Something real must have happened:** a gain needs its source, not just a cleared night. Mercy needs someone spared or helped, and `security` + needs the Annex boss actually beaten, not just survived. Re-running the Sump without meeting anyone gives nothing.
4. **Ceiling:** NER gains stop at reputation +100. Above that, a faction's opinion is the store game's business. NER can still lower it.
5. **Same place, same story:** clearing the same area on consecutive nights halves the gain chance (`memory.rep_last_area`).

Together: a dedicated farmer gets at most ~+2.0 per faction per week, about what a few days of trading gives and below one client event, at a falling chance, and it needs real encounters. Normal play mostly gets an occasional +0.25–0.75 and the rare painful loss.

**Reads (city → night):** each read is neutral at 0, so the sim's default (all reputation 0) plays exactly as today.
- Peddler: `black_market ≥ 50` adds a better-terms line or price; `≤ −50` the peddler won't trade (or charges more).
- Stranger: `lower_level ≥ 50` adds an "I know you" variant that trades a hint instead of begging.
- Annex enforcers: `security ≥ 50` adds a talk-down choice (`check`) to a rogue enforcer fight; `≤ −50` makes the patrol event start hostile.
- Intel/map: a forecast line when a faction is very high or low ("Security is sweeping the annex tonight").

### Approach Options

#### Option A: Settle only (writes)
- **Description:** ledger counters plus a few named events settle into reputation at `run_end`. NER reads nothing.
- **Pros:** smallest; no balance risk at all; the table is unaffected because the sim ignores writes.
- **Cons:** one-way. The city reacts to the night, but the night never reacts to the city. You'll only see it in the store.
- **Effort:** small: one `ledger_settle` effect plus ~10 text keys (en and zh).

#### Option B: Read only (context)
- **Description:** NER scenes read `game.rep.*` (peddler terms, stranger variant, enforcer talk-down, forecast), but nothing is written.
- **Pros:** the store game finally matters underground; no risk to the player's vanilla reputation.
- **Cons:** reputation is built purely by the store game, so NER choices still have no outside consequence.
- **Effort:** medium: 4–5 scenes, new choices, text; sim rows seeding `rep.*` at both extremes.

#### Option C: Settle + a few reads (recommended)
- **Description:** A's settlement plus B's reads, limited at first to the peddler and the Annex enforcers, where the mapping is least debatable.
- **Pros:** a full loop: rob the peddler and the black market remembers, so next week the peddler won't deal. It reuses the ledger. Each read is neutral at 0, so the base balance table holds.
- **Cons:** the most text and sim rows; the mapping has to be right, or it feels arbitrary.
- **Effort:** medium; about two sprint iterations after the ledger sprint.

### Recommended Approach

Option C, staged: (1) settlement through the ledger with the per-night cap, (2) peddler and Annex reads, (3) stranger and forecast reads if (1)–(2) feel right in-game. Start after the ledger sprint closes, since it builds on the same `run_end` and `ledger_*` names. The rival could also get a faction (for example a security deserter) so it ties in.

---

## Impact Analysis

### Affected Areas
- `ExpeditionFramework/kit.json` (`run_end`): settle effect after the ledger lines.
- `ExpeditionFramework/rules.json`: `ledger_settle` named effect; maybe per-area faction tags as vars.
- `ExpeditionFramework/events.json`: peddler terms/refusal, patrol start, stranger variant.
- `ExpeditionFramework/combat.json` / `enemies.json`: enforcer talk-down choice.
- `Localization/en.csv`, `zh.csv`: settlement lines and new scene text.
- `sim.json`: rows with `game: {"rep.black_market": 80}` and `-80`, `rep.security` similar, so every read branch gets offered.
- `README.md`: a "Reputation" section and a "Differences from the original" entry (the original NE had no reputation).

### Dependencies
- Framework `06308ba` (done). The ledger sprint's `run.ledger_*` (done) and `run_end` shape (iteration 2 in flight).
- Not verified in-game: the framework's reputation bridge itself is untested in the game.

### Risks
| Risk | Likelihood | Impact | Mitigation |
|------|------------|--------|------------|
| NER nights farm reputation (repeat the Sump for +lower_level) | Med | High: unbalances the vanilla perks | Weekly gain budget per faction in `memory.`; fading hear-chance; gains need a real source; +100 ceiling; repeat-area halving (§ Anti-farming) |
| The hear-chance rolls shift the balance table | High | Low | The rolls draw from the run's random at `run_end`, which ef-sim shares across a row's runs, so later runs in a row play differently. The table moves by noise only, and the ±1-point gate should still hold; confirm with a 4000-run compare. If it doesn't hold, ask the framework for a separate random stream (or a `chance` that draws from `game.roll_luck`-style game randomness) |
| Players feel cheated when a big act "didn't count" | Med | Low | Optional "Nobody saw. This time." line; home-turf and noise bonuses make outcomes feel earned |
| Faction mapping feels wrong against game lore | Med | Med | You confirm the mapping before planning; the mapping lives in one effect, so it's easy to remap |
| Reads change the balance table | Low | Med | Every read is neutral at rep 0 (the sim default); seeded rows go after the existing rows |
| Players with no rep context see "Reputation lost" lines they don't understand | Low | Low | NER's own `night_log` text says why ("The peddler's friends heard what you did.") |
| Difficulty scaling makes the cap uneven | Low | Low | The cap applies before scaling; document that the game scales it |

### Breaking Changes
None for packs or saves. Players' vanilla reputation starts moving from NER nights. That's a gameplay change and goes in README "Differences from the original".

---

## Open Questions

- [x] Is the faction mapping right for this game's lore? The user confirmed it on 2026-11-12.
- [x] Should the impact always happen? No, per the user (2026-11-12): it's a per-faction hear-chance (§ Word gets around).
- [x] Limit farming? Yes, per the user (2026-11-12): proposed in § Anti-farming.
- [x] Should a night be able to *lose* reputation, or only gain it? Losses make choices real, but surprise players. The anti-farming design assumes losses exist and are never throttled.
- [x] What per-night cap and weekly budget? ±1.5 per night and +2.0 per week per faction are proposed. For scale: a 200-credit trade is +0.5, a client event ±3–5.
- [x] Framework: decimal `reputation.value` (`double` into `StoreReputation.ModReputation`), and `game.rep_exact` in hundredths. Needed before this can ship.
- [x] Hear-chance numbers: 40% base, +5%/noise, +15% home turf, 10–90% clamp. Do they feel right?
- [x] Should an unheard night say so ("Nobody saw. This time."), or stay silent?
- [x] Should high or low reputation ever lock content (the peddler refusing to trade), or only change terms and text?
- [x] Ship as part of NER, or as an opt-in toggle (an `include` with a setting) for players who don't want NER touching their store reputation?

Resolution (2026-11-13): accepted via orchestration; built as Option C stages 1+2 in `2611130143-night-reputation-plan.md` (squash `7938963`). Framework decimal support landed in ExpeditionFramework `bdf3b12`. The other items were settled by the plan's assumptions A1–A11, which the user has not yet confirmed: losses exist and are never throttled (but must be heard); cap ±1.5/night, gain budget +2.0/week; hear-chance as proposed, fading gains only; unheard nights stay silent; reputation never locks content; ships in NER with no toggle. Stage 3 (stranger and forecast reads) was not built; it is deferred. Change any of these by revising the plan's follow-ups in `2611130143-night-reputation-walkthrough.md`.

---

## Next Steps

If accepted:
1. Confirm the mapping and cap; record them here and set Status to Complete (Accepted).
2. After the ledger sprint closes, sprint it with the same strategy: settlement → peddler and Annex reads → stranger and forecast.
3. Playtest in-game once both mods are redeployed: the reputation bridge and the settlement lines.

---

## Appendix

### Research / References
- Framework README § `game.rep.FACTION`, § `reputation` effect, § ef-sim `game`.
- Game: `StoreReputation` (perks, `REP_TRADE_DIVISOR = 400`, `currentReportPenalty`, `repLossMultiplier`), faction ids `FACTION_LOWER_LEVEL` … `FACTION_CARTEL` (also `TOURIST`, `CHURCH`, which the framework doesn't expose).
- `2611120214-room-events-npcs-narrative-imagine.md`: Tithe/standing and the stranger returning; `2611120240-content-expansion-synthesis-eval.md`: the mercy/memory substrate.

### Alternatives Considered
- **Per-kill reputation** (every enforcer killed −1 security): noisy, farmable, and spams the night log. Rejected for a one-time settlement at night end.
- **NER's own faction meters in `memory.*`**: duplicates the game's system and the store never sees them. Rejected now that the framework exposes the real thing.
- **Tourist / church factions:** the framework doesn't expose them, and NER has no natural fit.
