# Non-Lethal Takedowns

> **Status:** Complete (Accepted)
> **Author:** Claude Opus 5.5 (projex propose subagent)
> **Parent:** User
> **Related Projex:** 2611131903-non-lethal-takedowns-plan.md (plan) | 2611131903-non-lethal-takedowns-walkthrough.md | 2611122348-night-reputation-proposal.md | 2611130143-night-reputation-walkthrough.md | 2611130031-night-ledger-rival-plan.md | 2611120214-combat-depth-foes-and-bosses-imagine.md | 2611120240-content-expansion-synthesis-eval.md

---

## Summary

A person (`#human`, not `#boss`) brought to 0 HP by a non-lethal hit (soft round or stun weapon) is **down, not dead**. After the fight a new `subdued` choice asks what to do with them: take their gear (they may wake and come back), leave them be (mercy, no loot), or finish them (greed, noise). Detection stays tag/stat-based, not name-based. Everything is pack data; **no framework change needed**.

**Recommendation:** Option B (subdued state + post-fight choice), with Option D's item tagging and a soft-round damage retune. Name matching rejected (see § Detection).

---

## Problem Statement

### Current State

- **Detection (game → framework → NER):**
  - Game tags rounds only: `AmmoBoxHelper.NON_LETHAL_AMMO` on `small_pistol_ammo_nl`, `heavy_pistol_ammo_nl`. Framework `src/Game/ItemReader.cs` `KindOf()` → `kind` 2 + tag `non_lethal`.
  - Weapons: game has no non-lethal tag. Framework standard kit (`ExpeditionFramework/ExpeditionFramework/main.json` `item_stats`) already gives `stun_baton` (d4, +1), `tazer` (d3), `stun_gun` (d3, +1) the stat `stuns: 1`. Gunsmith pack (`gunsmith.json`) tags `gsx_ll_pistol`, `gsx_riot_gun` `non_lethal`.
  - NER `rules.json` `load_gun`: `item.round_soft = with.#non_lethal || item.#non_lethal`.
- **Effect today (`combat.json`):**
  - `shot_hit`: soft → `dmg = max(1, dmg/2)`, then armor; 50% stun (`run.stun` → `staggered` intent via `after_hit`).
  - `swing_hit`: `stuns` → 50% stun; damage unchanged.
  - Kit `on.defeated`: `run.kills +1`, `{self}_down` line (most say dead: "The baton dies with a fizz. So does its owner."), `drop`, morale break. **No branch on how the target went down.** A soft takedown kills exactly like a hard one.
- **Mercy machinery already exists:** `surrender` event (`events.json`) → `spare` (ledger mercy +1, gives loot, 30% tip, enforcer → `rival_begin` outcome 2) | `finish` (greed +1, `rep_robbed` +1, alarm 2, `kills` +1, drop). `run_off` puts humans on the `fled` list; `bring_back` (25% in `standoff` with `comeback`) returns them at half HP with a friend.
- **Reputation (`kit.json` `run_end`):** lower level `25 × ledger_mercy − 25 × rep_robbed`; security only Annex cleared (+50) / loud (−75). Per-kill settlement was rejected (2611122348-night-reputation-proposal.md: farmable, log spam).
- **Supply:** NER loot tables carry no NL ammo and no stun weapon. NL ammo/tazers come only from the player's home stock (shops, starts). `sim.json` kits have none.

### Gap

Non-lethal gear is a pure damage tax with a stun bonus. Nothing in the night, the ledger, the city or Kade notices whether you killed. The human asked to make it "part of players choices".

### Why Now

Ledger, rival and reputation all landed (closed plans above), so a "down, not dead" outcome has three existing consumers to feed without new systems.

---

## Detection: name matching vs tags

Human's idea: infer non-lethal from item names containing "non-lethal". Checked against the game:

| Item | en name (game `resources.assets`) | zh | Name match? | Already detectable? |
|---|---|---|---|---|
| `small_pistol_ammo_nl` | ".22 SR Ammunition (Non-Lethal)" | ".22 SR弹药（非致命）" | ✓ | ✓ tag `non_lethal` |
| `heavy_pistol_ammo_nl` | "10mm Ammunition (Non-Lethal)" | "10毫米弹药（非致命）" | ✓ | ✓ tag `non_lethal` |
| `tazer` | "Tazer" | — | ✗ | ✓ `stuns: 1` |
| `stun_baton` | "Stun Baton" | — | ✗ | ✓ `stuns: 1` |
| `stun_gun` | "Stun Gun" | — | ✗ | ✓ `stuns: 1` |
| `gsx_ll_pistol`, `gsx_riot_gun` | Gunsmith | — | ? | ✓ tag `non_lethal` |

