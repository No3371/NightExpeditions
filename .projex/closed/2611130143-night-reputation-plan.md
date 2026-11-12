# Night Reputation: nights settle into the city's factions, and the city answers back

> **Status:** Complete
> **Author:** Claude Fable 5.1 (plan step, orchestrated)
> **Parent:** 2611122348-night-reputation-proposal.md
> **Source:** 2611122348-night-reputation-proposal.md (Status `Draft`, not `Complete (Accepted)` — see Notes § Deviation)
> **Related Projex:** 2611122249-night-ledger-sprint.md (ledger counters, totals, rival this builds on) | 2611130031-night-ledger-rival-plan.md (memory-row and baseline-compare pattern) | 2611120240-content-expansion-synthesis-eval.md
> **Worktree:** Yes — base checkout is dirty (untracked `.projex/` docs) and `projex/sprint/2611122249-night-ledger` still exists (branch deletion is hook-blocked). Same pattern as the ledger sprint: `.projexwt/` worktree, squash-close into `master`.
> **Completed:** 2026-11-13
> **Walkthrough:** 2611130143-night-reputation-walkthrough.md
> **Log:** 2611130143-night-reputation-log.md

---

## Summary

Option C of the proposal, stage 1 + 2: at `run_end` the night's ledger **settles** into the game's factions through the framework's `reputation` effect — a few trade-scale points per faction, each faction hearing with a rolled chance, gains throttled by a weekly per-faction budget in pack memory, losses never throttled. Three scenes **read** reputation: the peddler (black market), the patrol (security) and a new standoff talk-down against rogue enforcers (security). Every read is neutral at reputation 0, every write happens after play is over, so the balance table holds up to RNG resequencing.

**Scope:** NER pack only: `ExpeditionFramework/{areas,enemies,combat,events,rules,kit}.json`, `Localization/{en,zh}.csv`, `sim.json`, `README.md`. Framework repo read-only (already at `bdf3b12`, decimal reputation landed).
**Estimated Changes:** 10 files; ~110 JSON lines, 16 CSV keys per locale, 1 `sim.json` row (+3 lines), ~30 README lines.

---

## Objective

### Problem / Gap / Need

NER touches no reputation: robbing the peddler, sparing the starving or kicking the Annex's doors in costs nothing outside the night, and the city's opinion never colors a night. The framework now exposes `game.rep.FACTION`, `game.rep_exact.FACTION` and a decimal `reputation` effect (`value` / `value_x100`, `night_log` override). The ledger counters (`run.ledger_*`) already count the right acts.

### Success Criteria

- [ ] C1 — `run_end` settles at most once per faction per night via one named effect `rep_settle` (rules.json) called five times from `kit.json`; each faction block emits at most one `reputation` effect with NER's own `night_log` line. No `reputation` effect exists anywhere else in the pack.
- [ ] C2 — Chance: a faction with a pending change rolls once (`dice(1, 100)`), chance = 40 + min(30, 5·noise) + home turf (15; peddler business 20 for black market) − fading (min(30, weekly gain ×100 / 5)), halved for a gain when `memory.rep_last_area == run.area_no`, then clamped 10–90. Unheard → no change, no log line.
- [ ] C3 — Amount: pending ×(0.75–1.25) rolled (`dice(1, 51)`), then clamped to ±1.5 per faction per night (`clamp(…, -150, 150)` in hundredths); a gain is further cut to the week's remaining budget (`200 − memory.rep_gain_<f>`) and to 0 when `game.rep.<f> >= 100`; a loss is never cut.
- [ ] C4 — Weekly budget: `memory.rep_week` holds `game.day / 7` of the last settle; when it differs, all `memory.rep_gain_*` reset to 0 before settling. Memory names written: exactly `rep_week`, `rep_gain_lower`, `rep_gain_black`, `rep_gain_security`, `rep_gain_upper`, `rep_last_area`; every one both read and written in the pack.
- [ ] C5 — Mapping (hundredths): lower_level `+25·mercy − 25·rep_robbed`; black_market `+25·debts − 100·peddler_robbed`; security `+50` when the Annex boss is beaten, `−75` on a loud Annex night (`run.ledger_noise >= 12`); upper_level `+50` when a Foundry boss is beaten; revolution `−50` when that boss was the slag leader. Nothing settles for an area/faction pair not listed.
- [ ] C6 — Reads, each neutral at 0: peddler `enter` says a regular's line at `game.rep.black_market >= 50` (sets `run.peddler_friendly`) and a cold line at `<= -50` (sets `run.peddler_wary`), never refuses; patrol `wait` DC is 8 at 0, 12 at `game.rep.security <= -50`, 5 at `>= 50`, with a line either way; standoff gains `talk_down` offered only when `game.rep.security >= 50 && all_enemies(target.#enforcer)`.
- [ ] C7 — 16 new keys in both `en.csv` and `zh.csv` (Chinese written), `en.csv` stays ASCII; lint reports zh ↔ en key parity.
- [ ] C8 — `sim.json`: 28 rows, row 28 new (Annex, carried, memory expects); rows 1–27, `bots`, `bridge`, `expect` byte-identical. `talk_down` is **not** in `expect.offered` (never offered at rep 0).
- [ ] C9 — `ef-sim lint <work-root> --strict` → 0 errors 0 warnings.
- [ ] C10 — `ef-sim run <work-root> --runs 4000` → all checks passed; row 28 expects hold.
- [ ] C11 — First 27 `^ne_` table rows within ±1 point of a fresh `master @ e816a7b` 4000-run baseline (RNG resequencing from `run_end` draws only; see Notes § Table drift).
- [ ] C12 — Scratch sims (not committed): with bridge `rep.security: 80, rep.black_market: 80`, `talk_down` and `counter` are offered and the run passes; with `rep.security: -80, rep.black_market: -80` the run passes; with `rep.lower_level: 150` a carried Sump row ends with `rep_gain_lower == 0`.
- [ ] C13 — README: `## The city hears` section, Testing paragraph for row 28, Differences bullet; ASCII.

