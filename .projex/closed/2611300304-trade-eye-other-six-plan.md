# The trade eye, phase 2: aquafarmer, hydroponic farmer, fence, apprentice, rock bottom, gunsmith read the room

> **Status:** Complete
> **Completed:** 2026-11-30
> **Walkthrough:** 2611300304-trade-eye-other-six-walkthrough.md
> **Log:** 2611300304-trade-eye-other-six-log.md
> **Author:** Claude Opus 5.5 (plan-projex subagent)
> **Parent:** 2611291852-trades-after-dark-imagine.md
> **Source:** Orchestrator (Track A, T2, Q5: "then the rest") from 2611291852-trades-after-dark-imagine.md § T2
> **Related Projex:** 2611300304-trade-eye-first-three-plan.md (phase 1; Requires: values, hooks, tally, `EYE_TWINS`) | 2611300256-game-start-reads-plan.md (ExpeditionFramework E1/E3/E5; Requires) | 2611300305-trade-tools-keys-plan.md (T1: `fence` and `farm` kits and their base rows, stranger `seeds`) | 2611300304-trade-deal-plan.md (T3; executes after this plan: its `start.fence` rows read the fence's eye) | 2611300320-trade-eye-review.md (review; revised per it) | 2611291403-room-traits-ahead-plan.md (EF), 2611291403-tight-rooms-plan.md, 2611291759-margin-tiers-plan.md (Ready, not executed: not depended on)
> **Worktree:** Yes
> **Reviewed:** 2026-11-30 — 2611300320-trade-eye-review.md — Verdict: Revise (M1: must execute before T3, whose `start.fence` rows it moves)

---

## Summary

Phase 1 defined all nine `val.trade_X` and gave three trades an eye. This gives the other six theirs, on the same hooks and the same rule: every effect behind a trade value that reads 0 in every existing sim row.

| Trade (`val.trade_X`) | Sees | Gives |
|---|---|---|
| Aquafarmer (`trade_aquafarmer`) | `sunken`; the snapper (a water animal) | Dive +3; never jumped by a snapper group; sneak +3 against it |
| Hydroponic farmer (`trade_hydroponic_farmer`) | `vent`; the Foundry's hazard; `tainted` | Dash +2; Foundry hazard +2 (lines say "you smelled it coming") |
| Fence (`trade_fence`) | lockers (whose mark), the peddler | Locker owner shows up half as often; peddler pays her 84% (not 80%) |
| Apprentice (`trade_apprentice`) | customers: the stranger, security deserters | Stranger *give* / *food* / T1's *seeds* and `talk_down` 2 easier |
| Rock bottom (`trade_rock_bottom`) | Sump people | Never jumped by an all-human Sump group |
| Gunsmith (`trade_gunsmith`) | guns | Standoff line: how many of them carry, and which guns are neglected. Information only |

**Scope:** NE only: `ExpeditionFramework/{rules,events,enemies}.json`, `Localization/{en,ja,zh}.csv`, `sim.json`, `tools/matched.py`, `docs/{rules,balance,testing,extending}.md`.
**Estimated Changes:** 10 files; 3 values extended, 1 enemy tag, ~10 branches/terms, 10 text keys × 3, ~9 sim rows.

---

## Objective

### Problem / Gap / Need

After phase 1 six vanilla starts still read nothing at night. T2's point is that every trade feels seen (imagine doc § T2: "All 10").

### Success Criteria

- [x] C1 Each of the six trades has its edge and line(s) as in the Summary, behind its `val.trade_X` (directly or through `eye_*`).
- [x] C2 10 text keys, three locales, identical line numbers and placeholders; lint 0 errors, warnings = W0.
- [x] C3 Identity: every row present before this plan (phase 1's twins included) has a byte-identical table line and digest; gate = G0 PASS; ButcherHunt and EF samples identical.
- [x] C4 New twin rows: `eye_reads` > 0 in each, 0 in all older rows except phase 1's twins (unchanged values); the gunsmith twins' table lines (cleared, KO) equal their base rows' (information only).
- [x] C5 Numbers and band verdict in `docs/balance.md` § The trade eye.
- [x] C6 Docs updated; NE builds, ScanCheck, `rumour_keys.py`, `zoh_members.py` as phase 1 V11.

### Out of Scope

- `next.*` ("a room ahead" for the farmer), margin tiers, `adv`: Ready plans, not executed (Notes).
- "Spots edible finds", "which bottle finds are basewater", locker tier before the tool: find-side reads (T4).
- Enemy weapon condition as a mechanic (enemies have no jam in NE): the gunsmith's eye is a line.
- Annex rows; EF changes.

---

## Context

### Current State (re-read at Step 0 against `master` after phase 1)

- Phase 1 hooks: `val.eye_unjumped` and `val.eye_sneak` (`rules.json` values); `trade_eye_unjumped` (lines before a standoff a trade can't be jumped into) and `trade_eye_standoff` (lines after the foes are described); `EYE(K)` = hint `say` + `add run.eye_reads 1`; `EYE_TWINS` in `matched.py`.
- `sunken` `dive`: `"mod": "val.light + val.sick + 1"`, DC 12. `vent` `dash`: `"mod": "val.sick"`, DC 12. `hazard` (`rules.json`): `"mod": "val.light + val.sick"`, DC `run.hazard_dc + arg.harder`. `run.area_no`: Sump 1, Annex 2, Foundry 3, Commissary 4.
- `locker_owner` (`rules.json`): `dice(1, 100) <= arg.percent` → `claimant`; called with 10/15/35 from `locker`.
- Peddler values (`events.json`): `peddler_asks` `run.peddler_wary ? 100 : 85`, `peddler_pays` `run.peddler_wary ? 60 : 80` ("pays a little less than he asks"). The sim prices nothing (bridge).
- `stranger`: `give` DC 8, `food` DC 10 (both only at lower level −50 < rep < 50). `talk_down` DC 7 (only at security ≥ 50 against all-enforcer groups: no balance row sees it).
- `ne_enemy_snapper`: tags `melee_style`, `animal`; fight pool `snapper` is Sump-only (`run.area_no == 1`).
- Enemies have no jam or weapon condition; ranged foes are tagged `ranged_style`.

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/rules.json` | values, shared effects | extend `eye_unjumped`, `eye_sneak`; new `eye_dive`, `eye_smell`; lines in `trade_eye_unjumped`, `trade_eye_standoff`; `hazard` mod; `locker_owner` |
| `ExpeditionFramework/events.json` | events | `sunken`, `vent`, `tainted`, `locker`, `peddler`, `stranger`, `standoff` (`talk_down`) |
| `ExpeditionFramework/enemies.json` | snapper | tag `aquatic` |
| `Localization/{en,ja,zh}.csv` | text | 10 keys |
| `sim.json`, `tools/matched.py` | sim | twin rows; `EYE_TWINS` pairs |
| docs | docs | sections from phase 1 extended |

### Dependencies

- **Requires:** 2611300304-trade-eye-first-three-plan.md squash-closed on NE `master`; E1 on EF `main` (ef-sim from it).
- **Blocks:** 2611300304-trade-deal-plan.md (its `start.fence` rows read the fence's eye: `locker_owner` halved, the locker and peddler lines). Order: phase 1 → this plan → T3, as the deal plan's Requires already says. If T3 ever had to land first, C3 would have to exempt its `start.fence` rows and V2's reference would have to be cut before them.

### Constraints

Phase 1's: identity, no reflection, text rules, hygiene, Sump/Foundry rows only.

### Assumptions (check in Step 0)

- A1 Phase 1's hook names exist as written there.
- A2 T1's `fence` and `farm` kits and their Sump careful 999 / Foundry careful 1092 base rows exist (else the fence twins use `handmade` and the farmer twins `knife` on the same seeds, and the log says so). T1's stranger `seeds` choice exists with `"dc": 8`.
- A3 Adding a tag to an enemy changes no log line or draw (tags are read only by `#` conditions; `aquatic` is read by nothing else).

### Impact Analysis

- **Direct:** files above. **Adjacent:** T1/T3 choices in the same events (kept). **Downstream:** none.

---

## Implementation

### Step 0: Bind and reference run

Phase 1's Step 0, items 1, 2, 5 (worktree `projex/2611300304-trade-eye-other-six`), plus: record A1, A2 and the T1 `fence` and `farm` row indices; confirm 2611300304-trade-deal-plan.md has not executed (no `"id": "deal"` in `events.json`); if it has, stop (Blocked). Scratch only in `.../scratchpad/trades-lockdown/ne-trade-eye/phase2/`.
**Verification:** V0. **If this fails:** phase 1 not on `master` → Blocked.

### Step 1: Shared values and the snapper tag

**Objective:** C1 (aquafarmer, rock bottom, farmer).
**Confidence:** High
**Depends on:** Step 0

**Files:** `rules.json` (`values`), `enemies.json` (`ne_enemy_snapper`)

```jsonc
// Before:
"eye_unjumped": "val.trade_rancher && !any_enemy(target.#boss) && all_enemies(target.#animal)",
"eye_sneak": "val.trade_rancher && !any_enemy(target.#boss) && all_enemies(target.#animal) ? 3 : 0"
// After:
"eye_unjumped": "!any_enemy(target.#boss) && ((val.trade_rancher && all_enemies(target.#animal)) || (val.trade_aquafarmer && all_enemies(target.#aquatic)) || (val.trade_rock_bottom && run.area_no == 1 && all_enemies(target.#human)))",
"eye_sneak": "!any_enemy(target.#boss) && ((val.trade_rancher && all_enemies(target.#animal)) || (val.trade_aquafarmer && all_enemies(target.#aquatic))) ? 3 : 0",
// eye_dive: the aquafarmer reads still water and silt as a fish tank's. eye_smell: the hydroponic farmer smells rot,
// steam and hot metal before she reaches them; +2, a little less than knowing a room (+3), since she only smells it.
"eye_dive": "val.trade_aquafarmer ? 3 : 0",
"eye_smell": "val.trade_hydroponic_farmer ? 2 : 0"
```

Extend the comment above `eye_unjumped`: the snapper (tag `aquatic`) for the aquafarmer; Sump people for rock bottom, who take him for one of theirs.

`enemies.json` `ne_enemy_snapper` tags `["melee_style", "animal"]` → `["melee_style", "animal", "aquatic"]`.

Note: `!any_enemy(target.#boss)` now comes first; it draws nothing, so the reorder is identity-safe.
**Verification:** V1, V3. **If this fails:** revert the step.

### Step 2: Aquafarmer

**Objective:** C1. **Confidence:** High. **Depends on:** Step 1.
**Files:** `events.json` (`sunken`), `rules.json` (`trade_eye_unjumped`, `trade_eye_standoff`)

1. `sunken.enter` append `{ "if": { "when": "val.trade_aquafarmer", "then": [ EYE(ne_eye_fish_sunken) ] } }`; `dive` `"mod": "val.light + val.sick + 1"` → `"val.light + val.sick + 1 + val.eye_dive"`.
2. `trade_eye_unjumped` append `{ "if": { "when": "val.trade_aquafarmer && all_enemies(target.#aquatic)", "then": [ EYE(ne_eye_fish_snapper) ] } }`.

The standoff line for the snapper is `ne_eye_fish_snapper` only (no second line), so `trade_eye_standoff` is unchanged for it; the sneak +3 shows on the button.
**Verification:** V1, V3, V5.

### Step 3: Hydroponic farmer

**Objective:** C1. **Confidence:** High. **Depends on:** Step 1.
**Files:** `events.json` (`vent`, `tainted`), `rules.json` (`hazard`)

1. `vent.enter` append `{ "if": { "when": "val.trade_hydroponic_farmer", "then": [ EYE(ne_eye_farm_vent) ] } }`; `dash` `"mod": "val.sick"` → `"val.sick + val.eye_smell"`.
2. `hazard`: before the `check`, `{ "if": { "when": "val.trade_hydroponic_farmer && run.area_no == 3", "then": [ EYE(ne_eye_farm_foundry) ] } }`; check `"mod": "val.light + val.sick"` → `"val.light + val.sick + (run.area_no == 3 ? val.eye_smell : 0)"`.
3. `tainted.enter` append `{ "if": { "when": "val.trade_hydroponic_farmer && !val.eye_tainted", "then": [ EYE(ne_eye_farm_tainted) ] } }` (information only).

**Rationale:** without `next.*` the smell is "you saw it coming" in the same room: a bonus on the roll, not a forecast.
**Verification:** V1, V3, V5.

### Step 4: Fence

**Objective:** C1. **Confidence:** Medium (halved claimant is health; measured). **Depends on:** Step 0.
**Files:** `rules.json` (`locker_owner`), `events.json` (`locker`, `peddler`, `values`)

1. `locker_owner`: `"when": "dice(1, 100) <= arg.percent"` → `"when": "dice(1, 100) <= (val.trade_fence ? arg.percent / 2 : arg.percent)"` (dice still drawn first, the same for everyone). Comment: the fence knows a drop from a home by the mark on it, so half the owners she would meet never come.
2. `locker.enter` append `{ "if": { "when": "val.trade_fence", "then": [ EYE(ne_eye_fence_locker) ] } }`.
3. `peddler_pays`: `run.peddler_wary ? 60 : 80` → `run.peddler_wary ? 60 : val.trade_fence ? 84 : 80`. Extend the values comment: the fence knows what her goods are worth; he still pays less than he asks (84 < 85), so nothing turns a profit by buying back.
4. `peddler.enter`, before `new_cart`: `{ "if": { "when": "val.trade_fence && !run.peddler_wary && !run.peddler_refuses", "then": [ EYE(ne_eye_fence_peddler) ] } }`.

**Verification:** V1, V3, V5.

### Step 5: Apprentice and rock bottom

**Objective:** C1. **Confidence:** High. **Depends on:** Step 1.
**Files:** `events.json` (`stranger`, `standoff` `talk_down`), `rules.json` (`trade_eye_unjumped`)

1. `stranger` `give` `"dc": 8` → `"dc": "8 - 2 * val.trade_apprentice"`; `food` `"dc": 10` → `"dc": "10 - 2 * val.trade_apprentice"`; T1's `seeds` `"dc": 8` → `"dc": "8 - 2 * val.trade_apprentice"` (seeds are a gift across the counter too: next month's food, and he has sold them); `stranger.enter` append `{ "if": { "when": "val.trade_apprentice && game.rep.lower_level > -50 && game.rep.lower_level < 50", "then": [ EYE(ne_eye_shop_stranger) ] } }`.
2. `talk_down` `"dc": 7` → `"dc": "7 - 2 * val.trade_apprentice"`.
3. `trade_eye_unjumped` append `{ "if": { "when": "val.trade_rock_bottom && run.area_no == 1 && all_enemies(target.#human)", "then": [ EYE(ne_eye_bottom_known) ] } }`.

**Rationale:** "one step better" without margin tiers = 2 on a d20 (10 points). The deserter talk stays behind its standing gate: the apprentice talks better, not to more people.
**Verification:** V1, V3, V5.

### Step 6: Gunsmith

**Objective:** C1. **Confidence:** High. **Depends on:** Step 0.
**Files:** `rules.json` (`trade_eye_standoff`)

Append:
```jsonc
{ "if": { "when": "val.trade_gunsmith && count_enemies(target.#ranged_style) > 0", "then": [
  { "say": { "text": "ne_eye_gun_read", "args": ["count_enemies(target.#ranged_style)"], "tone": "hint" } },
  { "add": { "var": "run.eye_reads", "value": 1 } }
] } }
```
Comment: information only; the gunsmith's night is already the gun's.
**Verification:** V1, V3, V6.

### Step 7: Text

Do-Projex: Encouraged

**Objective:** C2. **Confidence:** High (ja/zh drafts; user reviews). **Depends on:** Steps 2–6.
**Files:** `Localization/{en,ja,zh}.csv` — append after phase 1's `# Trade eye` block, same lines in all three.

| Key | en | ja | zh |
|---|---|---|---|
| `ne_eye_fish_sunken` | `Still water and silt, like the bottom of a tank nobody's cleaned. You know where things settle: by the outflow.` | `淀んだ水と泥。誰も掃除していない水槽の底と同じだ。物が沈むのは排水口のそばだと知っている。` | `死水和淤泥，像一缸没人清理过的鱼缸底。东西会沉在哪儿你清楚：出水口旁边。` |
| `ne_eye_fish_snapper` | `A snapper. They don't come for you unless you corner them or step on them. Give it room.` | `カミツキガメだ。追い詰めるか踏みつけでもしない限り、向こうから来ることはない。距離を取れ。` | `是只鳄龟。只要别把它逼到角落、别踩着它，它不会主动扑你。给它让条道。` |
| `ne_eye_farm_vent` | `You smelled this a room back: hot water and old grease. You're already holding your breath.` | `一つ手前の部屋から臭っていた。熱湯と古い油の匂いだ。もう息は止めている。` | `上一个房间你就闻到了：热水和陈年油污的味道。你早已屏住了呼吸。` |
| `ne_eye_farm_foundry` | `Hot metal and something rotting under it. You smelled it coming and you're ready for it.` | `焼けた金属と、その下で何かが腐る匂い。来ると分かっていたから、備えはできている。` | `灼热的金属味，底下还压着一股腐臭。你早闻出来了，心里有准备。` |
| `ne_eye_farm_tainted` | `Nothing grows in that water, not even the scum. Whatever's in it would kill a tray of seedlings overnight.` | `あの水には何も生えていない。藻すらない。苗のトレイなら一晩で全滅させる何かが入っている。` | `那水里什么都不长，连浮渣都没有。里面的东西一夜就能毒死一整盘秧苗。` |
| `ne_eye_fence_locker` | `You know the mark scratched by the hinge: a drop, not someone's home. Whoever left it isn't close.` | `蝶番の脇の引っかき傷は知っている印だ。住処ではなく受け渡し場所。置いた奴は近くにいない。` | `合页旁划的那个记号你认得：是个交货点，不是谁的家。留东西的人不在附近。` |
| `ne_eye_fence_peddler` | `He sees you looking at his stock the way he looks at it, and his prices for what you carry come up.` | `こちらが自分と同じ目で品を見ていると気づき、男はこちらの持ち物の買値を上げた。` | `他发现你看货的眼神和他一样，你身上东西的收价便往上提了。` |
| `ne_eye_shop_stranger` | `You've sold to people like this across a counter a hundred times. You know what they want before they say it.` | `こういう客にはカウンター越しに何度も売ってきた。口に出す前に欲しいものが分かる。` | `这样的人你隔着柜台卖过上百回了。他们开口之前，你就知道他们要什么。` |
| `ne_eye_bottom_known` | `They look at your coat and your boots and decide you're one of theirs. Nobody moves first.` | `連中はこちらの上着と靴を見て、仲間だと踏んだ。誰も先に手を出さない。` | `他们打量了一下你的外套和靴子，认定你是自己人。谁也没先动手。` |
| `ne_eye_gun_read` | `{0} of them carrying. You can tell by how they hold them which guns haven't been cleaned in a while.` | `銃を持っているのは{0}人。持ち方を見れば、しばらく手入れされていない銃がどれか分かる。` | `其中 {0} 个带着枪。看他们怎么握枪，你就知道哪几把很久没擦过了。` |

The snapper and rock-bottom standoffs reuse their `trade_eye_unjumped` lines; no second line.
**Verification:** V1, V4.

### Step 8: Sim rows

**Objective:** C4. **Confidence:** High. **Depends on:** Step 7.
**Files:** `sim.json`, `tools/matched.py`

Append (same area/kit/bot/runs/seed as the base row, plus the pin), and add each `(base, twin)` to `EYE_TWINS`:

| Twin of | Pin |
|---|---|
| `runs[10]` Sump `knife` careful 999 | `start.aquafarmer` |
| `runs[10]` | `start.apprentice` |
| `runs[10]` | `start.rock_bottom` |
| T1's `farm` Sump careful 999 row (else `runs[10]`) | `start.hydroponic_farmer` |
| T1's `farm` Foundry careful 1092 row (else `runs[43]`) | `start.hydroponic_farmer` |
| T1's fence Sump careful row (else `runs[3]`) | `start.fence` |
| T1's fence Foundry careful row (else `runs[42]`) | `start.fence` |
| `runs[3]` Sump `handmade` careful 999 | `start.gunsmith` |
| `runs[8]` Foundry `smg-5med` careful 1092 | `start.gunsmith` |

Plus, only if phase 1's E3 flag was yes: a `runs[10]`-seed `knife` row with `"game": { "save.networkUpgrade.AQUACULTURE": 1 }` (must equal the aquafarmer twin's table line).
**Verification:** V2, V6.

### Step 9: Identity and measurement

Verify-Projex: Encouraged

**Objective:** C3, C4, C5. **Depends on:** Step 8.

As phase 1 Step 7 (identity first, then band). Band levers here:

| Measured | Action |
|---|---|
| Any twin KO below SMG Sump careful (row 4) / its area's SMG careful row | Rock bottom or aquafarmer: drop that trade's term from `eye_unjumped` (keep the line in the standoff hook); fence: `arg.percent / 2` → `arg.percent * 3 / 4`; rerun once |
| Gunsmith twin table line ≠ base | Bug: the line draws or changes something |
| Else | Keep; report |

**Verification:** V2, V6, V7.

### Step 10: Docs

Do-Projex: Encouraged

`docs/rules.md` § Trades: the six rows; `docs/balance.md` § The trade eye: the new twins; `docs/testing.md`: rows; `docs/extending.md` § Trades: the `aquatic` tag (an add-on's water animal joins by tagging it). Builds and checks as phase 1 V11; one commit.
**Verification:** V8, V9.

---

## Verification Plan

### Deterministic Suite

`$sim`, `<S>`, `<work-root>` as phase 1.

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V0 | Step 0 | Step 0 commands | refs, W0, G0 recorded | no reference |
| V1 | C1, C2 | `$sim lint <work-root>`; sorted WARN diff vs base | `0 error(s)`; identical | load errors, keys |
| V2 | C3, C4 | `$sim run <work-root> --runs 4000 --digest --tally`; `matched.py sim.json new-run.txt ref-table.txt ref-digest.txt` | `all checks passed`; all existing rows and digests identical; gate = G0 PASS | an old row moving |
| V3 | C1 | `git -C <work-root> grep -c -e "val\.trade_" -e "val\.eye_" -- ExpeditionFramework/events.json ExpeditionFramework/rules.json` | each ≥ base + 6 | an edge missing |
| V4 | C2 | phase 1 V5 script over the 10 new keys | parity, placeholders | text drift |
| V5 | C1 | `git -C <work-root> grep -n '"aquatic"' -- ExpeditionFramework/enemies.json` | 1 hit, in `ne_enemy_snapper` | tag missing |
| V6 | C4 | tally `eye_reads` per row; gunsmith twins' table lines vs `runs[3]`/`runs[8]` | > 0 in every new row; 0 in rows present before phase 1; phase 1 twin values unchanged; gunsmith cleared/KO identical to base | edge not firing; info line moving dice |
| V7 | C3 | ButcherHunt and EF samples, phase 1 V8 | identical | add-on moved |
| V8 | C5, C6 | `git -C <work-root> grep -n -e "trade_aquafarmer" -e "trade_gunsmith" -- docs/rules.md docs/extending.md docs/balance.md` | ≥ 1 each file | docs missing |
| V9 | C6 | phase 1 V11 (EF `tests/Sim` included) | as there | builds, capability |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| Voice and ja/zh nativeness | C2 | voice |
| Band verdict applied as written | C5 | reading numbers against a rule |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V1, V3, V5 | edges load and exist |
| C2 | V1, V4 | parity |
| C3 | V2, V7 | identity |
| C4 | V2, V6 | twins fire; gunsmith neutral |
| C5 | V8, judgment | numbers |
| C6 | V8, V9 | docs, builds |

---

## Rollback Plan

1. `projex-abandon --worktree` before close. 2. After merge: `git revert` the squash commit (nothing depends on it).

---

## Notes

### Plug-in points

- `next.*`: the farmer's `eye_smell` becomes a forecast one room ahead (vent, Foundry hazard), as the doc intends.
- Margin tiers / `adv`: `eye_dive`, `eye_sneak`, the apprentice's −2 become tier or advantage changes.

### Split verdict

`No split — single scope; child of the phase split` (10 steps, ~330 lines: each trade step is small and shares one identity run).

### Risks

- Fence's peddler pay is economy only; the sim cannot price it (bridge). Checked by reading.
- `eye_unjumped` grows three terms: an add-on patching it must keep `!any_enemy(target.#boss)`.

### Decisions taken on defaults (user may overturn)

- Aquafarmer "find before the dive" → dive +3 (the find itself is rolled on success; showing it would need T4's work).
- Farmer "a room ahead" → same-room +2 until `next.*` exists.
- Fence "locker tier before the tool" → owner half as likely (whose it was); tier is a find-side read.
- Gunsmith: information only (no enemy jam exists to show).

### Open Questions

- [ ] none

---

## Revision Log

- **2026-11-30: revised per 2611300320-trade-eye-review.md (Revise), with orchestrator decisions.**
  - M1: Dependencies now say this plan blocks 2611300304-trade-deal-plan.md, whose `start.fence` rows read the fence's eye. Related Projex no longer calls T3 independent. The order is phase 1 → phase 2 → T3. Step 0 stops if T3's `deal` choice is already on `master`.
  - L1: the hydroponic farmer twins now pin `start.hydroponic_farmer` on T1's `farm` rows (Sump careful 999, Foundry careful 1092) instead of `knife` rows 10/43. The knife rows are kept only as a fallback.
  - L2: the apprentice's −2 also applies to T1's stranger `seeds` DC (8 → 8 − 2). The Summary row is updated to match.
  - L3: V9 now includes EF `tests/Sim`.
  - T1 is named by its filename, 2611300305-trade-tools-keys-plan.md. A2 now covers the `farm` kit and `seeds`.