Verdict: **don't name-match.**
- Catches only the two rounds the game already tags; misses every stun weapon.
- Names are localized (game ships en, zh, pl, …); a string list per language breaks on any new locale or rename.
- Needs a framework C# change: expressions have no string-contains function, and `ItemReader` would have to read `GetDisplayName()`.
- Data already does it better: framework `item_stats` "merge per item … tags add up" (framework README § Patching), so NER can add `"tazer": { "tags": ["non_lethal"] }` etc. in its own `rules.json`. Explicit id list, language-free, extensible by any pack.

Not counted non-lethal: `pipe_weapon`, `crowbar`, other blunt (they kill in-game too; `baseball_bat` appears in game spawn lists but is not in the item directory or the framework kit). Fists / gun butt: open question.

---

## Proposed Change

**Pack extensibility (user requirement, 2026-11-13):** any pack must be able to make its own weapon or ammo non-lethal with no NER or framework change, by giving it the `non_lethal` tag in its `item_stats` (`{"my_taser": {"tags": ["non_lethal"]}}`); tags merge per item across packs, as Gunsmith Expansion's `gsx_ll_pistol` / `gsx_riot_gun` already do. So every non-lethal test in NER logic reads the tag (gun: `item.#non_lethal`; round: `with.#non_lethal`; melee: `item.#non_lethal || item.stuns`), never a list of item ids; NER's own stun weapons get the tag through NER's `item_stats` the same way. Plan must add an ef-sim row or scratch check with a pack-tagged item, and the README must document how a pack opts an item in.

### Overview

1. One "soft" flag per hit: `shot_hit` sets `run.soft = item.round_soft`; `swing_hit` gets a `soft` param (`item.#non_lethal || item.stuns`); gun butt, `weak_hit` blast, everything else set 0.
2. Kit `on.defeated` branches: `run.soft && self.#human && !self.#boss` → **subdued**: soft down line, `list_add subdued`, no `drop`, `run.subdued +1` (not `run.kills`). Morale break unchanged. Else today's path.
3. `combat_end` (won): after the surrender prompt, if `list_size(subdued) > 0` → event `subdued`.
4. Consumers: ledger, rival, reputation, comeback — via existing effects.

### Approach Options

#### Option A: Subdued = surrendered
- **Description:** Soft takedown of a human just `list_add surrendered`. Existing `surrender` event handles it.
- **Pros:** Smallest diff (~10 lines + 2 text keys). Ledger, rep, rival wiring reused untouched.
- **Cons:** Wrong fiction ("empties their pockets … backs away" for someone out cold). "Let them go" gives full loot + 30% tip → non-lethal becomes strictly better loot than killing (spare pays drop + half credits + tip; kill pays drop + credits). No cost beyond damage.
- **Effort:** Low.

#### Option B: Subdued state + own post-fight choice (recommended)
- **Description:** New `subdued` list and event. Choices (all apply to every subdued body):
  - **Take their gear** — `drop` as a kill would. They wake: `list_add fled` (may `bring_back` later tonight, at half HP with a friend). No ledger change. Enforcer → `rival_begin` outcome 2 (walked away). Trade: loot now, risk later.
  - **Leave them be** — no loot. `ledger_mercy +1` (→ lower level via existing settle). Not added to `fled`. Enforcer → `rival_begin` outcome 2. Trade: lose the drop, gain mercy/rep/Kade.
  - **Finish it** — as surrender `finish`: `ledger_greed +1`, `rep_robbed +1`, `alarm 2`, `kills +1`, `drop`. Trade: full loot, no comeback, cost greed/noise/rep.
- **Pros:** Real three-way choice with a cost on every branch. Distinct fiction. Reuses `fled`/`bring_back`, ledger, `rep_settle`, `rival_begin` as-is.
- **Cons:** New event + ~12 en/zh keys. Interaction with surrender event in the same fight (two prompts back-to-back) needs ordering. "Take gear" without greed may read as free.
- **Effort:** Medium (data only; sim rows + README).

#### Option C: Ledger-only
- **Description:** Soft takedown keeps today's kill/drop, ticks `run.ledger_mercy` and swaps the down line.
- **Pros:** Tiny.
- **Cons:** No decision: mercy auto-farmed by picking a tazer. Not "player choice". Lower-level rep becomes gear-farmable (same reason per-kill rep was rejected).
- **Effort:** Low.

#### Option D: Tagging + tuning (companion, not standalone)
- **Description:** NER `item_stats` add `non_lethal` to `tazer`, `stun_baton`, `stun_gun` (so one check `#non_lethal` covers guns, rounds, melee). Retune soft rounds: armor currently applies **after** halving, so vs armor 1–2 soft rounds fall to ~35–40% of normal (table below). Candidates: soft ignores armor (rubber → blunt trauma) or `dmg × 2/3`. Add NL rounds (low weight) to `ne_drop_enforcer_kit` and `stun_baton` to enforcer drops (they carry batons in their own lines).
- **Pros:** Makes non-lethal viable in the Annex/Foundry; gives a source inside NER.
- **Cons:** Touches balance table → needs EfSim reruns; loot changes need the Gunsmith/no-Gunsmith loot cases rechecked.
- **Effort:** Low–Medium.

