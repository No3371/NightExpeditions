# Patch: Healing Shots Match Their Price

> **Status:** Complete
> **Author:** Claude Opus 5.5 (agent)
> **Parent:** User
> **Directive:** "Pink injector is more expensive than bandages, so should its effect. Synaprest worth like 10x, so it should be a extremely powerful healing item. Immunivax is about 4x." Earlier: "Drugs are expensive you know ... The p/r is kinda low."
> **Source Plan:** Direct
> **Result:** Success (band question left open, see Notes)
> **Related Projex:** none

---

## Summary

Game prices (decompile, `unitValue`): bandage 8 | hemostatic / topical bandage 16 | tilapia graft 24 | blood bag 33 | rubbing alcohol 35 | salve 80 | blue blood bag 250 | pink injector 50 | Immunivax 160 | Synaprest 350. Ratio to a bandage: pink 6.25x, Immunivax 20x, Synaprest 43.75x. That is well above the user's "4x / 10x". The user's figures fit the price relative to the pink better (Immunivax 3.2x, Synaprest 7x).

Bandage in NE: 1d6+2 (EF `main.json` item_stats), plus the `use_medicine` d20 (15+ adds 2, 1–3 halves). That averages about 5.5 on a 30-health bar (`max(10, 30 - wounds*2)`). An enemy blow averages 2–5, a boss blow 3.5–5.

Health caps at 30, so no shot can heal its full price in bandages (Synaprest would need about 240). Tuned instead so each shot is clearly stronger than the one below it, with the user's multipliers counting status value:

| Shot | Old | New | Bandages' worth |
|---|---|---|---|
| Pink | 1d4, mend 1 ×4, 2 rooms | 2d4, mend 1 ×8, 3 rooms | ~2.4 (all healing) |
| Immunivax | cure sick, 1d4, Immune | cure sick, 3d6+3, Immune | ~2.5 heal + night-long guard ≈ 4 |
| Synaprest | cleanse, 1d6, Clean 3 rooms | cleanse, heal to full, Clean 3 rooms, **once a room** | up to ~5 heal + cleanse + Clean ≈ 10 |

Identities: pink = slow mender taken early | Immunivax = night guard against water and cuts | Synaprest = emergency full reset. Synaprest's use condition (something to clear, or hurt) is kept: it gates the button on "can do something", and the player decides when to spend it. The new `once` stops two Synaprests refilling the bar twice in one boss fight. The shot keeps its action cost, so the boss gets its round.

## Changes

- `ExpeditionFramework/consumables.json`: `inject_cleanser` gets `"once": true` and heals `player.max_hp`, with a rationale comment (prices, the 30 cap, and once a room rejected against an unlimited refill). `inject_immune` heals `dice(3, 6) + 3`. `inject_regen` heals `dice(2, 4)` and sets `run.mend_left` to 8.
- `ExpeditionFramework/rules.json`: `mending` lasts 3 rooms (was 2).
- `Localization/{en,ja,zh}.csv`: the `ne_action_inject_{cleanser,immune,regen}_info` lines now say heals to full / once a room, heals a good deal, and keeps healing. Placeholders stay `{0}` only.
- `docs/consumables.md`: table rows updated, and a new section "What the healing shots are worth" (prices, heals, identities, why once a room).
- `docs/extending.md`: the cleanser row says heals to full, once a room.
- `docs/balance.md` "Combat consumables": new figures, the bot rule thresholds, the old figures, and the band status.
- `sim.json` `doser` / `doser_p`: Synaprest at ≤35% health (was bleeding and ≤60%), Immunivax when bleeding or at ≤50% (was bleeding only), pink at ≤65% (was ≤60%). Still seven drug rules.

## Verification

ef-sim built from EF `main` 29c4ca7 (a `git archive` copy in scratch, so the EF tree was not touched).

- Lint: `lint night_expeditions: 0 error(s), 31 warning(s)`, the same set as the base.
- `run --runs 4000 --digest --tally`: `ef-sim night_expeditions: all checks passed`. Digests for rows 0–60 are identical to base master d9ac033, and only 61–63 differ.
- `tools/matched.py`: `gate: matched Foundry KO - Annex KO = +3.91 pp, bar +3.0: PASS`.
- `tools/rumour_keys.py`: `missing: 0, never said: 0, story mismatches: 0`.
- NE Release build: succeeded, 0 warnings, 0 errors (scratch `InstallDir`).

Re-run after rebasing onto master 0b3b10b (keypad: one locker a night):

- Lint: 38 warnings on both master and the branch, the same set. The 7 new ones come from master's keypad change (`intel[5].told_args` / `told_description`, `codes.locker.per_area`), which needs EF work not yet on EF `main`.
- `run --runs 4000 --digest --tally`: all checks passed. Digests for every row except 61–63 match master 0b3b10b, and the doser and twin figures are the same as before the rebase.
- `matched.py`: `gate: matched Foundry KO - Annex KO = +3.88 pp, bar +3.0: PASS` (master's keypad change moved the gap from +3.91).
- `rumour_keys.py`: pass, `placeholder mismatches: 0`. Release build: succeeded.

Doser rows at 4000 runs (KO / clear):

| Row | Twin | Before | After | Kept before → after |
|---|---|---|---|---|
| 61 Sump careful | 8.4 / 41.6 | 2.5 / 52.0 | 0.4 / 56.5 | 30% → 5% |
| 62 Foundry careful | 22.7 / 32.3 | 15.1 / 41.3 | 4.5 / 55.2 | 67% → 20% |
| 63 Foundry pushing | 40.2 / 43.7 | 29.1 / 54.3 | 14.1 / 74.5 | 72% → 35% |

**Status:** PASS

## Notes

- **Band out of range:** the Foundry rows (the band's target, 40–95% kept) now sit below it. Isolation runs, rows 61–63 only, 4000 runs:
  - only Synaprest's full heal (others old): Foundry 8.8 / 21.6 KO, so careful keeps 39%.
  - only the new pink (others old): 12.1 / 22.8.
  - old bot rules with the new shots: 5.7 / 17.1.
  - a softer set (Synaprest 3/4 max, Immunivax 2d6+4, pink 6 mends): 5.3 / 16.1.

  Any "extremely powerful" Synaprest breaks the careful row, so the band and the user's directive conflict. Kept the directive and left the band open in `docs/balance.md`.
- The full drug kit costs about 760 credits, about two careful Foundry nights' finds (333).