### Out of Scope

- Stage 3 reads: stranger "I know you" variant, intel/map forecast line. Price changes on the peddler's cart (trade is the framework's screen).
- Locking content (peddler refusing to trade on low rep). Opt-in toggle (no framework setting mechanism exists).
- `cartel`, `tourist`, `church`. A faction for Kade. Changes to the ledger counters or to any existing text.
- Framework changes. Rows 1–27 of `sim.json`, bots, bridge, `expect.offered/packing/loot`.
- In-game verification (impossible; see facts).

---

## Context

### Current State

- `kit.json` `night.on.run_end` (lines 195–219): outcome branch (KO: lose found, major wound, two night_log lines | else minor-wound roll, cleared/returned night_log), then `{ "ledger_log": {} }`, then four `add` into `memory.ledger_*`. Settlement goes after those adds.
- Ledger sources (events.json): `spare` +mercy (215–221), `finish` +greed (223–234), stranger `give`/`food` +mercy (299–317), stranger `rob` +greed (319–), `hand_back` +mercy −debt (195–208), standoff `bribe`/`smokes` +debts (142–171), `feed` +mercy (156–160), `claimant` +debts (rules.json 272–285), peddler `rob` sets `run.peddler_robbed` + greed (850–868), slot pulls + greed (765–777), heavy-bag search + greed (kit.json 68). Greed therefore mixes robbing people with slot pulls and heavy bags → a new `run.rep_robbed` counts only stranger rob + surrender finish.
- Boss win: `combat.json` `combat_end` won branch (377–388): `run.boss_fight` → sets `run.cleared = 1`, jackpot, `ledger_final`. `role.boss` is live there (`role.boss.name` is read in `ledger_boss`; `role.friend.max_hp` is read in a `when` at rules.json 152, so role stats work in expressions). Foundry bosses: `ne_enemy_foreman`, `ne_enemy_crane_operator` (owners → upper_level), `ne_enemy_slag_leader` (workers → revolution). Enemy `stats` is a plain map (enemies.json 723–); unknown stat reads 0.
- Areas (`areas.json` 135–167): `vars` per area already carry `rival_turf` for Annex/Foundry; vars read as `run.NAME`. Enforcer encounters only in Annex/Foundry. Enemy `ne_enemy_enforcer` carries tag `enforcer` (rival plan C1); Kade (`ne_enemy_rival`) does not.
- Peddler event `enter` (events.json ~795–818): resets `run.peddler_food/smokes`, then `cond`: robbed-tonight branch (50% refuses / wary) | `run.peddler_friendly && dice <= 30` friend line; then `new_cart`. Choices gate on `!run.peddler_refuses`.
- Patrol event (420–454): `wait` check `die 20, dc 8`; `smoke` option; `move_on`.
- Standoff event (123–210): `ambush`, `sneak`, `bribe` (check dc 6; success = say line only, failure = `fight_now`), `feed`, `smokes` (same shape), `bait`, `smoke_slip`, `hand_back`. A non-fight success ends the standoff by itself (bribe/smokes remove nobody).
- Named effects with params: `"params": { "n": 1 }` + `arg.n`; call `{ "name": { "n": "expr" } }` (`fight_now`, `rival_outcome`, `claimant`). Faction names in `reputation` are literal strings → one block per faction, numeric work in the shared helper.
- Expression language: integers only; `/` truncates toward 0 (Expr.cs 321), `clamp(v, lo, hi)`, `min`, `max`, `dice(n, sides)`; `&&` short-circuits; unknown names read 0.
- ef-sim: bridge `game` is **global**, not per row → reads at ±50 cannot be exercised in the committed `sim.json`; they are exercised on scratch copies (C12). Stand-in `reputation` keeps a per-run decimal copy, no scaling, honors `night_log`. `game.day` reads 0 → `rep_week` stays 0 in sim. Memory per row starts empty unless `start`/`carry`. Row seed = 42 + index; `dice` shares the row's stream, so `run_end` draws shift the **next** run of the row.
- Localization: `en.csv` / `zh.csv` 868 lines each, `key,text` rows, `# section` comments, last sections at 827 (ledger), 848 (totals), 853 (rival). Append a new section at the end of both.
- Ledger-sprint precedent (rival plan): baseline compare of `^ne_` rows, memory rows appended, scratch-copy validation, README section + Testing paragraph + Differences bullet.

### Key Files

