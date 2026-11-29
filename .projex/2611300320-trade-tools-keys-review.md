# Review: trade-tools-keys

> **Status:** Complete
> **Author:** Claude Opus 5.5 (review-projex subagent, pre-execution)
> **Parent:** 2611300305-trade-tools-keys-plan.md
> **Targets:** 1 | **Related Projex:** 2611300305-trade-tools-keys-plan.md (target) | 2611291852-trades-after-dark-imagine.md (upstream: T1, Measuring a trade, Open Unknowns) | 2611300304-trade-eye-first-three-plan.md, 2611300304-trade-eye-other-six-plan.md, 2611300304-trade-deal-plan.md (downstream)

---

## Summary

The T1 plan holds up against NE `master` 927a8ae. Every anchor resolves. Its JSON and CSV text matches the probe byte for byte. A separate rerun with a freshly built ef-sim (EF `main`, same code as 4906d91) gave the plan's base and probe hashes exactly, and the gate passes at +3.27 pp. Two small fixes are needed before execution, each one line. First, a dead rat still reads as `#decoy`, and the plan treats every `rat` as live without saying so. Second, the docs step says the fence carries "8 rounds", but the game gives 2. The lesser items are about how the rows are read and about wording. None of them changes an existing row.

**Verdict counts:** Valid: 0 | Revise: 1 | Expand: 0 | Archive: 0 | Abandon: 0
**Ripple:** 4 referrers. None depends on the two fixes (contained).

---

## Targets

| # | Document | Type | Age | Tier | Verdict | Note |
|---|----------|------|-----|------|---------|------|
| 1 | 2611300305-trade-tools-keys-plan.md | Plan (Ready) | 0 days | Deep | Revise | Executable as written and the gate proof reproduces. Two one-line fixes first: say what happens to a dead rat, and give the fence's rounds as 2, not 8 |

---

## 2611300305-trade-tools-keys-plan.md

> **Verdict:** Revise

**Recon (independent, before deep-read):**

- NE `master` = 927a8ae. The only commit since a9d2ca3 is the `.projex` plans commit. The seven data files are byte-identical to the planner's `a9d2ca3` base copy. The patrol close bf11eac is on `master`. EF `main` has only projex commits after 4906d91, so ef-sim code = 4906d91. EF game-start-reads is executing in a worktree and is not merged.
- `rules.json` `item_tags`: 13 tags + `tool`. `#keycard` = `sec_keycard` alone. `#food` has no `nutrifruit`. `home_dc` is on line 82. `#tool` is read only by the HUD kit line (`areas.json:277`).
- `events.json`: standoff `smoke_slip` ends at :278. Stranger `food` is at :514-525, and its hint is `missing: "#food"`. Vent hint :1016 / `valve` :1038-1049. Cooler :1057-1069. Tainted `clean` :1104-1111. Door `card` (Annex) is not consumed, and has a 15% revoked chance.
- EF docs: an item filter takes a list. `uses.order` = lowest first. `item.#TAG` reads 0/1. `{ "consume": 1 }` consumes the action's item. `info` pieces take `when`. `cases` per-line `args`. `all_enemies(cond)`. All of these exist.
- Decompile: all twelve new ids are registered (`chem_scanner`, `water_test_strip` (sits in `water_test_container`), `med_keycard`, `eng_keycard`, `cmd_keycard`, `marking_pen`, `labeler_blue`, `nutrifruit`, `nutrifruit_seed`, `fillerweed_seed`, `coffee_bean`, `rat`). Start kits from `NewGameData.HandleInitialItem`: the rancher gets 6 rats (`PreBuiltItemHelper.CreateRat` → `DirectoryMaster.Item("rat")`), `kitchen_cleaver`, `labeler_blue` and `marking_pen`. The fence gets 2 × `heavy_pistol_ammo`, the 3 cards and 2 lamps.
- `heavy_pistol_ammo` = `HeavyPistolRound()`: one round per item.
- `HusbandryHelper.OnAnimalDead` only enables `ANIMAL_IS_DEAD_TAG` and changes the sprite. The item keeps id `rat`. EF's `ItemReader` exposes no animal state.

