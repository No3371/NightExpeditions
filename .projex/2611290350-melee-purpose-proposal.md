# Melee With a Purpose: When the Blade Beats the Gun

> **Status:** Draft
> **Author:** Claude Fable 5.2 (proposer)
> **Parent:** User
> **Related Projex:** 2611142022-night-set-pieces-proposal.md (set-piece vehicle for tight rooms) | 2611140132-ef-ner-capability-boundaries-explore.md (EF/NE boundary) | 2611270440-ne-content-expansion-a-imagine.md, 2611270430-ne-content-expansion-b-imagine.md (content direction) | closed: 2611251512-ne-uses-ef-melee-model-plan.md (current melee numbers) | closed: 2611290931-melee-weak-sturdy-foes-patch.md (M9 variant shipped) | closed: 2611291649-per-enemy-distance-plan.md + EF 2611291649-enemy-distance-plan.md (Option C core, at the user's request: per-enemy `close`; walkthroughs 2611291649-per-enemy-distance-walkthrough.md, EF 2611291649-enemy-distance-walkthrough.md; reach, flanking, guard still open) | closed: 2611291403-tight-rooms-plan.md (M6 tight rooms shipped, on EF room traits; walkthrough 2611291403-tight-rooms-walkthrough.md)

---

## Summary

Melee in Night Expeditions (NE) is a fallback: the sim bots pick it only when no round is left, and nothing in a fight rewards closing in. This proposal lists 12 additions, ranked by value for effort, that give a blade, a bar or a fist a job a gun does worse: staying quiet, shutting down a shooter, opening armor, fighting in tight rooms, ending a fight without a body, and saving rounds. 10 of the 12 are NE content only (pack JSON + text + sim rows); 2 want a small Expedition Framework (EF) feature and are ranked last.

**Recommendation:** ship in three waves. Wave 1 (M1-M4) makes the existing silence visible and gives melee two tactical jobs at near-zero balance cost to gun rows. Wave 2 (M5-M8) adds weapon traits, tight rooms and non-lethal pressure. Wave 3 (M9-M12) adds new enemies and the EF-backed items.

---

## Ranked Proposals At a Glance

| # | Proposal | Why it beats a gun | Needs | Effort | Balance risk |
|---|---|---|---|---|---|
| M1 | Show the quiet | A swing adds 0 alarm, a shot adds 1. Already true, never shown | NE text + 2 info rows | XS | None |
| M2 | Press the shooter | A swing at a ranged enemy stops it aiming and spoils its shots | NE: 1 status, behavior gates | S | Low (gun rows untouched) |
| M3 | Opening strike | From "Get the drop on them", the first blow is a near-sure, heavy, silent hit | NE: 1 run var | S | Low-Med |
| M4 | Clean kills, clean kit | Melee or soft takedown leaves gear whole; skinning knife dresses animals | NE: drop tweak, loot rows | S | Low (economy) |
| M5 | Weapon traits by tag | cut bleeds, pierce finds gaps, blunt cracks armor, heavy staggers | NE: `swing_hit` params, 1 status | M | Med (all knife rows move) |
| M6 | Tight rooms | No room to aim or fall back; shots ring down the pipe; no rush penalty | NE: 1 run var, area vars | M | Med-High (gun rows move) |
| M7 | Put them down / make them stop | Soft blow on a reeling person drops them; a blade at close makes a hurt one quit | NE: 1 status, 1 action | M | Med (mercy/rep economy) |
| M8 | Blades as tools | Hatchet through a barricade, knife on a snare: a weapon that is also a key | NE: 2-4 event choices | S each | Low |
| M9 | Shield-bearer and heat suit | New people whose kit stops rounds from the front | NE: 2 enemies, lines x3 locales | L | High (pools, matched gate) |
| M10 | Step inside the swing | Riposte a telegraphed heavy blow instead of hiding from it | NE: 1 action | S-M | Med |
| M11 | Read their move (EF) | Actions keyed to the enemy's actual intent, not a mirrored flag | EF: intent read in expressions | M (EF) | None alone |
| M12 | Makeshift weapons break (EF) | Shiv snaps, pipe bends: cheap melee is spent like ammo | EF: item break/consume effect | M (EF) | Low |

Effort: XS < 1 hour of content | S half a day | M 1-2 days with sim rows | L several days with locale lines.

---

## Problem Statement

### Current State

All line numbers: `ExpeditionFramework/*.json` in NE as read 2611290350.

**Range.** One flag for the whole fight: `run.close` (0 far, 1 close). No per-enemy distance.
- Player swing from far = rush: sets `run.close = 1`, says `ne_melee_rush`, and gives the player status `exposed` (defense -1, 1 turn) on every swing, rush or not (`combat.json:47-54`, `rules.json:787`).
- Enemy tagged `melee_style` at far spends a whole turn on intent `charge` (`combat.json:530-536`, behaviors `:574-578`). So rushing a melee enemy gifts it the turn it would have lost.
- `fall_back` reopens distance: d20 + `val.ergo` vs `9 + count_enemies(target.#melee_style)` (`combat.json:323-336`, `rules.json:75`).
- Close raises `flee_dc` by 2 (`rules.json:74`). A gun with firepower > 70 gets +2 damage close and -1 to hit far (`combat.json:29`, `rules.json:80-81`).
- Close changes nothing for a `ranged_style` enemy: `enemy_attack` has no range term (`combat.json:103-137`).

**Melee to-hit and damage.**
- `melee`: d20 + `melee_bonus + val.melee_mod + val.melee_reach` vs `val.defense`, fails on natural 1. `melee_mod = val.sick - (!run.close || run.rushing ? 2 : 0)`; `melee_reach` refunds 1 when rushing with `item.reach >= 6` (`combat.json:251-269`, `rules.json:83-87`).
- Damage `max(1, 1d(melee_sides) x (2 on natural 20) - val.armor)` (`combat.json:66`). Armor comes off every blow in full.
- `gun_butt` (fists or a gun butt, only with no melee weapon in hand): d3, to-hit `melee_mod - 1`, always soft (`combat.json:270-292`).
- Die and bonus come from EF's melee model (size, reach, price, purposes): shiv d3 -1 up to machete d9 +1 (`docs/melee.md`).
- Tags already on the game's weapons from EF `main.json`: `cut`, `pierce`, `blunt`, `heavy`, `energy`, `stun` (EF `docs/combat.md` § Weapon and attack tags). NE reads only `cut` (sound), `stun`, `non_lethal`.

**Guns.**
- `shoot`: -1 round, `alarm` +1 unless `item.suppressed`, 5% wear per shot, jam on natural <= 1/2/3 by reliability (`combat.json:201-243`, `rules.json:79`).
- Damage `val.gun_damage` 1d6+2 up to 2d8+3, less armor unless the round is armor piercing; soft rounds halve and stun 50% (`combat.json:28-45`, `rules.json:82`).
- `aim` adds +3 or +5 to the next shot (`combat.json:293-306`). `cover` gives defense +4 and shot +1 for 2 turns (`rules.json:786`).
- 4 rounds per ammo item; sim kits carry 12-16 rounds (`docs/balance.md`).

**Noise.** `run.alarm` 0-10 (`rules.json:92-95`). It feeds:
- room roll `d20 + alarm / 2` where 14+ is a fight and 11-13 a hazard (`room_table`);
- being jumped: `15 + alarm x 2` percent (`rules.json:255-264`);
- `home_dc` +`alarm / 2` while the boss stands (`rules.json:59`);
- `sneak_dc` and `bait_dc` +`alarm / 2` (`rules.json:67-68`).
A swing adds none. The melee button never says so: `ne_action_melee_info` is "with {0}", while lockers and barricades do show `ne_info_quiet` / `ne_info_loud`.

**Interrupts.** A hit that leaves the target alive staggers it when the hit stuns, or when the target's intent is `interruptible` (`heavy`, `take_aim`, `aimed_shot`, `call_help`) and damage >= 3 (`combat.json:5-16`). Guns clear 3 almost always (1d6+2 minimum 3 before armor); a combat knife against armor 1 clears it 40% of hits.

**People.** Humans at 40% health or less roll `surrender` 10 / `flee` 15 / `call_help` 25 before fighting on (`combat.json:595-617`). A defeat makes each other non-boss human run 10% of the time, 30% when at 60% health or less (`combat.json:441-449`). A soft blow that drops a non-boss human knocks them out for the after-fight choice (`docs/non-lethal.md`).

**Enemies** (`enemies.json`): Sump hp 5-8, armor 0; Annex and Foundry regulars hp 9-16, armor 0-1; bosses hp 18-32, armor 0-2. 12 `ranged_style`, 17 `melee_style`.

**Rough output per turn against an enforcer** (defense 11, armor 1, hp 16), assuming d20 + mod >= dc hits and integer division:

| Weapon | Hit | Avg damage on hit | Per turn | Alarm per attack |
|---|---:|---:|---:|---:|
| Combat knife (close) | 55% | 2.2 | 1.2 | 0 |
| Combat machete (close) | 55% | 4.1 | 2.3 | 0 |
| Handmade pistol (sim kit) | 55% | 4.5 | 2.5 | 1 |
| SMG (sim kit) | 60%, up to 85% aimed | 9.0 | 5.4 | 1 |

**Sim.** Every bot's combat rule is `["shoot", "reload", "melee", "gun_butt", "flee"]` (`sim.json` bots): melee only when no shot and no reload is offered. Knife-only Sump: 17% clear careful, 36% clear pushing with 42% knocked out; knife in the Annex about 5% clear (`docs/balance.md`).

### Gap / Need / Opportunity

- Melee has three real advantages today (silent, no rounds, no jam or wear) and the game shows none of them at the button.
- Closing in costs -2 to hit, -1 defense, +2 flee DC, and buys nothing tactical: a shooter shoots the same at arm's length.
- Armor hurts small dice most, so the weapons that should open a plated enforcer (bar, pipe) are the worst choice against one.
- Weapon identity stops at die and bonus: a crowbar and a cleaver are both "d6 +0". The tags that would tell them apart are already on the items.
- README promises "Anything can be a weapon, and it shows" and "You don't have to kill". Melee is where both can be played without ammo, and "People, not monsters" wants more ways for a fight to end short of a body.

### Why Now?

- The EF melee model landed (2611251512-ne-uses-ef-melee-model-plan.md): every weapon, other mods' included, has numbers. Purpose is the missing half.
- Non-lethal takedowns, the Ledger and reputation already pay out for how a fight ends; melee can feed them with no new systems.
- Side passages seal the player in with `cornered` enemies (+1 attack, +1 defense): rounds run short there, the natural place for a blade to matter.

---

## Proposed Change

### Overview

Give melee jobs along six axes. Each proposal names the mechanic it hangs on, the tone hook, and whether it is NE content or EF.

Design rules held throughout:
1. **Melee wins a situation, not the fight.** No flat buff to dice or to-hit. A gun stays the better answer to an open room.
2. **Guns keep their rows.** Where possible the new effect triggers only from a swing, so the gun-kit sim rows and the Foundry-over-Annex gate do not move.
3. **People get a way out.** Effects that end fights early (bleed to the hurt threshold, pressed, made to stop) are preferred over ones that add damage.
4. **Read tags, never item ids.** Other mods' weapons opt in through `item_stats` tags, as `non_lethal` does now.

### Wave 1: cheap, high value

#### M1. Show the quiet (NE content, XS)

- **What:** `melee` and `gun_butt` info gain `{ "text": "ne_info_quiet", "tone": "good" }`. `shoot` (unsuppressed button) gains `ne_info_loud`; the suppressed button gains `ne_info_quiet`. One sentence in the README "Before you go" list and `docs/rules.md` § Fighting saying a swing makes no noise.
- **Why it beats a gun:** it already does. Five shots to drop an enforcer is +5 alarm: +2 on every later room roll (about 10 points more fights and hazards), +10% to be jumped, +2 on the way home, +2 on every sneak. The player is never told the blade costs none of that.
- **Balance:** none. No rule changes.
- **Sim:** none.

#### M2. Press the shooter (NE content, S)

- **What:** a swing at a `ranged_style` enemy, hit or miss, gives it status `pressed` (2 turns, `stats: { "attack": -2, "pressed": 1 }`). Behaviors `ranged` / `ranged_boss` gate `take_aim` on `!self.pressed`; a pressed enemy already aiming keeps the existing stagger rule. Line on apply: the enemy can't bring the gun round.
- **Way out for them:** `hurt_ranged` adds weight to `flee` while pressed (a shooter with someone on top of them would rather run than reload).
- **Why it beats a gun:** an aimed shot is the worst thing a regular does (+5 to hit, +2 damage). Shooting back trades damage; a blade in their face takes the shot away. Drones and slag bots count too: a drone crowded against a wall can't line up.
- **Why a per-enemy status, not `run.close`:** `run.close` is fight-wide. Keying on it would also weaken every shooter the moment an enforcer charges, which moves all gun rows. `pressed` exists only where a swing put it.
- **Balance:** gun rows untouched (bots shoot first). Knife and `pack_baton` rows get easier against looters, scavs, drones, slag bots, and ranged bosses. Check: rows 11, 12, 21, 22, 29-31, 44, 46, 50-52; `tools/matched.py` gate, since 7 of its 20 pairs are weak kits.
- **Boss guard:** on `#boss`, `pressed` lasts 1 turn or needs a hit, so a ranged boss is not locked out of `take_aim` forever by a d3 fist.

#### M3. Opening strike (NE content, S)

- **What:** `ambush` ("Get the drop on them") sets `run.drop = 1`; the first player action in that fight clears it. While set, `melee` and `gun_butt` skip the rush penalty, get +2 to hit, and roll the die twice keeping the higher (or crit on 18+). A blow that drops a human this way raises the morale-break roll for the others to the 30% tier.
- **Why it beats a gun:** both get the surprised turn, but a first shot wakes the floor (+1 alarm) and the gun gets nothing extra from surprise. The blade's first blow is close to free and likely decisive on Sump-tier health.
- **Tone:** "the first they knew of it" fits terse and grounded; with fists or a baton it is a knockout, which lands in the existing after-fight choice.
- **Balance:** the careful bot always ambushes, then shoots. Gun rows unchanged unless a bot rule is added to swing first. Knife rows improve. Risk: Sump knife pushing goes from 36% clear toward the handmade pistol's 64%; set the bonus with the sim.
- **Variant considered:** a true out-of-fight takedown choice in the standoff (no fight at all on success). Stronger fantasy, but it needs a defeat outside combat to reach the `subdued` list and the kill counters; see Open Questions.

#### M4. Clean kills, clean kit (NE content, S)

- **What (a):** `drop` reads a run flag set by the killing blow: melee or soft takedown adds +15 to `self.drop_chance` for humans ("nothing on them is holed"). Bosses already always drop.
- **What (b):** an animal killed while a `#cut` weapon is carried adds a food item to the carcass (`small_raw_meat` for rats, `raw_meat` for hounds; both already in `item_tags.food`). The skinning knife (d4 +1, weakest real knife) gives one more: its one job.
- **Why it beats a gun:** rounds cost credits and a shot body pays less. Food found this way feeds `feed` and `bait`, the two standoff choices that avoid the next fight.
- **Ammo economy tie-in:** with M1, the status line could show rounds left against rooms left; no rule change, just the same honesty.
- **Balance:** economy only. Check tally `found_items`, `credits_found` on knife rows; make sure the Sump food rate (2 in 14 finds already) does not flood.

### Wave 2: identity and situations

#### M5. Weapon traits by tag (NE content, M)

`swing_hit` already takes `stuns`, `soft`, `cut` from item tags. Add three, all from tags EF already sets:

| Tag | Weapons today | Trait | Job |
|---|---|---|---|
| `cut` | box cutter, skinning knife, machete, cleaver, hatchet, knives, shiv | Hit of 3+ on an unarmored living target starts enemy status `cut_open`: 1 damage at its turn start, 3 turns | Pushes people to the 40% line where they surrender, run or shout. Never on machines |
| `pierce` | shiv, kitchen knife, combat knife | Ignores 1 armor; crit on 19-20 against a staggered or surprised target | Small blades stop bouncing off armor 1 |
| `blunt` | pipe, crowbar, stun baton | Damage of 4+ sets `target.armor_broken` (the stat `weak_hit` already uses); ignores `braced` | Opens enforcers, riot captain, foreman for whatever comes next, guns included |
| `heavy` | crowbar, hatchet, cleaver | Staggers an `interruptible` intent on any hit, not only 3+ | The bar that stops the sledge mid-swing |
| reach >= 6 | crowbar, stun baton, machete | Existing rush refund; plus: an enemy that charges into it is hit first at -2 | Keeps knifers and hounds off |

- **Why it beats a gun:** a gun does one thing at every range. Each trait is something no round does: armor broken for the rest of the fight, a bleed that ends a fight by surrender, a stagger that does not depend on damage.
- **Tone:** bleed must read as a person deciding they have had enough, not a damage-over-time number. Lines per outcome, not per tick.
- **Balance:** medium. Every knife row moves (combat knife gains `pierce`). `blunt` breaking armor also helps guns afterwards: by design, but it means mixed kits improve. Needs new sim kits (crowbar, machete) or the traits are untested. Bleed + morale can chain: cap one `cut_open` per enemy.
- **Other mods:** opt in by tag through `item_stats`, same as `non_lethal`. Document in `docs/melee.md` and `docs/extending.md`.

#### M6. Tight rooms (NE content, M)

- **What:** some fights happen where a gun is a liability: a culvert, a service duct, between the moulds. `room_fight` rolls `run.tight` at an area chance (`vars.tight`, e.g. Sump 25, Annex 15, Foundry 20) and says a line. While `run.tight`:
  - fight starts close; `fall_back` not offered;
  - `aim` capped at +3 and `cover` not offered (nothing to get behind);
  - guns with `val.heavy_gun` or 6+ cells take -2 to hit (no room to shoulder it); pistols unaffected;
  - an unsuppressed shot adds 2 alarm, not 1 (the pipe carries it);
  - `melee_mod` drops the rush penalty; reach >= 6 weapons lose their refund and take -1 (no room to swing a machete either): the knife's room.
- **Why it beats a gun:** it is the one place the short blade is the best tool in the bag, and a pistol the best gun.
- **Existing precedent:** the Sump's rat warren already starts close and skips the standoff (`areas.json` `sump_warren`).
- **Vehicle options:** per-fight roll (above, smallest) | set pieces for the Annex and Foundry per 2611142022-night-set-pieces-proposal.md (one tight set piece each, pinned in `ef-sim` like the Sump's).
- **Balance:** medium-high. Gun rows get harder in every area. Equal chance in the Annex and Foundry keeps the matched gap; unequal chances move it. Bots need a rule "tight and melee offered -> melee" or the sim overstates the cost for a player who would simply draw the knife.
- **Forecast hook:** a map card or rumour ("they're holed up in the ducts tonight") tells the player to pack a blade. Uses the existing intel pools.

#### M7. Put them down, make them stop (NE content, M)

Two non-lethal moves that need arm's reach.

- **Put them down:** when content staggers an enemy (`after_hit`, flashbang, `weak_hit`) it also gives status `reeling` (1 turn). A soft blow (fists, gun butt, `non_lethal` or `stun` weapon) on a `reeling` or surprised non-boss human at half health or less knocks them out outright. Fists stop being d3 chip damage and become the finisher after a flashbang or a stagger.
- **Make them stop:** tactics action at close with a melee weapon in hand, on a non-boss human at 40% health or less: d20 + (weapon die 8+ ? 2 : 0) vs `10 + count_enemies() - 1`. Success sets intent `surrender`. Failure: they shout (`call_help`) if they have not, else attack. A fist cannot do it; a machete does it well.
- **Why it beats a gun:** a gun at range is what they are already facing, and finishing with it is a kill, +1 alarm and a round. This ends the fight with a person alive, feeding surrender and subdued choices, Mercy on the Ledger, lower-level standing, and the Annex Security +0.25 for a night with no human killed.
- **Tone:** direct fit for "enemies have a want and a way out". Each enemy type should have its own giving-up line over time; start with one shared line.
- **Balance:** medium. More surrenders means more `spare` loot at half credits and more tips; more knockouts means more "Take their gear". Watch rep drift on `pack_baton` rows (rows 29-31, 50-52 already assert `rep_gain_security` bounds). Kade never surrenders: exclude `#rival` as the takedown rule does.

#### M8. Blades as tools (NE content, S each)

- **What:** event choices gated on weapon tags, the way `#pry` and `#cutter` gate tools now:
  - barricade: "Hack through" with `#cut` + `#heavy` (hatchet, cleaver) or a machete: DC between pry (quiet) and shove (loud), alarm +1;
  - a trappers' lure in a side passage: cut the snare line with any `#cut` (lowers the trap's first-strike or the toll);
  - `stranger` / `dark_body`: cut them loose or cut the pack straps: a search without the noise;
  - the crowbar is already both `#pry` and a d6 weapon with the rush refund; say so in `docs/melee.md`.
- **Why it beats a gun:** a bag slot that is a weapon and a key. Getting knocked out rolls to lose each item by its cells, so one item doing two jobs is worth carrying.
- **Balance:** low. Each choice is one more way through an event that already has several.

### Wave 3: bigger content and EF

#### M9. Shield-bearer and heat suit (NE content, L)

> Partial Execution: a non-human variant of M9 (plated turtle, riot frame, slag scraper; one per area, `plating` stat, AP ignores it) completed via 2611290931-melee-weak-sturdy-foes-patch.md. The human shield-bearer and heat suit below remain open.

Two regulars whose kit stops rounds, not a blanket armor rework.

- **Annex: shield-bearer.** An enforcer told to hold a corridor until relieved, and nobody came. Status `shielded` (defense +4 against shots only: `shoot`'s dc reads it, `melee`'s does not). A `#pry` or `blunt` + `heavy` hit, or any stagger, drops the shield for the fight. Hurt, he lowers it and asks who sent you: higher `surrender` weight. Want: to be relieved. Way out: someone tells him his shift ended a year ago.
- **Foundry: heat suit.** A furnace hand still wearing the suit. Armor 3 against non-AP rounds, armor 0 against `cut` and `pierce` at the seams; slow (`heavy` attacks only, always telegraphed). Want: the strongroom stays shut until the back pay comes. Way out: `bribe` at a high figure, or the suit's air line (`#cut`, a weak-point style action) makes him sit down.
- **Why it beats a gun:** standard rounds mostly bounce; AP rounds still work, so the gun answer exists but costs. The blade or bar is the cheap answer.
- **Balance:** high. New pool entries change every Annex and Foundry row and the matched gate (+3.0 points, currently +3.91, so about 0.9 points of room). Add one to each area at matched weight and depth, or neither. Needs lines in en/ja/zh, drops, `_look`, `_down`, hit/miss variants, and `expect.offered` coverage.

#### M10. Step inside the swing (NE content, S-M)

- **What:** tactics action when the focused enemy's intent is interruptible and its attack is a melee one, with a melee weapon in hand at close: d20 + `melee_bonus` vs target `attack + 8`. Success: stagger and a free strike at +2. Failure: the heavy blow lands with +2.
- **Why it beats a gun:** against a telegraphed `heavy`, the gun's answers are cover (hide) or 3+ damage (shoot, +1 alarm). This is the active answer and it is free.
- **Limit without EF:** content can tell "interruptible" but not which intent (`heavy` vs `call_help`). An intent's `tell` is text only and its `do` runs on the enemy's turn, so content has no hook to mirror the chosen intent into a stat. Without EF the action can only key on "interruptible"; the clean version waits on M11.
- **Balance:** medium: bosses with `heavy` (pump warden, foreman, riot captain, scrap boss) become much safer for a melee player. Gate the free strike off on `#boss`, keep the stagger.

#### M11. Read their move (EF feature, M)

- **What:** expression access to an actor's current intent: `target.intent` as an id test (`{ "intent_is": "heavy" }`) or intent tags (`target.intent.#windup`). Today only `intent_interruptible` exists (EF `src/Core/Builtins.cs:176`); the bots get `val.intent_ends.*` from the sim side only.
- **Enables:** M10 cleanly; "shut them up" (melee at close cancels `call_help` on any hit); `pressed` reacting to `reload`; boss actions keyed to a tell.
- **Fit with EF direction:** generic, pack-agnostic, small. But per content-driven framework growth, add it only when M10 or a similar action is actually planned.

#### M12. Makeshift weapons break (EF feature, M)

- **What:** an effect that destroys or downgrades the action's item mid-run (`wear` only lowers a gun's `condition`; melee weapons report condition 0). Glass shiv snaps on a natural 1; lead pipe bends after a crit.
- **Why:** makes cheap melee an ammo-like resource and gives looted blades a reason to be picked up mid-night. Pairs with enemy drops of the weapon they held.
- **Risk:** destroying a player's real item needs a clear line and must respect knockout loss rules. Lowest rank: it makes melee worse before it makes it interesting.