Expected damage per landed hit (computed from `val.gun_damage` and `swing_hit` formulas), hard / soft:

| Gun bracket | armor 0 | armor 1 | armor 2 |
|---|---|---|---|
| firepower ≤20 (1d6+2) | 5.5 / 2.5 | 4.5 / 1.67 | 3.5 / 1.17 |
| ≤35 (1d8+2) | 6.5 / 3.0 | 5.5 / 2.12 | 4.5 / 1.5 |
| ≤50 (1d10+2) | 7.5 / 3.5 | 6.5 / 2.6 | 5.5 / 1.9 |
| ≤70 (2d6+3) | 10 / 4.75 | 9 / 3.75 | 8 / 2.78 |

Melee per hit, armor 0 / 1 / 2: tazer 2.0 / 1.33 / 1.0 · stun_baton 2.5 / 1.75 / 1.25 · combat_knife 3.5 / 2.67 / 2.0. Enforcer (16 HP, armor 1) ≈ 9 tazer hits, ≈ 8 soft 1d8 shots (vs 3). Today soft is near-unusable vs armor; the 50% stun partly pays for it.

### Recommended Approach

**B + D.** B is the only option where every branch costs something (loot, safety, or ledger/noise), matching "choices, not stats". D makes it playable outside the Sump and removes the name-matching need. A is a fallback if scope must shrink (accept the loot exploit or zero out spare's tip for subdued). C rejected (auto-farm).

Feeds per branch:

| Consumer | Take gear | Leave them | Finish |
|---|---|---|---|
| Ledger | — | mercy +1 | greed +1, noise +2 |
| Lower level rep | — | +0.25 (via mercy) | −0.25 (via `rep_robbed`) |
| Security rep (Annex) | open Q | open Q | — |
| Kade (enforcer) | `rival_begin` 2 | `rival_begin` 2 | none (dead) |
| Comeback tonight | on `fled` | no | no |
| Loot | full drop | none | full drop |

Kade himself: already never dies (`ne_enemy_rival.on.defeated` → outcome 3), so a soft takedown of him stays outcome 3; optionally a memory flag (`memory.rival_soft`) for a line about it — open question.

---

## Impact Analysis

### Affected Areas
- `combat.json`: `shot_hit`, `swing_hit` (+`soft` param), `melee`/`gun_butt` interactions, `weak_hit`, kit `on.defeated`, `on.combat_end`, `combat_start` (`list_clear subdued`), `combat_end` loss path (clear list — subdued bodies left behind when you flee: treat as "left"? see Open Q).
- `events.json`: new `subdued` event (3 choices).
- `rules.json`: new `subdue_*` effects (or inline), `item_stats` tags (D), soft-damage formula (D).
- `loot.json` (D): NL rounds, `stun_baton` in enforcer drops.
- `kit.json` `run_end`: only if security term adopted.
- `Localization/en.csv`, `zh.csv`: generic soft down line (`ne_down_soft`, 2–3 variants, `{0}` name; avoids 15 per-enemy keys), subdued prompt + 3 labels + 3 infos + 3 outcome lines; optional rival line.
- `sim.json`: kit with tazer / NL ammo; row checking `subdued` offered and `run.subdued` reached; memory row unchanged.
- `README.md`: Ledger table (mercy/greed sources), The rival, The city hears, Differences.

### Dependencies
- None on the framework. Verified: `list_add` takes any entity (`Builtins.cs` 538); `cast from_list` rebuilds by id via `Combat.Make` (518–534), so a defeated entity on `fled` comes back fresh; `item_stats` tags merge across packs.
- To confirm in plan: `defeated` fires synchronously inside `damage` (so `run.soft` set before `land_hit` is still current); `for_each in: subdued` + `bind self … drop` works on defeated entities as on removed surrendered ones.
- Name matching, if ever wanted anyway, would be a framework `ItemReader` change (dependency, not recommended).

### Risks
| Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|
| Soft flag stale across hits (bleed, blast, enemy turn) | Med | Wrong down path | Set `run.soft` on every damage path; reset in `land_hit` after `damage` |
| Mercy farmable with a tazer | Med | Rep inflation | Mercy only on "leave" (gives up loot); rep weekly budget/fade already cap gains |
| Two prompts (surrender then subdued) in one fight | Med | Clunky UI | Merge into one event when both lists non-empty, or order surrender first |
| Balance table drift from D | High | README table stale | EfSim rerun all rows; soft rows separate so baseline rows stay at today's kits |
| `fled` comebacks spike with "take gear" | Low | Harder Annex | Comeback already capped at 25% per standoff; monitor in sim |
| Dead-sounding `{self}_down` lines on subdued | — | Fiction | Generic soft line replaces them on that path |

### Breaking Changes
None for saves: new `run.*` vars only; memory unchanged unless rival flag adopted. Balance rows with no soft gear play identically (B alone); D changes loot → table rerun.

---

## Open Questions

- [x] Security rep: should an Annex night with ≥1 subdued and 0 lethal human kills add a "clean work" term to the existing once-a-night security settle (e.g. +25), or stay out (per-kill style rejected before)? **Answer (user, 2026-11-13):** Security rep: yes, small — one "clean work" term in the existing once-a-night security settle (e.g. +25), never per takedown.
- [x] "Take their gear": neutral (as proposed) or `ledger_greed +1` / `rep_robbed +1` (robbing the helpless)? **Answer (user, 2026-11-13):** "Take their gear": counts as robbing the helpless — `ledger_greed +1` and `rep_robbed +1`.
- [x] Fleeing / smoke-running / KO with subdued bodies on the floor: count as "left them" (mercy, no loot) or nothing? **Answer (user, 2026-11-13):** Fleeing / smoke-running / KO with subdued bodies left: counts as nothing (neither mercy nor kill).
- [x] Fists and gun butt: non-lethal (no weapon) or lethal as today? **Answer (user, 2026-11-13):** Fists and gun butt: non-lethal.
- [x] Soft-round retune: ignore armor, ×2/3, or leave halving and accept the cost? **Answer (user, 2026-11-13):** Soft-round retune: apply armor before halving, so soft rounds land at ~half damage.
- [x] Bosses downed softly: flavor line only, or out of scope? **Answer (user, 2026-11-13):** Bosses downed softly: flavor line only.
- [x] Animals/machines: soft hits keep stunning drones and rats as now, or stun only living things? **Answer (user, 2026-11-13):** Animals/machines: soft hits keep stunning; subdued applies to `#human` only.
- [x] Kade: record soft takedowns (`memory.rival_soft`) for a distinct return line, or keep outcome 3? **Answer (user, 2026-11-13):** Kade: record soft takedowns (`memory.rival_soft`) and give him a distinct return line.
- [x] Add NL rounds / stun baton to NER loot (D), or keep non-lethal gear home-sourced only (scarcer, a stronger cost)? **Answer (user, 2026-11-13):** Loot: add rare non-lethal rounds to enforcer drops (D).

---

Resolution (2026-11-13): built as Option B + D in `2611131903-non-lethal-takedowns-plan.md`, squash `b05fb2c` on master; walkthrough `2611131903-non-lethal-takedowns-walkthrough.md`. Not covered by sim: the clear-on-loss/flee path, the soft-boss path, and the comeback line for a stripped person (listed as follow-ups in the walkthrough).

## Next Steps

If accepted:
1. Resolve open questions (esp. take-gear greed, security term, soft retune).
2. `/plan-projex.md` from this proposal: B core first (soft flag, defeated branch, subdued event, text), D second (tags, retune, loot).
3. EfSim: lint, new soft-kit rows, full rerun; update README tables and Differences.

---

## Appendix

### Research / References
- Game decompile: `CreateStunGun` (WEAPON/MIDLINE, gun audio), `Tazer` (MELEE_WEAPON), `StunBaton` (MELEE_WEAPON, contraband); `SmallPistolRoundNonLethal` / `HeavyPistolRoundNonLethal` set `NON_LETHAL_AMMO`. Names from `Probably Stolen_Data/resources.assets`.
- Framework: `src/Game/ItemReader.cs` (`KindOf`, tag add), `src/Core/Builtins.cs` (`cast`, `list_add`), `src/Core/ExpeditionRun.cs` `Defeat()`; README § Vocabulary (hooks, item tags), § Patching (item_stats merge).
- Prior: 2611120214-combat-depth-foes-and-bosses-imagine.md (non-lethal exits; soft round as Lockdown phase-2 key); 2611122348-night-reputation-proposal.md (per-kill rep rejected).

### Alternatives Considered
- **Name matching** ("non-lethal" / "非致命" in display name): rejected — see § Detection.
- **Separate `ledger_spared` counter** instead of mercy: rejected for v1; mercy already drives boss/final/log lines and lower-level rep, a fifth counter needs its own line set.
- **Per-takedown reputation**: rejected for the same reasons per-kill rep was (farmable, log spam).
- **Subdued humans rejoin the fight later in the same room**: rejected; `bring_back` across rooms already models it with less noise.