> Quick reference — detailed changes are in Implementation steps below.

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/areas.json` | Area vars | `area_no` + turf flag per area |
| `ExpeditionFramework/enemies.json` | Slag leader def | stat `rep_rev: 1` |
| `ExpeditionFramework/combat.json` | Boss-win branch | record `run.rep_rev_boss` |
| `ExpeditionFramework/events.json` | Sources + reads | `run.rep_robbed` at stranger rob / finish; `run.rep_peddler` at peddler enter; peddler, patrol, standoff reads |
| `ExpeditionFramework/rules.json` | Named effects | `rep_settle` helper + comment |
| `ExpeditionFramework/kit.json` | `run_end` | week reset, five faction blocks, `rep_last_area` |
| `Localization/en.csv` | Text | 16 keys |
| `Localization/zh.csv` | Text | 16 keys (Chinese) |
| `sim.json` | Checks | row 28 (Annex carried, rep memory expects) |
| `README.md` | Docs | section, testing paragraph, differences bullet |

### Dependencies
- **Requires:** framework `main @ bdf3b12` (decimal `reputation`, `game.rep_exact`) — present. NER `master @ e816a7b` (ledger counters, totals, rival) — present. Fresh 4000-run baseline from `e816a7b` taken before the first edit.
- **Blocks:** stage 3 reads (stranger variant, forecast line) — a later plan.

### Constraints
- Never edit the framework; never build NER's csproj (installs into the live game).
- Reads must be neutral at reputation 0; writes only in `run_end`. No roll, DC, loot count or encounter pool may read `run.ledger_*` or `memory.rep_*` except through the three reads above (patrol DC reads `game.rep.security`, neutral at 0).
- New `sim.json` rows append after row 27; rows 1–27 byte-identical.
- Every new memory name read is also written (lint `--strict` fails otherwise). No text-key or memory name may contain `.`.
- `stage-n-commit.ps1` from PowerShell only; subject ≤ 72 chars; code commits need a body. Git safety hook: no `--amend`, no branch deletion, no `stash drop`.
- Source Hygiene: comments name hazards and rejected alternatives in present tense; no projex IDs, step numbers or line numbers in JSON comments.

### Assumptions
(Choices on the proposal's unanswered § Open Questions; each is the proposal's leaning or the more conservative option, **not confirmed by the human**, changeable before execution.)

- A1 — Nights **can lose** reputation (proposal leaning; its anti-farming design assumes it). Losses: peddler robbed −1.0 black market (game doubles it), robbing people −0.25 lower level each, loud Annex night −0.75 security, slag leader beaten −0.5 revolution.
- A2 — Cap ±1.5 per faction per night; weekly gain budget +2.0 per faction (proposal numbers).
- A3 — Framework decimal gap: **resolved** at `bdf3b12` (`value` with two decimals, `value_x100`, `game.rep_exact`). Not an open item.
- A4 — Hear-chance numbers as proposed: 40% base, +5%/noise up to +30, +15 home turf (+20 for the peddler's own business), clamp 10–90. Fading interest is `min(30, spent_x100 / 5)` (0.5 gained → −10%, 1.0 → −20%, 1.5 → −30%) instead of a per-gain counter: same curve, no extra memory names.
- A5 — An unheard night stays **silent** (conservative: no "Nobody saw" line).
- A6 — Reputation **never locks** content: the peddler always trades (cold line + wary at ≤ −50, regular's line + friendly at ≥ 50); patrol only shifts a DC; talk-down adds an option.
- A7 — Ships as part of NER, documented in README (no framework setting mechanism exists for an opt-in; an `include` `requires` keys on packs, not settings).
- A8 — Security noise loss triggers only on a loud night (`run.ledger_noise >= 12`, the ledger's own "half the district heard you" threshold) at a fixed −0.75, not −x per point: keeps losses "rare and painful" as the proposal's § Anti-farming promises.
- A9 — Settlement runs on knocked-out nights too (as the ledger totals do): the robbing and the noise happened.
- A10 — Mercy maps to `lower_level` in every area (strangers, scavs, animals fed); upper_level/revolution only move on a Foundry boss outcome; no parley path exists so no reverse.
- A11 — The proposal is `Draft`, not `Complete (Accepted)`; the orchestrator directed planning from it anyway (Notes § Deviation).

### Impact Analysis
- **Direct:** six pack JSON files, two CSVs, `sim.json`, README.
- **Adjacent:** `run_end` ordering (settle after ledger totals); peddler `enter` cond chain (rep branches inserted before the robbed/friendly cond so tonight's robbery still wins); standoff option list (bots' `pick` lists ignore `talk_down`; random bot may pick it when offered — only in scratch sims).
- **Downstream:** the player's vanilla reputation moves from NER nights (perks, trade prices, security report) — README "Differences". Later plans: stage 3 reads can reuse `run.area_no`, turf flags and the `rep_*` memory.

---

## Implementation

### Overview

One helper effect does all numeric work from four params and writes `run.rep_out` (hundredths, signed, 0 when unheard or throttled). Each faction block in `run_end` computes its pending amount, calls the helper, then applies a single `reputation` effect with its own log line and books the gain into memory. Reads are three small `when`/`enter` hunks. Verification is lint + run + baseline compare on the committed `sim.json`, plus scratch copies with seeded reputation for the branches the committed sim can't reach.

Apply steps in order; lint after each JSON step (`V1`) to catch a typo early.

---

### Step 1: Flags the settlement reads

**Objective:** Give `run_end` the facts it needs: which area, which faction owns it, whether people were robbed, whether the peddler was met, whether the Foundry boss was the slag leader.
**Confidence:** High
**Depends on:** None
**Do-Projex:** Encouraged

**Files:**
- `ExpeditionFramework/areas.json`
- `ExpeditionFramework/enemies.json`
- `ExpeditionFramework/combat.json`
- `ExpeditionFramework/events.json`

**Changes:**

```json
// areas.json — vars of the three areas (append to each existing vars map)
// Before:
"vars": { "floors": 4, "hazard_dc": 10, "hazard_die": 4, "search_dc": 8, "loot_tier": 0, "tip": 25, "jackpot": 200 },
// After:
"vars": { "floors": 4, "hazard_dc": 10, "hazard_die": 4, "search_dc": 8, "loot_tier": 0, "tip": 25, "jackpot": 200, "area_no": 1, "turf_lower": 1 },