### Approach Options

#### Option A: Situational jobs, swing-triggered (recommended)

- **Description:** M1-M8 as written. Effects fire from a swing, a tag, or a room flag. No flat buff. Wave 1 first, each wave its own plan.
- **Pros:** gun rows and the matched gate mostly untouched in Wave 1; every change is pack JSON; other mods' weapons join by tag; each piece is independently shippable and revertible.
- **Cons:** several small rules to teach; needs text discipline so the fight log stays terse; sim bots need melee-aware rules to measure Wave 2.
- **Effort:** Wave 1 about 1-2 days including sim; Wave 2 about a week; Wave 3 open-ended.

#### Option B: Rebalance the numbers

- **Description:** raise melee dice, drop the rush penalty, make armor count half against melee, cut ammo in loot.
- **Pros:** tiny diff; immediate effect on knife rows.
- **Cons:** melee becomes a cheaper gun, still with no reason to choose it when rounds are in the magazine; overrides EF's melee model that other mods rely on; ammo scarcity punishes the weakest kits (handmade Annex is already 4% clear); moves every row.
- **Effort:** small to write, large to re-tune.

#### Option C: Per-enemy range in EF

- **Description:** replace fight-wide `run.close` with a distance per enemy; build reach, flanking, and guard on top.
- **Pros:** the "right" model for M2, M6, M10; richer fights.
- **Cons:** an EF engine change with HUD work, new action targeting, every pack's behaviors to revisit; violates content-first growth; nothing in NE's story needs it yet.
- **Effort:** large, in EF.

