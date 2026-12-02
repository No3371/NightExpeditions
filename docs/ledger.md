# Ledger of the Night

[All docs](README.md)

> [!NOTE]
> **Spoilers:** This page details the hidden nightly ledger counters, read-back thresholds, and cross-night memory keys.

Each night keeps four counts of how you played it, and a fifth, dealt, for the night log alone. They are purely narrative and only choose which lines you read — no
roll, DC, loot count, or alarm value ever reads them. (For how this keeps simulation numbers isolated, see
[Balance](balance.md).)

| Count | Goes up when you |
|---|---|
| Mercy (`run.ledger_mercy`) | spare someone who surrendered, give the stranger something or share food with them, feed animals in a standoff, hand back what someone came to claim, or leave someone you knocked out where they fell |
| Greed (`run.ledger_greed`) | finish someone who surrendered, take the gear of or finish someone you knocked out, rob the stranger or the peddler, shake down the Sump's pump crew, pay for a slot pull (the free ticket doesn't count), or search on with six or more finds already in the bag |
| Noise (`run.ledger_noise`) | raise the alarm, by every point raised. It never goes down, even when the alarm does |
| Debts (`run.ledger_debts`) | pay a bribe, offer smokes or (a chemist) offer a dose in a standoff, pay off the Foundry's night watch, or have someone come for what you took. Handing it back settles one |
| Dealt (`run.ledger_dealt`) | a Deal in a standoff that stood (a failed one is no sale) or a sale at the night round's camp (one per counter that sold) ([Dealing](rules.md#dealing)). Read back in the night log only, and not carried across nights |

## Where the ledger is read back

Four places read the night back, each taking the first case that holds:

- **Boss intro:** One line after the boss's own. Checked in priority order; a night matching none adds no line. Noise
  is skipped if the boss already heard you coming (alarm 8 or more).
- **Final room:** Plays when the boss is beaten, or when you search the room the boss left. Adds a quiet-night check
  at the end; a night matching none adds no line.
- **Night log:** A line after the night's own, in the same order as the final room. A knocked-out night already says
  what was lost, so its ledger line only says how you played (never "quiet").
- **Tomorrow's paper:** The closing sentence of the night's story, when one is filed: noise 12 or more (gunfire),
  greed 3 or more (stripped), noise 3 or less on a night not knocked out (nobody heard), after the close-call and
  left-alive cases ([The paper](news.md#the-nights-story)).

### Priority and repeat thresholds

Each read-back checks cases from top to bottom and stops at the first match:

| Priority | Case | Tonight threshold | Repeat threshold (earlier nights, boss intro only) |
|---|---|---|---|
| 1 | Mixed (mercy + greed) | `mercy >= 1` and `greed >= 3` | — (always plays mixed line) |
| 2 | Greed | `greed >= 3` | `memory.ledger_greed >= 6` |
| 3 | Mercy | `mercy >= 1` | `memory.ledger_mercy >= 2` |
| 4 | Dealt | Night log only: `dealt >= 1` | — |
| 5 | Debts | `debts >= 1` | `memory.ledger_debts >= 2` |
| 6 | Noise | Boss intro: `noise >= 8` (if `alarm < 8`); Final room & log: `noise >= 12` | `memory.ledger_noise >= 24` |
| 7 | Quiet | Final room & non-KO log only: `noise <= 3` | — |

## Across nights

At the end of every night, knocked-out nights included, the four counts add into totals kept in your save
(`memory.ledger_mercy`, `memory.ledger_greed`, `memory.ledger_noise`, `memory.ledger_debts`). They only grow, and a new
game starts from none.

The boss intro reads these earlier-night totals: when tonight's greed, mercy, debts, or noise line would play and
earlier nights already reach its repeat threshold (greed 6, mercy 2, debts 2, noise 24 — twice the loud-night threshold
of 12), the boss intro gives an "again" line in its place, such as `"You've made a habit of letting beaten folks walk away. None of that goodwill means a damn thing to {0}."` Your third act of mercy is the earliest it can come. Mixed
nights keep their own line.