**Reproduction (reviewer's own scratch, ef-sim built from EF `main`, `--runs 4000 --digest --tally`):**

| | Rows | Table hash | Digest hash | Plan says |
|---|---|---|---|---|
| Base (`master`) | 82 | `e0b97f285e102b70` | `72e5885c5a534198` | ✓ same |
| Probe (plan edits) | 97 | `dd72fe1bf9a54ec8` | `7967535c7b9fff5b` | ✓ same |

- Rows 0–81: table, digest and tally identical. `matched.py` with base refs: exit 0, `82/82` twice, `+3.27 pp, bar +3.0: PASS`.
- Lint on base and on probe: `0 error(s), 30 warning(s)`. Run WARN lines go from 58 to 56 (the two "never picked" lines).
- How "probe = plan" was checked: rules/events/kit diffs read against Steps 2–3. The two `sim.json` JSON blocks were found verbatim. All 3 CSVs: the 20 appended lines equal the plan's blocks, with the same keys and the same `{0}` per key, no duplicate keys, CRLF and no BOM.
- ButcherHunt: the planner's `bh-base`/`bh-probe` outputs are byte-identical (25 digests). The reviewer did not rerun it.

**Isolation rows (reviewer, Sump careful, seed 999, 4000 runs; clear / KO):** knife 17.6 / 15.5 | ranch 25.7 / 14.9 | ranch without rats 24.0 / 13.6 | ranch without nutrifruit 25.6 / 14.2 | ranch with cleaver only (no fruit, rats or pen) 21.5 / 15.7 | water 15.6 / 15.7 | water without bottled water 15.7 / 16.0.

**Drift:**

| Assumption/Ref | Then | Now | Impact |
|----------------|------|-----|--------|
| Anchors (`rules.json:8-9,21,80,82`, `events.json:41,278,525,1016,1049,1059-1065,1111`, `kit.json:231-232`, `sim.json` bot rules, last row, `expect.offered`) | a9d2ca3 | Same on 927a8ae: data files unchanged | None |
| Base and probe hashes, gate +3.27 | Planner's probe | Reproduced exactly by the reviewer's build | None |
| Lint count | 30 warnings | 30 on `master`. The orchestrator brief's "existing 31" is wrong: the plan is right | None (brief note) |
| `#decoy` = `rat` is "a live animal" | Implicit | A dead rat keeps id `rat` (`OnAnimalDead` only sets `ANIMAL_IS_DEAD_TAG`). EF cannot filter it. The rancher's trade is meat, so dead rats are a normal thing to own. "Let one loose" / "It bolts across the floor" would show for a carcass | Minor: needs a stated decision |
| Step 7 balance text: "the fence's 8 rounds" | Imagine doc ("2 `heavy_pistol_ammo` (8 rounds)") | The game gives 2 single rounds (`HeavyPistolRound`). The kit's `count: 2` is right; the docs sentence is wrong | Minor: a wrong fact in a shipped doc |
| Risks: "decoy is the strongest single key (+8 pp)" | Probe numbers | Isolation: the cleaver alone (A2's estimated facts) gives about +4 pp. Rats and nutrifruit give about +2–4 pp each, and the two overlap. The +8 pp is not the decoy's | Minor: wrong attribution, read by T2 |
| `water_test` measured by rows 82/87/92 | Implicit | Bots pick `clean` before `test_water`, and the water/chem/farm kits carry `#water`. The strip and assay path at `tainted` is offered but rarely pressed. Isolation: with the water removed, the numbers barely change (15.7 vs 15.6) | Minor: a reading note |
| Stranger hint | "Hints widen where a new tool does the hint's job" | The `stranger` hint stays `missing: "#food"`, although `#seeds` now does food's job there | Minor |
| Header counts | "9 files (5 data, 3 locales, 4 docs)", "8 new item tags" | Body: 11 files (4 data + 3 CSV + 4 docs; Step 8 says 11), 7 new tags | Minor (cosmetic) |
| "Two rules each, matched by text" | careful/greedy | The same two rule texts appear in 8 bots (`sim.json:206/212, 233/239, 261/268, 290/296, 318/326, 349/355, 384/390, 419/425`). Only `careful` (:206/:212) and `greedy` (:290/:296) may change | Minor (executor clarity) |

**Checks:** Validity: ✓ (the gap is real; the bag-only approach still fits; no prerequisite moved) | Accuracy: ✗ (the 8-rounds claim, the +8 pp attribution, the header counts) | Completeness: ✗ (no decision on dead rats) | Value: ✓ (cheap, gate-safe, and the base the three downstream plans build on)

**Challenges:**

- *Does EF game-start-reads landing mid-way threaten the plan?* → held. Step 1 builds one ef-sim from `main` and keeps it. If the base hashes differ, Step 1's fallback already says to re-read the anchors and treat the new base as the reference. T1 reads no `game.start.*`.
- *Can a real save see the new buttons wrongly?* → landed (minor). A dead rat shows the decoy, and its text says the animal runs. A spent strip also shows `test_water`, but A1 already accepts that case. The dead-rat case has no matching assumption.
- *If authored fresh today, would the rows measure each key?* → landed (minor). The bot order hides the strip path behind `clean`, and the rancher's gain is mostly cleaver + food, not the decoy. The numbers are right; the reading in Step 7 and the Risks section would mislead T2.

**Actions:**

Must fix before execution:

- [ ] Assumptions: add **A5**. In the game a dead `rat` (`ANIMAL_IS_DEAD_TAG`) still reads as `#decoy`, and EF cannot filter on it. Pick one: (a) accept it like A1's spent strip, add a J3 line and a `docs/rules.md` note ("a dead rat still shows the button"); or (b) make `ne_decoy_ok`/`ne_decoy_fail`/`ne_action_decoy_info` hold for a carcass (thrown, its smell draws them). That needs new text in all 3 locales, and the probe hashes change only for the new rows. Executing without a recorded choice ships wrong fiction silently.
- [ ] Step 7 item 4: "the fence's 8 rounds" → "the fence's 2 rounds" (one round per `heavy_pistol_ammo`, as the kit already has).

Lesser (fix while revising, or accept):

- [ ] Risks and Step 7 balance reading: the rancher's +8 pp splits into cleaver ≈ +4 (A2's estimated facts), with nutrifruit as food and the decoy each ≈ +2–4, overlapping. Say this so that T2 (which "should report the rancher row first") does not credit the decoy.
- [ ] Step 7 `docs/testing.md` row notes: careful/greedy pick `clean` before `test_water`, so the water/chem/farm rows rarely spend a strip. A kit with no water hardly moves (15.7 vs 15.6 Sump careful). Leave the order or swap it, but say which.
- [ ] Optional: stranger hint `"missing": ["#food", "#seeds"]`. This follows the plan's own hint rule. It changes no existing row, but the new rows' log lines change, so the probe hashes would need re-taking.
- [ ] Step 5 item 2: "inside the `careful` and `greedy` bot objects only. The same two rule texts are in 8 bots".
- [ ] Header: "11 files (4 data, 3 locales, 4 docs)", "7 new item tags".
- [ ] Optional, to match the brief: run ScanCheck on the `SelfTests` install too, not only the plain one. No C# changes, so the result is expected to be the same.
- [ ] Optional: J3 gets "the `kitchen_cleaver` passes `packing.needs` in the game". EF tags it `melee` (`main.json:27`), and `ItemReader` makes melee-tagged items `#weapon`. This is the imagine doc's Open Unknown, and nobody has played it.

---

## Ripple

> Referrers of the non-Valid target, found by filename search across NE, EF, ZF, MrsHalloran and ButcherHunt. Depth 1.

| Referrer | References | Its verdict | Disposition |
|----------|------------|-------------|-------------|
| 2611291852-trades-after-dark-imagine.md | target (Plans from this doc) | Revise | Informational. Its "(8 rounds)" for the fence start is the same wrong fact. Nothing to re-verdict |
| 2611300304-trade-eye-first-three-plan.md | target (Requires; Step 0 reads T1's kit names and rows) | Revise | Informational. It anchors on kit and event ids, which don't change. Its A2 (no guide items in T1 kits) holds |
| 2611300304-trade-eye-other-six-plan.md | target (Related) | Revise | Informational. It does not depend on the decoy or on the fence's round count |
| 2611300304-trade-deal-plan.md | target (Requires kits `water`, `chem`, `ranch`, `fence`) | Revise | Informational. Kit names don't change. It does not read the decoy, the strips or the fence's rounds |

---

## Open Questions

- [ ] Dead rat as decoy: (a) accept and document, or (b) write text that holds for a carcass? This is a detail, not a design change: the orchestrator can pick. The reviewer leans toward (a). It matches A1's handling of spent strips and adds no new text.
- [ ] Orchestrator brief: the NE lint baseline is 30 warnings on `master`, not 31. Correct it for the other units.