### Recommended Approach

Option A, in waves. M1 ships alone today as a text patch. M2 + M3 + M4 form one plan with one sim pass. Wave 2 needs a prior sim change (melee-aware bot rule, crowbar and machete kits) so its effect can be measured rather than guessed. Option C stays out unless two or more accepted proposals turn out unbuildable on `pressed`-style statuses.

---

## Impact Analysis

### Affected Areas

- `ExpeditionFramework/combat.json`: `swing_hit` params and branches (M3, M5, M7), `after_hit` (M7), `shoot` info and alarm (M1, M6), new actions (M7, M10), behaviors `ranged*`, `hurt_*` (M2, M7).
- `ExpeditionFramework/rules.json`: `values` (`melee_mod`, `shot_mod`, `defense`), new statuses (`pressed`, `cut_open`, `reeling`, `shielded`), `drop` (M4), `room_fight` / `fight_now` (M6).
- `ExpeditionFramework/events.json`: `standoff.ambush` (M3), barricade and other event choices (M8).
- `ExpeditionFramework/enemies.json`, `areas.json`, `loot.json`: new enemies and pools (M9), area `vars.tight` (M6), carcass food (M4).
- `Localization/en.csv`, `ja.csv`, `zh.csv`: every new line in three locales.
- `sim.json`: new kits (crowbar, machete), melee-aware bot rules, `expect.offered` entries for new action ids, re-baselined rows.
- `docs/melee.md`, `docs/rules.md`, `docs/non-lethal.md`, `docs/balance.md`, `docs/extending.md`, `README.md`: rules, tables and modder notes follow each wave.
- EF repo (M11, M12 only): `src/Core/Builtins.cs`, `docs/expressions.md`, `docs/effects.md`, self-tests.

