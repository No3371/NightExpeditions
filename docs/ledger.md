# Ledger of the Night

Each night keeps four counts of how you played it. They only choose which lines you read: no roll, DC, loot count or
alarm value reads them, so they don't affect the [balance table](balance.md).

| Count | Goes up when you |
|---|---|
| Mercy (`run.ledger_mercy`) | spare someone who surrendered, give the stranger something or share food with them, feed animals in a standoff, or hand back what someone came to claim, or leave someone you knocked out where they fell |
| Greed (`run.ledger_greed`) | finish someone who surrendered, take the gear of or finish someone you knocked out, rob the stranger or the peddler, pay for a slot pull (the free ticket doesn't count), or search on with six or more finds already in the bag |
| Noise (`run.ledger_noise`) | raise the alarm, by every point raised. It never goes down, even when the alarm does |
| Debts (`run.ledger_debts`) | pay a bribe or offer smokes in a standoff, or have someone come for what you took. Handing it back settles one |

Three places read the night back, each taking the first case that holds:

- **Boss intro:** one line after the boss's own. Mercy and 3 or more greed together, then greed (3 or more), mercy,
  debts, and noise (8 or more, unless the boss already heard you coming). A night with none of these adds no line.
- **Final room:** when the boss is beaten, or when you search the room the boss left. The same order, with noise at 12
  or more, then a quiet night (noise 3 or less). A night matching none of these adds no line.
- **Night log:** a line after the night's own, in the same order as the final room. A knocked-out night already
  says what was lost, so its ledger line only says how you played (never "quiet").

## Across nights

At the end of every night, knocked-out nights included, the four counts add into totals kept in your save
(`memory.ledger_mercy`, `memory.ledger_greed`, `memory.ledger_noise`, `memory.ledger_debts`). They only grow, and a new
game starts from none. The boss intro reads them: when tonight's greed, mercy, debts or noise line would play and earlier
nights already reach its repeat threshold (greed 6, mercy 2, debts 2, noise 24 — twice the loud-night threshold of 12),
the boss intro gives an "again" line in its place, such as `"You've made a habit of letting beaten folks walk away. None of that goodwill means a damn thing to {0}."` Your third
act of mercy is the earliest it can come. Mixed nights keep their own line.