// ne_annex: append  , "area_no": 2, "turf_security": 1
// ne_foundry: append , "area_no": 3, "turf_upper": 1
```

```json
// enemies.json — ne_enemy_slag_leader.stats (after "bribe": 0, keep the rest)
// After:
"bribe": 0,
"rep_rev": 1,
```
Add a one-line comment above the stat: `// rep_rev: the slag leader is the workers' boss; beating him costs revolution standing at night end, the owners' bosses don't.`

```json
// combat.json — combat_end, won branch, inside the run.boss_fight "then" list, right after
//   { "set": { "var": "run.cleared", "value": 1 } },
// After (insert):
{ "set": { "var": "run.rep_rev_boss", "value": "role.boss.rep_rev" } },
```

```json
// events.json — surrender.finish.do, after the ledger_greed add:
{ "add": { "var": "run.rep_robbed", "value": 1 } },
// events.json — stranger.rob.do:
// Before:
"do": [ { "add": { "var": "run.ledger_greed", "value": 1 } } ],
// After:
"do": [ { "add": { "var": "run.ledger_greed", "value": 1 } }, { "add": { "var": "run.rep_robbed", "value": 1 } } ],
// events.json — peddler event "enter", as its first entry (before the run.peddler_food reset):
{ "set": { "var": "run.rep_peddler", "value": 1 } },
```

**Rationale:** Greed already mixes robbing people with slot pulls and a heavy bag; the lower level only cares about people, so a separate counter. A stat on the slag leader read while `role.boss` is certainly live (the boss-win branch) avoids relying on roles at `run_end`. Area vars are the existing way (`rival_turf`) to tag an area; numbers because memory and expressions are integer-only (`area_no` feeds `memory.rep_last_area`).

**Verification:** V1 (lint). Judgment: `run.rep_rev_boss` is set inside the `run.boss_fight` `then`, not outside it.

**If this fails:** revert the four files (`git -C <work-root> checkout -- ExpeditionFramework/{areas,enemies,combat,events}.json`).

---

### Step 2: `rep_settle` helper and the five faction blocks

**Objective:** Settle the night into the factions at `run_end` with chance, amount roll, cap, weekly budget, ceiling and repeat-area halving.
**Confidence:** High (all constructs have in-pack precedents: param effects, `dice` in `when`, `clamp`, memory `set`/`add`, `reputation` per framework README)
**Depends on:** Step 1
**Verify-Projex:** Encouraged

**Files:**
- `ExpeditionFramework/rules.json`
- `ExpeditionFramework/kit.json`

**Changes:**

`rules.json` — add after `ledger_log` (before `"spare"`), with this comment block (present tense, hazards named):

```json
    // Night reputation. rep_settle turns one faction's pending change (n, in hundredths) into run.rep_out, the amount
    // that reaches the game, or 0. The faction hears with a rolled chance: 40, plus 5 per point of noise up to 30, plus
    // home (its own turf), minus fading interest (spent / 5, up to 30, spent being this week's gain x100), halved for a
    // gain when last night's settle was the same area, clamped 10..90. Heard, the amount is n x 0.75..1.25, capped at
    // +-150 (1.5 points, under any client event); a gain is cut to the week's remaining budget of 200 and to 0 at a
    // standing of 100 or more; a loss is never cut, or consequences stop being real. Everything draws from the run's
    // random at run_end, after play is over, so the night itself is unchanged; the next night in an ef-sim row starts
    // from a shifted stream, which is why the balance table is compared within a point rather than byte for byte.
    // A per-kill settle (every enforcer -1 security) was rejected: farmable and it spams the night log.
    "rep_settle": {
      "params": { "n": 0, "home": 0, "spent": 0, "cur": 0 },
      "do": [
        { "set": { "var": "run.rep_out", "value": 0 } },
        { "if": { "when": "arg.n != 0", "then": [
          { "set": { "var": "run.rep_chance", "value": "40 + min(30, run.ledger_noise * 5) + arg.home - min(30, arg.spent / 5)" } },
          { "if": { "when": "arg.n > 0 && memory.rep_last_area == run.area_no", "then": [
            { "set": { "var": "run.rep_chance", "value": "run.rep_chance / 2" } }
          ] } },
          { "set": { "var": "run.rep_chance", "value": "clamp(run.rep_chance, 10, 90)" } },
          { "if": { "when": "dice(1, 100) <= run.rep_chance", "then": [
            { "set": { "var": "run.rep_out", "value": "clamp(arg.n * (74 + dice(1, 51)) / 100, -150, 150)" } },
            { "if": { "when": "run.rep_out > 0", "then": [
              { "set": { "var": "run.rep_out", "value": "arg.cur >= 100 ? 0 : min(run.rep_out, max(0, 200 - arg.spent))" } }
            ] } }
          ] } }
        ] } }
      ]
    },
```

`kit.json` — `run_end`, after the four `memory.ledger_*` adds (keep them), append:

```json
          // The night reaches the city. Settlement runs on every ending, knocked-out nights too: the robbing and the
          // noise happened. Gains book into memory.rep_gain_<faction> for the weekly budget; the week is game.day / 7
          // and a new week clears every budget first. memory.rep_last_area is written last so rep_settle reads the
          // night before. Each faction's pending amount is in hundredths on the trade scale (a 200-credit sale is 50).
          { "if": { "when": "game.day / 7 != memory.rep_week", "then": [
            { "set": { "var": "memory.rep_week", "value": "game.day / 7" } },
            { "set": { "var": "memory.rep_gain_lower", "value": 0 } },
            { "set": { "var": "memory.rep_gain_black", "value": 0 } },
            { "set": { "var": "memory.rep_gain_security", "value": 0 } },
            { "set": { "var": "memory.rep_gain_upper", "value": 0 } }
          ] } },
          { "rep_settle": { "n": "25 * run.ledger_mercy - 25 * run.rep_robbed", "home": "run.turf_lower ? 15 : 0", "spent": "memory.rep_gain_lower", "cur": "game.rep.lower_level" } },
          { "if": { "when": "run.rep_out > 0", "then": [
            { "add": { "var": "memory.rep_gain_lower", "value": "run.rep_out" } },
            { "reputation": { "faction": "lower_level", "value_x100": "run.rep_out", "night_log": { "text": "ne_rep_up_lower", "args": ["run.$rep"] } } }
          ] } },
          { "if": { "when": "run.rep_out < 0", "then": [
            { "reputation": { "faction": "lower_level", "value_x100": "run.rep_out", "night_log": { "text": "ne_rep_down_lower", "args": ["run.$rep"] } } }
          ] } },
          { "rep_settle": { "n": "25 * run.ledger_debts - (run.peddler_robbed ? 100 : 0)", "home": "run.rep_peddler ? 20 : 0", "spent": "memory.rep_gain_black", "cur": "game.rep.black_market" } },
          { "if": { "when": "run.rep_out > 0", "then": [
            { "add": { "var": "memory.rep_gain_black", "value": "run.rep_out" } },
            { "reputation": { "faction": "black_market", "value_x100": "run.rep_out", "night_log": { "text": "ne_rep_up_black", "args": ["run.$rep"] } } }
          ] } },
          { "if": { "when": "run.rep_out < 0", "then": [
            { "reputation": { "faction": "black_market", "value_x100": "run.rep_out", "night_log": { "text": "ne_rep_down_black", "args": ["run.$rep"] } } }
          ] } },
          { "rep_settle": { "n": "run.turf_security ? (run.cleared ? 50 : 0) - (run.ledger_noise >= 12 ? 75 : 0) : 0", "home": "run.turf_security ? 15 : 0", "spent": "memory.rep_gain_security", "cur": "game.rep.security" } },
          { "if": { "when": "run.rep_out > 0", "then": [
            { "add": { "var": "memory.rep_gain_security", "value": "run.rep_out" } },
            { "reputation": { "faction": "security", "value_x100": "run.rep_out", "night_log": { "text": "ne_rep_up_security", "args": ["run.$rep"] } } }
          ] } },
          { "if": { "when": "run.rep_out < 0", "then": [
            { "reputation": { "faction": "security", "value_x100": "run.rep_out", "night_log": { "text": "ne_rep_down_security", "args": ["run.$rep"] } } }
          ] } },
          { "rep_settle": { "n": "run.turf_upper && run.cleared ? 50 : 0", "home": "run.turf_upper ? 15 : 0", "spent": "memory.rep_gain_upper", "cur": "game.rep.upper_level" } },
          { "if": { "when": "run.rep_out > 0", "then": [
            { "add": { "var": "memory.rep_gain_upper", "value": "run.rep_out" } },
            { "reputation": { "faction": "upper_level", "value_x100": "run.rep_out", "night_log": { "text": "ne_rep_up_upper", "args": ["run.$rep"] } } }
          ] } },
          { "rep_settle": { "n": "run.cleared && run.rep_rev_boss ? -50 : 0", "home": "run.turf_upper ? 15 : 0", "spent": 0, "cur": "game.rep.revolution" } },
          { "if": { "when": "run.rep_out < 0", "then": [
            { "reputation": { "faction": "revolution", "value_x100": "run.rep_out", "night_log": { "text": "ne_rep_down_revolution", "args": ["run.$rep"] } } }
          ] } },
          { "set": { "var": "memory.rep_last_area", "value": "run.area_no" } }
```

Notes for the executor: `upper_level` has no loss source and `revolution` no gain source in this plan, so those blocks carry one branch only. `rep_robbed`, `rep_peddler`, `rep_rev_boss`, `turf_*`, `area_no` read 0 when unset. Keep the last `add` of `memory.ledger_debts` followed by a comma.

**Rationale:** One helper keeps the chance/cap/budget math in one place (the mapping "lives in one effect, easy to remap" — proposal risk table). Faction names must be literal strings in `reputation`, so the application is per faction. Memory stays six names (no per-gain counters; fading derives from `spent`). `revolution` passes `spent: 0` instead of a budget name it would never gain into.

**Verification:** V1, V3, V4, V5. Judgment J1 (no `reputation` outside `run_end`).

**If this fails:** revert `rules.json` and `kit.json`; Step 1 flags are harmless on their own (unread vars).

---

### Step 3: Reads — peddler, patrol, talk-down

**Objective:** Let the city's standing color three scenes, neutral at 0.
**Confidence:** High (peddler/patrol) / Medium (talk-down end-of-standoff behavior mirrors `bribe`/`smokes`, which remove nobody and still end the standoff on success)
**Depends on:** None (independent of Steps 1–2)
**Verify-Projex:** Encouraged

**Files:**
- `ExpeditionFramework/events.json`

**Changes:**

Peddler `enter` — after the `run.rep_peddler` set from Step 1 and before the existing `cond`, insert:

```json
        // The black market's standing colors the peddler before tonight's events do; a robbery tonight still wins
        // below, since that cond comes after. Neither branch refuses trade: standing changes terms and words, never
        // whether the cart opens. At a standing of 0 (every balance row) nothing here runs.
        { "if": { "when": "game.rep.black_market >= 50 && !run.peddler_robbed", "then": [
          { "set": { "var": "run.peddler_friendly", "value": 1 } },
          { "say": { "text": "ne_event_peddler_regular", "tone": "good" } }
        ] } },
        { "if": { "when": "game.rep.black_market <= -50 && !run.peddler_robbed", "then": [
          { "set": { "var": "run.peddler_wary", "value": 1 } },
          { "say": { "text": "ne_event_peddler_cold", "tone": "bad" } }
        ] } },
```

Patrol — `enter` gets a line, `wait` gets a DC expression:

```json
// Before:
"enter": [ { "hint": { "missing": "#smoke", "text": "ne_hint_smoke" } } ],
// After:
"enter": [
  { "hint": { "missing": "#smoke", "text": "ne_hint_smoke" } },
  { "if": { "when": "game.rep.security <= -50", "then": [ { "say": { "text": "ne_event_patrol_hunting", "tone": "bad" } } ] } },
  { "if": { "when": "game.rep.security >= 50", "then": [ { "say": { "text": "ne_event_patrol_lax", "tone": "hint" } } ] } }
],
// wait.check — Before:
"die": 20, "dc": 8,
// After (security's standing moves the hide DC: 12 when they are looking for you, 5 when they look away, 8 otherwise):
"die": 20, "dc": "game.rep.security <= -50 ? 12 : game.rep.security >= 50 ? 5 : 8",
```

Standoff — new choice after `smokes` (before `bait`):

```json
        // Security's own deserters hear your name out when the city's security likes you: offered only against a group
        // that is all enforcers and only at a standing of 50 or more, so no balance row ever sees it. Success sends them
        // off the way a bribe does, without a credit paid; it goes through nobody's run_off, so none of them becomes
        // the rival from it.
        {
          "id": "talk_down", "label": "ne_action_talk_down", "info": [ { "text": "ne_action_talk_down_info" } ], "group": "tactics",
          "when": "game.rep.security >= 50 && all_enemies(target.#enforcer)",
          "check": {
            "die": 20, "dc": 7,
            "success": [ { "say": { "text": "ne_talk_down_ok", "tone": "good" } } ],
            "failure": [ { "say": { "text": "ne_talk_down_fail", "tone": "bad" } }, { "fight_now": {} } ]
          }
        },
```

**Rationale:** Each read is a `game.rep` comparison against ±50 with no `else`, so the 0 case is byte-for-byte today's behavior. The peddler reuses `run.peddler_friendly` / `run.peddler_wary` so existing choices react without new gating. Patrol changes a DC, not an outcome. Talk-down mirrors `bribe` and `smokes` (check → say | fight_now) so its end-of-standoff behavior is the proven one.

**Verification:** V1, V6, V7. Judgment J2 (neutral at 0: every hunk is behind a `game.rep` comparison or a ternary whose middle case is the old constant).