### Dependencies

- EF melee model (`val.expedition_framework.melee_sides`, `melee_bonus`) and EF's weapon tags in `main.json`. M5 depends on those tags staying as documented.
- Enemy statuses with `stats` and `on.turn_start` hooks (EF `docs/combat.md` § Statuses): used by `pressed`, `cut_open`, `reeling`.
- In flight, not touched here: branch `feat/combat-consumables` (drugs and injectors on a night) edits the same kit and combat files; plan Wave 1 after it merges. Merge work under `.projexwt/` in both repos is ongoing.
- Depends on this: any future "weapons the enemy held drop" loot work; set pieces for the Annex and Foundry (M6 vehicle).

### Risks

| Risk | Likelihood | Impact | Mitigation |
|------|------------|--------|------------|
| Knife rows jump past handmade-gun rows (melee becomes strictly better in the Sump) | Med | Med | Tune M3 bonus with `ef-sim` at 4000 runs; target knife pushing Sump clear below handmade's 64% |
| Foundry-over-Annex KO gate (+3.0 pp, now +3.91) fails | Med (M6, M9), Low (M2-M5) | High (gate blocks) | Run `tools/matched.py` per wave; keep new area chances and new enemies symmetric; M9 adds to both areas or neither |
| Sim cannot see the change: bots never swing while rounds remain | High | Med | Add bot rules (tight -> melee; ranged focus aiming -> melee; drop set -> melee) before Wave 2; add crowbar and machete kits |
| `pressed` locks ranged bosses out of their kit | Med | Med | 1 turn on `#boss`, or apply on hit only |
| Bleed reads as a damage tick, off tone | Med | Low | No per-tick line; one line when it pushes them to quit |
| More surrenders and knockouts inflate Mercy, standing and spare loot | Med | Med | Check `pack_baton` rows' `rep_gain_security` bounds; cap "make them stop" to once per enemy |
| Rule count grows; the terse log gets noisy | Med | Med | One line per trait trigger, none on a miss; traits documented in `docs/melee.md`, not in the log |
| Tight rooms punish gun-only kits that brought no blade | Med | Med | Fists and gun butt always exist; forecast card warns; pistols exempt from the long-gun penalty |
| Other mods' weapons lack tags, so they get no trait | High | Low | They still get numbers from EF; document the tags; traits are opt-in |
| Line numbers and hooks shift under the in-flight consumables merge | High | Low | Re-read `combat.json` at plan time |

### Breaking Changes

- None for saves: all state is per-run (`run.*`, statuses).
- Packs that patch NE's `swing_hit` or `ranged` behaviors would need to follow new params; none known.
- `sim.json` digests change with any rule change: reference tables for `tools/matched.py` need re-baselining per wave.

---

## Open Questions

- [ ] M3 variant: does damage dealt to a mustered enemy outside a fight fire the kit's `defeated` hook with `hit.soft`, so a standoff takedown can reach the `subdued` list and kill counters? If not, the out-of-fight takedown is an EF change.
- [ ] Check semantics assumed in the table above: a check passes on d20 + mod >= dc, and `/` in expressions truncates.
- [ ] Can an `info` row read `item.suppressed` to pick Silent vs Noisy on one button, or does the existing two-button split for `shoot` cover it (M1)?
- [ ] Should `gun_butt` stay hidden while a melee weapon is in hand? M7 wants a soft blow available to a player holding a knife and a pistol.
- [ ] Do guns report `cells` / `reach` in `ef-sim` kits as they do in the game (M6's long-gun test)? Sim gun kits list no size props today.
- [ ] M5 `blunt` cracking armor also helps later shots. Wanted (bar first, then gun), or should it apply to melee damage only?
- [ ] Per-area tight chance: equal across the Annex and Foundry to protect the matched gate, or tuned per area and the gate re-baselined?
- [ ] Is a status applied on a miss (`pressed`) acceptable, or should pressing cost a hit?
- [ ] M9: one new regular per deep area is a content commitment in three locales. In scope for this line of work, or parked with the content expansion imagines?

---

## Next Steps

If accepted:
1. Patch M1 (text and info rows only). No sim change.
2. Plan Wave 1 (M2, M3, M4) after `feat/combat-consumables` lands: includes sim rows for knife and `pack_baton`, and a `tools/matched.py` run.
3. Plan sim groundwork: crowbar and machete kits, melee-aware bot rules, `expect.offered` for new ids.
4. Plan Wave 2 one proposal at a time (M5, then M7, then M6), each with its own balance table in `docs/balance.md`.
5. Decide M9 against the content expansion imagines; write M11 as an EF proposal only when M10 is planned.

---

## Appendix

### Research / References

- NE: `docs/melee.md`, `docs/non-lethal.md`, `docs/rules.md`, `docs/balance.md`, `docs/set-pieces.md`, `README.md`.
- NE pack: `ExpeditionFramework/combat.json` (effects `:3-176`, kit `fighting` `:246-501`, intents `:503-571`, behaviors `:573-631`), `rules.json` (values `:50-88`, statuses `:767-792`), `events.json` (`standoff` choices), `enemies.json` (29 enemies), `areas.json` (`sump_warren`, encounters).
- NE sim: `sim.json` (kits, bots, 61 rows), `tools/matched.py` (20 Annex/Foundry pairs, gate 3.0 pp).
- EF: `docs/combat.md` (intents, attacks, statuses, weapon and attack tags), `docs/items.md` (what the game reports, melee numbers), `docs/expressions.md`, `docs/effects.md` (`wear`, `equip`), `src/Core/Builtins.cs:176` (`intent_interruptible`).

### Alternatives Considered

- **Suppressors as the stealth answer.** Already in: `item.suppressed` zeroes shot alarm. It is why M1 alone is not enough: a suppressed gun is quiet too, so melee needs M2-M7 to have a job beside it.
- **Ammo scarcity.** Cutting rounds in loot forces melee without making it wanted, and the handmade Annex row (4% clear) cannot take it. Rejected as a lever; M4 rewards the blade instead.
- **Stamina or action points.** A new resource for one weapon class; too much system for the gain.
- **Dual wield and two-handed rules.** The game has two hand slots and NE already reads `#in_hand`. Tempting (pistol + knife), but it needs hand-occupancy facts EF does not report per gun. Parked.
- **Thrown blades.** A ranged, silent, one-use attack: overlaps suppressed guns and needs M12's item-consume effect. Revisit after M12.
- **Fight-wide close penalty for shooters.** Simplest form of M2; rejected because `run.close` flips for everyone when any melee enemy charges, which would weaken shooters against gun kits too.