**If this fails:** revert `events.json` hunks of this step only (Step 1's two one-liners in the same file stay).

---

### Step 4: Text (en + zh)

**Objective:** Every new key in both locales; Chinese written, not placeholders.
**Confidence:** High
**Depends on:** Steps 2–3 (key names)
**Do-Projex:** Encouraged

**Files:**
- `Localization/en.csv`
- `Localization/zh.csv`

**Changes:** append to both files, after the rival section, a new section. English (final wording is the executor's; keep keys exact, `{0}` is the signed amount such as `+0.5`):

```csv
# Reputation: the night reaches the city ({0} is the amount), and the city's standing reaches the night
ne_rep_up_lower,Word gets around the underlevel. Somebody down there owes you one. ({0})
ne_rep_down_lower,Word gets around the underlevel. They know what you took and who you took it from. ({0})
ne_rep_up_black,The night traders heard you deal straight. ({0})
ne_rep_down_black,The peddler's friends heard what you did to one of their own. ({0})
ne_rep_up_security,Security heard you cleaned up their mess in the annex. ({0})
ne_rep_down_security,Security heard the annex go loud, and whose boots were in it. ({0})
ne_rep_up_upper,The plant's owners heard who cleared their floor. ({0})
ne_rep_down_revolution,The crews who took the plant heard what you did to theirs. ({0})
ne_event_peddler_regular,"I know your boots, and I know they pay." They open the cart wide.
ne_event_peddler_cold,"I know your boots." They keep the cart half shut and the purse out of sight.
ne_event_patrol_hunting,They are calling a name down the line. Yours.
ne_event_patrol_lax,They are not looking hard. Someone told them not to.
ne_action_talk_down,Talk them down
ne_action_talk_down_info,Name names in security. They might listen
ne_talk_down_ok,You say the names. They look at each other and go back the way they came.
ne_talk_down_fail,You say the names. The wrong ones.
```

(The section comment is a `# ` line. 16 keys: 8 `ne_rep_*`, 2 peddler, 2 patrol, 4 talk-down.) `zh.csv`: same 16 keys in the same order, Chinese text with the same `{0}` placeholder on the 8 `ne_rep_*` lines.

**Rationale:** One line per faction per direction says *why* reputation moved (proposal risk: "players with no rep context"). Amount via `run.$rep`, not `arg.rep`, so fractions show.

**Verification:** V1 (lint checks missing keys and zh ↔ en parity), V2 (en ASCII, 16 keys in each file).

**If this fails:** lint names the missing/extra key; fix in both files.

---

### Step 5: `sim.json` row 28, README, gates

**Objective:** A committed deterministic check on the memory budget, docs, and the full gate run.
**Confidence:** High
**Depends on:** Steps 1–4

**Files:**
- `sim.json`
- `README.md`

**Changes:**

`sim.json` — append after row 27 (keep every existing row byte-identical; remember the comma after row 27):

```json
    { "area": "ne_annex", "kit": ["random0", "random1", "random2"], "bot": "random", "runs": 2000, "seed": 2005,
      "memory": { "carry": true,
                  "expect": { "rep_week": 0, "rep_last_area": 2, "rep_gain_lower": { "min": 1, "max": 200 }, "rep_gain_security": { "max": 200 }, "rep_gain_black": { "max": 200 }, "rep_gain_upper": 0 } } }
```

Why these: carried Annex nights with a random bot spare, feed and give over 2000 runs, so `lower_level` gains land (≥ 1) and the budget cap (≤ 200, never reset since `game.day` is 0) is the thing under test; `rep_gain_upper` must stay 0 in the Annex; `rep_last_area` is the Annex's `area_no`. Do **not** add `talk_down` to `expect.offered`.

`README.md`:
- New section `## The city hears` after `## The rival`: the mapping table (NER thing → faction), the settle rule in player terms (once a night, a chance to be heard, amounts on the trade scale, ±1.5 cap, +2.0 weekly budget per faction, losses never capped by the budget, ceiling at 100, repeat-area halving), the three reads and their thresholds (±50), the memory names, and that nothing changes at a standing of 0.
- `## Testing`: a paragraph for row 28 (fifth memory row): what it carries and what the expects prove; note that the ±50 reads are checked on scratch copies with the bridge seeding `rep.*`, since the bridge is global.
- `## Differences from the original`: bullet — NER nights move the player's faction reputation (the original had none); every balance row plays at a standing of 0.
- `## Files` table: unchanged (no new file).

**Gates (run from the framework folder, `<work-root>` = the worktree path):**

1. Baseline (before any edit, from the base checkout at `e816a7b`): `dotnet run -c Release --project tools/EfSim -- run "<repo-root>" --runs 4000 > <scratch>/baseline.txt` (background; several minutes).
2. After edits: V1 lint, V3 run, then V5 compare `^ne_` rows.
3. V6/V7/V8 scratch copies: copy `<work-root>` to three scratch folders (exclude `.git`, `bin`, `obj`); in each, replace `sim.json`'s `bridge.game` and `runs` as the suite rows say; run `--runs 2000`.

**Verification:** V1–V8, J1–J3.

**If this fails:** a row-28 expect that fails on `min: 1` means gains never landed — check `rep_settle` guards (`arg.n != 0`, chance ≥ 10) before touching thresholds; a `max: 200` failure means the budget cut is missing. README is prose; fix in place.

---

## Verification Plan

> Per-step verification (above) confirms each change in isolation. This section confirms the changes work together end-to-end.

All `dotnet` commands run from `<framework-root>` (`…/Modding/ExpeditionFramework`); `<work-root>` is the worktree path. PowerShell shown; sh equivalents are the obvious `grep -c` forms.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C7, C9, every JSON step | `dotnet run -c Release --project tools/EfSim -- lint "<work-root>" --strict` | exit 0; output ends `0 errors 0 warnings` (regex `0 error`) | JSON typos, unknown effect/param, missing or extra zh keys, memory read-never-written, bad faction name |
| V2 | C7 | `(Select-String -Path "<work-root>/Localization/en.csv" -Pattern '^(ne_rep_(up\|down)_[a-z]+\|ne_event_peddler_(regular\|cold)\|ne_event_patrol_(hunting\|lax)\|ne_action_talk_down(_info)?\|ne_talk_down_(ok\|fail)),').Count` and the same on `zh.csv`; `(Select-String -Path "<work-root>/Localization/en.csv" -Pattern '[^\x00-\x7F]').Count` | 16 and 16; 0 | a key in one locale only; non-ASCII in en |
| V3 | C10, C8 | `dotnet run -c Release --project tools/EfSim -- run "<work-root>" --runs 4000` (background, several minutes) | exit 0; no `FAIL` line; table has 28 `^ne_` rows | run-time text args, unfilled `{`, a `never offered` id, row-28 memory expects |
| V4 | C1, C4 | `(Select-String -Path "<work-root>/ExpeditionFramework/*.json" -Pattern '"reputation":').Count`; `(Select-String -Path "<work-root>/ExpeditionFramework/kit.json" -Pattern '"reputation":').Count`; `Select-String -Path "<work-root>/ExpeditionFramework/*.json" -Pattern 'memory\.rep_[a-z_]+' -AllMatches \| % { $_.Matches.Value } \| sort -u` | 8 total, 8 in kit.json; exactly `memory.rep_gain_black, memory.rep_gain_lower, memory.rep_gain_security, memory.rep_gain_upper, memory.rep_last_area, memory.rep_week` | a stray write outside `run_end`; a memory name beyond the six |
| V5 | C11 | compare `^ne_` rows of V3's output with `<scratch>/baseline.txt` (first 27 rows): per row, `abs(new − base)` for cleared / knocked out / extracted percentages | every delta ≤ 1 point | a read that is not neutral at 0; a settle that changes play |
| V6 | C12, C6 | scratch copy A: `bridge.game` = `{ "luck": 50, "roll_luck": "coin", "rep.security": 80, "rep.black_market": 80 }`, `runs` = rows 1–3 only, `expect.offered` = `["talk_down", "counter", "wait"]`, `expect.packing`/`loot` removed; `dotnet run … -- run "<scratch-A>" --runs 2000` | exit 0, no `FAIL` | talk-down never offered; regular/lax lines with bad args |
| V7 | C12, C6 | scratch copy B: same with `-80` for both factions and `expect.offered` = `["counter", "wait"]` | exit 0, no `FAIL` | cold/hunting lines with bad args; peddler refusing (counter unoffered) |
| V8 | C12, C3 | scratch copy C: `bridge.game` adds `"rep.lower_level": 150`, `runs` = `[{ "area": "ne_sump", "kit": ["random0","random1","random2"], "bot": "random", "runs": 500, "seed": 3001, "memory": { "carry": true, "expect": { "rep_gain_lower": 0 } } }]`, `expect` = `{}` | exit 0, no `FAIL` | ceiling at 100 not applied |
| V9 | C8 | `git -C <work-root> diff master -- sim.json` | only added lines, all after row 27's line (`seed": 2004` block) and the comma added to its last line | an edit to rows 1–27, bots, bridge or expect |
| V10 | C13 | `Select-String -Path "<work-root>/README.md" -Pattern '^## The city hears$','rep_gain_security','reputation' -Quiet`; `-not (Select-String -Path "<work-root>/README.md" -Pattern '[^\x00-\x7F]')` | all True | missing section / testing paragraph / differences bullet; non-ASCII |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 — the only randomness added outside `run_end` is none; inside `run_end` exactly two `dice(` calls, both in `rep_settle`, both after `arg.n != 0` | C2, C11 | needs reading the diff for `dice(` placement relative to guards |
| J2 — every Step 3 hunk is behind `game.rep.X >= 50` / `<= -50` or a ternary whose default equals the old constant (patrol `dc` 8) | C6, C11 | semantic reading of conditions |
| J3 — the chance/cap/budget formulas in `rep_settle` match C2/C3 term by term (sign of `home`, `spent / 5`, halving before clamp, `74 + dice(1, 51)`, `200 - spent`, `cur >= 100`) | C2, C3 | arithmetic reading of expressions |
| J4 — Chinese lines are real translations with the same `{0}` | C7 | language quality |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V4, J1 | 8 `reputation` effects, all in kit.json `run_end` |
| C2 | J3, J1 | formula matches; two guarded draws |
| C3 | J3, V8 | cap/budget/ceiling terms present; ceiling row passes |
| C4 | V4, V1 | six memory names, all written (lint clean) |
| C5 | J3 | pending expressions match the table |
| C6 | V6, V7, J2 | reads offered/pass at ±80; neutral at 0 |
| C7 | V1, V2, J4 | 16 + 16 keys, parity, ASCII en |
| C8 | V9, V3 | rows 1–27 untouched; 28 rows run |
| C9 | V1 | 0/0 |
| C10 | V3 | all checks passed |
| C11 | V5 | ≤ 1 point per row |
| C12 | V6, V7, V8 | three scratch sims pass |
| C13 | V10 | README checks True |

---

## Rollback Plan

Per-step rollback is noted in each implementation step above. If the overall implementation must be abandoned:

1. `{projex-scripts}\projex-abandon.ps1 <repo-root> master projex/2611130143-night-reputation --worktree` (branch deletion is hook-blocked: if the script fails at deletion, leave the branch and report it).
2. Delete the scratch copies and baseline under the scratchpad.
3. No save-format impact: memory names unwritten read 0; no framework change to undo.

---

## Notes

### Deviation
The proposal is `Draft`; `plan-projex.md` § 1 expects `Complete (Accepted)`. The orchestrator directed planning from it with the human-confirmed items (mapping, random impact, limited farming, floating point) and the stated leanings for the rest (Assumptions A1–A11). Revise this plan (`/revise-projex.md`) if the human answers an open question differently before execution.

### Table drift
Writes draw randomness only at `run_end`, after the night is decided, so each night's play is identical to the baseline given the same stream position; but a row's runs share one stream, so the draws shift every later run of that row. Expected drift: within ±1 point (same gate the rival plan used, C10 there). A row beyond ±1 is not a play change if J1/J2 hold — report it, re-run V3 once (same seeds → same result; a different result means nondeterminism elsewhere), and do not retune content to chase it.

### Risks
- `role.boss.rep_rev` reads 0 if role paths don't reach pack `stats`: revolution would then never move, silently. Evidence it works: `role.heard.max_hp` / `role.heard.armor` (kit.json run_start args) and `role.friend.max_hp` in a `when` (rules.json 152) already read pack stats. Low.
- `all_enemies(target.#enforcer)` on a group that includes Kade (`rival`, not `enforcer`): talk-down not offered. Intended.
- Weekly budget uses `game.day` with no save loaded = 0: in the game a settle always has a save. Low.
- Patrol `dc` as an expression string: `check.dc` already takes expressions (`head_home`, `sneak`). Low.
- 4000-run sims take minutes: run in background; don't shorten runs (rare offers).
- Black market loss doubled by the game (−1.0 → −2.0 effective): documented in README; cap is before scaling by design (proposal risk table).

### Split decision
`No split — single scope, 5 steps (heuristic needs > 5), 535 lines / 42 KB; the settle, its flags, its text and its checks are one coupled change.`

### Planning evidence
Read against `master @ e816a7b`: kit.json 195–219, rules.json 136–145 / 219–299 / 300–350, combat.json 363–394, events.json 113–235 / 286–330 / 400–454 / 795–873, areas.json 135–167, enemies.json 716–731, sim.json whole, en.csv section layout; framework README `bdf3b12` § Vocabulary (`reputation`, `game.rep`), § Memory, § ef-sim run (Memory, Bridge); Expr.cs `/` and `clamp`.

### Open Questions
- [ ] none blocking execution (human-unanswered proposal items are carried as Assumptions A1–A11).
