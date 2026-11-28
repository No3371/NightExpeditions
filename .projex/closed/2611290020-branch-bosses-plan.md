# branch-bosses

> **Status:** Complete
> **Completed:** 2026-11-29
> **Walkthrough:** 2611290020-branch-bosses-walkthrough.md
> **Log:** 2611290020-branch-bosses-log.md
> **Author:** Claude Fable 5.2 (planning agent)
> **Parent:** 2611290001-branch-routes-plan.md
> **Source:** Direct request (user, on how a side passage ends: "I think we may have new bosses, but sometimes use existing bosses."; then, rejecting the first three: "Actually I think both. And I think it can be trappers shutting you in or an accident/protocol.")
> **Related Projex:** 2611290001-branch-routes-plan.md (this plan Requires it; closed 2026-11-29, see 2611290001-branch-routes-walkthrough.md: its sim rows landed as 58 / 59 / 60, Annex row 59 in `EXCLUDED`) | 2611290001-reroute-effect-plan.md (Expedition Framework repo)
> **Worktree:** Yes

---

## Summary

Six side-passage bosses, two per area, none of them a named character. **Trapper leaders** (pool `branch_trappers`) head the crew that lured the player in and shut the passage: wrecker chief (Sump), looter ringleader (Annex), scrap boss (Foundry); each names a price before fighting. **Elite regulars** (pool `branch_elites`) are the area's ordinary enemies grown big where nobody clears them out: scav chief (Sump), enforcer sergeant (Annex), heavy slag bot (Foundry). This plan also switches trappers on (`branch_trappers: 50` per area) and teaches the sim bot the deal. Mechanics are all in 2611290001-branch-routes-plan.md.

**Scope:** `ExpeditionFramework/enemies.json`, `ExpeditionFramework/areas.json` (pools + one var per area), `Localization/*.csv`, `sim.json` (bot rules, `expect.offered`), `docs/`, `README.md` count. No rules/kit/combat/events change, no new loot tables, no map cards, no customer rumours.
**Estimated Changes:** 3 JSON files, 3 CSV files (+72 lines each), 4 doc files.

---

## Objective

### Problem / Gap / Need

After 2611290001-branch-routes-plan.md both side-passage pools are empty and no area has trappers: every passage is an accident ending at the night's own boss. The user wants trappers who shut you in and can be bought off, and elite versions of regular enemies, with the night's boss only sometimes; no unique lore-heavy characters.

### Success Criteria

- [ ] C1 — Enemies `ne_enemy_wrecker_chief`, `ne_enemy_ringleader`, `ne_enemy_scrap_boss`, `ne_enemy_scav_chief`, `ne_enemy_sergeant`, `ne_enemy_heavy_slag_bot` exist, tagged `boss`, with `read_boss` and a `weak_point` action, shaped like the area's existing bosses.
- [ ] C2 — Each area's `branch_trappers` pool holds its leader and `branch_elites` its elite; `bosses` pools unchanged (no map card, no customer rumour can name them); each area's `vars` has `"branch_trappers": 50`.
- [ ] C3 — Texts in `en`, `jp`, `zh`, line-parallel: 15 keys per trapper leader (name, `_intro`, `_toll`, `_paid`, `_look`, `_hit_0/1`, `_miss_0/1`, `_down_0/1`, weak `_tell`, `_action`, `_hit`, `_lost`), 9 per elite (name, `_intro`, `_look`, `_down_0/1`, weak `_tell`, `_action`, `_hit`, `_lost`; hit and miss lines are the base regular's own keys). 72 keys.
- [ ] C4 — `ef-sim run` passes with `toll_pay`, `toll_hand`, `toll_fight` in `expect.offered`; in pinned rows 57–59: a side-passage boss met in 60%–95% of runs (`branch_new_boss`), a trapped passage in 30%–65% (`branch_trap`), the deal taken at least sometimes (`branch_paid` > 0 in at least one row); `tools/matched.py` exits 0; `tools/rumour_keys.py` still passes.
- [ ] C5 — Docs updated (`side-passages.md`, `extending.md` pools table, `balance.md` rows 57–59, `README.md` enemy count).

### Out of Scope

- The seal causes, the lure roll, the pick by cause, the `branch_toll` event and its action texts, `run.branch_*` vars, the rumour handling (all in 2611290001-branch-routes-plan.md).
- `_rumor` keys, `rumour_<area>_boss_<id>` lines, intel slots: these six are never rumoured (Decisions D2).
- New loot tables (D3). Sounds. A crew fighting beside its leader (D6). More than one leader or elite per area.

---

## Context

### Current State

- Boss template (e.g. `ne_enemy_pump_warden`, `ExpeditionFramework/enemies.json`): `tags` incl. `boss` + style + optional `human`; `stats` `hp`, `defense`, `attack`, `dice_count`, `dice_sides`, `armor`, `bleeds`, `bribe`, `drop_chance: 100`, `drop_credits`, `weak_flash`; `behavior` `melee_boss` | `ranged_boss`; two `attacks` with `tags`/`hit`/`miss`; `drops`; `texts.weak`; `opening: surprised`; `interactions`: `{ "use": "read_boss" }` + a `weak_point` action (`uses` an item group, `do: weak_hit`).
- `weak_hit` params (`combat.json:159-175`): `lost` (turns), `armor` (breaks armor), `no_bleed`, `weaken`, `blast` (damage). Says `{target.$weak}_hit`.
- Existing boss numbers — Sump: hp 18–24, def 10–11, atk 3–5, armor 0–1. Annex: hp 25–32, def 12–13, atk 6, armor 1–2. Foundry: hp 22–28, def 14, atk 5–6, armor 1–2.
- Regulars the elites are built from: `ne_enemy_scav` (ranged, hp 7, def 9, atk 2, 1d4, `ne_drop_scav`), `ne_enemy_enforcer` (melee, tag `enforcer`, hp 16, def 11, atk 4, 1d6, armor 1, bleeds 1, `ne_drop_enforcer`), `ne_enemy_slag_bot` (ranged, not human, hp 10, def 11, atk 4, 1d6, armor 1, `ne_drop_slag`). Their `_hit_N` / `_miss_N` lines name the attacker only through `{0}`; their `_down_N` lines say "the scav" / "the enforcer" / "the slag bot".
- Tag `enforcer` drives the rival (`rules.json:172,291,468-491`: an enforcer who walks away becomes Kade) and the security handshake (`events.json:181`).
- Weak-point tools on current bosses: Sump smoke, food, flashbang; Annex explosive, smokes, scanner; Foundry water, smoke, food. Tool groups: `rules.json:3-23`.
- Text keys a boss needs (`docs/extending.md`, `combat.json:163`, `rules.json:351`): `<id>`, `<id>_intro`, `<weak>_tell`, `<weak>_hit`, `<weak>_lost`, plus `_look`, `_hit_N`, `_miss_N`, `_down_N` like every enemy, plus the weak action's own info key. `<id>_rumor` only for `pools.bosses` members.
- After 2611290001-branch-routes-plan.md: `pools.branch_trappers: []` and `pools.branch_elites: []` in the three areas; no `branch_trappers` var. A lure offer (search, won fight, sim pin; `run.branch_trappers` percent) ends at a cast from `branch_trappers`; its boss room first runs event `branch_toll`, whose text is `{role.boss}_toll` with `{0}` = the price in credits, whose hand-over choice takes 50–75% of the found items still held (their pick), and whose pay / hand-over choices say `{role.boss}_paid`. An accident passage casts from `branch_elites` 60% of the time. Sim: bot `delver`, pinned rows 57–59, tally columns `branched`, `branch_new_boss`, `branch_trap`, `branch_paid`.

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/enemies.json` | enemies | 6 boss definitions |
| `ExpeditionFramework/areas.json` | pools, vars | fill `branch_trappers`, `branch_elites` ×3; `"branch_trappers": 50` ×3 |
| `Localization/en.csv`, `jp.csv`, `zh.csv` | text | 72 keys each, appended |
| `sim.json` | ef-sim | `delver` toll rules; `expect.offered` + 3 ids |
| `docs/side-passages.md`, `docs/extending.md`, `docs/balance.md`, `README.md` | docs | bosses, pool rows, numbers, count |

### Dependencies

- **Requires:** 2611290001-branch-routes-plan.md executed and closed (pools, pick by cause, toll event, pinned sim rows, tally columns exist). Transitively the Expedition Framework `reroute` effect.
- **Blocks:** nothing.

### Constraints

- Follow the existing boss shape exactly (copy the area's closest boss, change numbers/texts).
- No named individuals, no backstory: each is a type, named like `Desperate scav` or `Drone swarm` (lower-case role, no article).
- Not another "still at his post": none of the six is guarding or keeping anything. Trappers are there for the player's bag; elites live or run there.
- Weak points come from what the enemy stands on, carries or is. A tool is not picked because no boss uses it yet; repeats of a tool across areas are fine.
- CSVs line-parallel; append in the same order to all three.
- Source Hygiene: JSONC comments say what and why, no projex IDs.
- Another session is editing `ExpeditionFramework/loot.json`, `sim.json`, `docs/extending.md`: this plan does not touch `loot.json`; re-read `sim.json` and `docs/extending.md` at execution.

### Assumptions

- A1 — `uses` without `consume` leaves the tool in the bag (as the scanner weak point of `ne_enemy_drone_swarm`).
- A2 — Attack tags used here (`projectile`, `single_shot`, `thrown`, `kinetic`, `semi_auto`, `loud`, `burn`, `blunt`, `heavy`) are in use already or named in `docs/extending.md`; an elite's attacks copy the base regular's tags.
- A3 — Sim rows 57–59, bot `delver` and the four tally columns exist as 2611290001-branch-routes-plan.md specifies (re-check indices: another session may have added rows).
- A4 — Two enemies may point their attacks at the same `hit` / `miss` text keys (plain key references).
- A5 — `delver` reaches a toll with either `run.credits >= val.branch_toll` or `run.found_held > 0` (ef-sim counts every item the run gave as held: 2611290001-reroute-effect-plan.md Step 6) often enough that `branch_paid` is above 0 in at least one pinned row at 2000 runs.

### Impact Analysis

- **Direct:** files above.
- **Adjacent:** from this plan on, half of noticed passages are lures (dice streams of every row that can offer a passage shift again); pinned rows' KO/clear change (a tougher end boss most nights, a bought exit on some); baseline rows only where the `random` bot takes a passage.
- **Downstream:** players meet bosses no rumour names and the first enemy who sells an exit; extension packs can add their own with a `pools.branch_trappers` / `pools.branch_elites` patch.

---

## Implementation

### Overview

Texts first, then enemies, then pools + the area var (what makes them reachable), then sim + docs + re-measure.

The six:

| Boss (id) | Area | Kind | Style | hp / def / atk / dice / armor / credits | Weak point | Where it comes from |
|---|---|---|---|---|---|---|
| Wrecker chief (`ne_enemy_wrecker_chief`) | Sump | trapper leader | ranged, human | 22 / 11 / 4 / 1d8 / 1 / 30 | `#cutter`: cut the mooring line → raft drifts off, loses 2 turns | He shoots from a raft held against the current by one line tied off on the player's ledge |
| Looter ringleader (`ne_enemy_ringleader`) | Annex | trapper leader | ranged, human | 28 / 12 / 6 / 1d8 / 1 / 60 | `#smoke` (consumed): the wing's own fire system drops a shutter across his line of fire → loses 2 turns | His crew spliced into the lockdown, not into the fire system, which still runs itself |
| Scrap boss (`ne_enemy_scrap_boss`) | Foundry | trapper leader | melee, human | 28 / 13 / 5 / 1d8 / 2 / 60 | `#pry`: lever the chest slab off → armor broken, loses 1 turn | He wears plate bolted together from the line he is cutting up |
| Scav chief (`ne_enemy_scav_chief`) | Sump | elite of `ne_enemy_scav` | ranged, human | 20 / 10 / 4 / 1d6 / 0 / 20 | `#food` (consumed): he goes for it → loses 2 turns | A desperate scav is a starving one; the cook-pot in his camp is scraped clean |
| Enforcer sergeant (`ne_enemy_sergeant`) | Annex | elite of `ne_enemy_enforcer` | melee, human | 28 / 13 / 6 / 1d8 / 2 / 50 | `#water` (consumed): shorts the overcharged arc-baton → weakened, loses 1 turn | The enforcer's weapon is a live arc-baton; his is run past its rating with the casing cracked |
| Heavy slag bot (`ne_enemy_heavy_slag_bot`) | Foundry | elite of `ne_enemy_slag_bot` | ranged, machine | 30 / 13 / 5 / 2d4 / 2 / 0 | `#scanner` (kept): drown its guide signal → loses 2 turns | A line machine steers by a guide signal |

Numbers sit inside each area's existing boss range, not above it: the side passage already adds `cornered` (+1/+1), a longer road and no way home. Leaders are not tougher than elites: their difference is the deal.

### Step 1: Texts

Do-Projex: Encouraged

**Objective:** 72 keys × 3 languages, appended in this order.
**Confidence:** High
**Depends on:** None

**Files:** `Localization/en.csv`, `Localization/jp.csv`, `Localization/zh.csv`

**Changes:** append. `{0}` in `_toll` is the price in credits; in `_hit_N` / `_miss_N` the attacker's name, `{1}` the damage; in a weak `_action` the item's name.

`en.csv`
```
ne_enemy_wrecker_chief,Wrecker chief
ne_enemy_wrecker_chief_intro,The culvert opens on a flooded cistern. A raft of lashed drums rides the black water with three lamps on it and the one holding the harpoon gun does the talking.
ne_enemy_wrecker_chief_toll,"Gate's ours and so is the water. Leave {0} credits on the ledge or tip your bag out and we take our pick. Then we winch it open and you walk. Or you swim."
ne_enemy_wrecker_chief_paid,The chief swings a lamp twice. Far behind you a winch starts to clank and the gate you ducked under begins to rise.
ne_enemy_wrecker_chief_look,Braced on a raft of lashed oil drums, the wrecker chief tracks you with a harpoon gun. The raft's one mooring line creaks taut against the current.
ne_enemy_wrecker_chief_hit_0,{0}'s harpoon punches into you for {1} health before the line snatches it back.
ne_enemy_wrecker_chief_hit_1,{0} whips a grapnel across the water and it rakes {1} health out of you.
ne_enemy_wrecker_chief_miss_0,The harpoon sparks off the brickwork and is reeled back hissing through the water.
ne_enemy_wrecker_chief_miss_1,{0}'s grapnel bites the ledge beside you and tears loose.
ne_enemy_wrecker_chief_down_0,The wrecker chief goes over the side of the raft and the lamps drift on without him.
ne_enemy_wrecker_chief_down_1,The harpoon gun slides off the drums into the black water. Up the pipe the rest of the crew are already gone.
ne_weak_wrecker_chief_tell,The current here pulls hard and one mooring line tied off on your ledge is all that keeps his raft in range. Cut it and he'll be poling instead of shooting.
ne_weak_wrecker_chief_action,Cut the mooring line with {0}
ne_weak_wrecker_chief_hit,The line parts and the current takes the raft. The chief drops the harpoon gun and grabs for the pole, cursing.
ne_weak_wrecker_chief_lost,The wrecker chief is busy poling his raft back against the current.
ne_enemy_ringleader,Looter ringleader
ne_enemy_ringleader_intro,The sealed wing ends in a records hall stacked with crates somebody has packed for carrying. Behind them a looter in a stripped riot vest thumbs a spliced lockdown remote and looks you over like stock.
ne_enemy_ringleader_toll,"You walked in on your own. {0} credits opens the doors again. Or we go through what you lifted tonight and keep what we like. Otherwise we take all of it off what's left of you."
ne_enemy_ringleader_paid,The ringleader thumbs the remote. LOCKDOWN LIFTED says the calm voice and the bulkheads behind you unseal one by one.
ne_enemy_ringleader_look,Behind a wall of packed crates the ringleader rests a carbine on a lid with the lockdown remote taped to its stock.
ne_enemy_ringleader_hit_0,{0} fires over the crates and the round takes {1} health off you.
ne_enemy_ringleader_hit_1,{0} sends two fast ones down the hall and one finds you for {1} health.
ne_enemy_ringleader_miss_0,{0}'s shot punches a filing cabinet and sets its drawers rolling.
ne_enemy_ringleader_miss_1,A burst from {0} goes long and stars the bulkhead behind you.
ne_enemy_ringleader_down_0,The ringleader slides down behind the crates. The remote on the carbine blinks on with no thumb on it.
ne_enemy_ringleader_down_1,The carbine clatters across a crate lid. A crew's whole night of packing stands there ownerless.
ne_weak_ringleader_tell,They spliced into the lockdown but the wing's fire system still runs itself: detectors and shutter tracks all down the hall. Fill it with smoke and the building will drop a fire shutter across his line of fire.
ne_weak_ringleader_action,Set off {0} under the detectors
ne_weak_ringleader_hit,Smoke rolls up to the ceiling. A klaxon whoops and a steel fire shutter slams down between you and the crates. Behind it the ringleader swears at his remote.
ne_weak_ringleader_lost,The ringleader is stuck behind the fire shutter, jabbing at a remote that doesn't run it.
ne_enemy_scrap_boss,Scrap boss
ne_enemy_scrap_boss_intro,The gallery ends in a breaking yard under the big ladle where half a casting line lies cut up and stacked. The scrapper who whistled for the pour climbs down off the gantry in plate bolted together from the line itself.
ne_enemy_scrap_boss_toll,"Everything that comes down this gallery gets weighed. {0} credits, or tip out what you found tonight and we keep the better half. Then the lift goes up with you in it."
ne_enemy_scrap_boss_paid,The scrap boss whistles twice. Behind the yard a freight lift lights up and its gate rattles open.
ne_enemy_scrap_boss_look,Plated in mismatched slabs of machine housing, the scrap boss trails a thermal lance that spits white at the tip.
ne_enemy_scrap_boss_hit_0,{0}'s lance scores across you and burns {1} health away.
ne_enemy_scrap_boss_hit_1,{0} shoulders into you plate first for {1} health.
ne_enemy_scrap_boss_miss_0,The lance cuts a dripping line through a stack of scrap beside you.
ne_enemy_scrap_boss_miss_1,{0} swings wide and the weight of the plate carries the swing past you.
ne_enemy_scrap_boss_down_0,The scrap boss goes down in a crash of plate and the lance gutters out on the floor.
ne_enemy_scrap_boss_down_1,The plates settle around their owner like one more stack waiting for the scales.
ne_weak_scrap_boss_tell,That plate was never made as armor: housings and hatch covers held on with whatever bolts fit, and the chest slab rides loose on two of them. Get a bar under its edge and it comes off.
ne_weak_scrap_boss_action,Lever the chest slab off with {0}
ne_weak_scrap_boss_hit,You get the bar under the slab and heave. Two bolts shear and the plate swings off one shoulder, dragging its owner round with it.
ne_weak_scrap_boss_lost,The scrap boss wrestles with a slab of plate hanging by one bolt.
ne_enemy_scav_chief,Scav chief
ne_enemy_scav_chief_intro,The passage ends where the scavs sleep: a dry shelf above the waterline with bedrolls and a cold cook-pot. The rest scatter into the pipes. Their chief doesn't, and he has a zip gun in each hand.
ne_enemy_scav_chief_look,Gaunt under three coats, the scav chief keeps one zip gun on you and a second one ready. His eyes keep going to your pack.
ne_enemy_scav_chief_down_0,The scav chief sits down against the cook-pot and doesn't get up.
ne_enemy_scav_chief_down_1,Both zip guns end up in the water. The dry shelf is nobody's now.
ne_weak_scav_chief_tell,The pot is scraped clean and he is watching your pack more than your gun. He hasn't eaten in days. Throw him food and he'll go for it before he goes for you.
ne_weak_scav_chief_action,Throw him {0}
ne_weak_scav_chief_hit,He snatches it out of the air and tears into it with his back half turned and the guns forgotten.
ne_weak_scav_chief_lost,The scav chief is eating like it's the last time.
ne_enemy_sergeant,Enforcer sergeant
ne_enemy_sergeant_intro,The wing ends at a duty room. A rogue enforcer with a sergeant's stripes still on the sleeve looks up from a table of other people's belongings and thumbs a heavy arc-baton up to full charge.
ne_enemy_sergeant_look,Stripes on the sleeve and the badge long gone, the sergeant carries an overcharged arc-baton that drips sparks on the tiles.
ne_enemy_sergeant_down_0,The sergeant hits the duty-room floor and the stripes don't help.
ne_enemy_sergeant_down_1,The big baton rolls under the table still ticking. Its owner doesn't go after it.
ne_weak_sergeant_tell,That baton is run far past its rating: the casing is cracked and taped and sparks crawl over the grip. Get water into it and it will short out through the hand that holds it.
ne_weak_sergeant_action,Douse the baton with {0}
ne_weak_sergeant_hit,Water goes into the cracked casing. The baton cracks like a shot and the sergeant's arm jumps. The charge is gone and so is the feeling in that hand.
ne_weak_sergeant_lost,The sergeant shakes a numb arm and a dead baton.
ne_enemy_heavy_slag_bot,Heavy slag bot
ne_enemy_heavy_slag_bot_intro,The gallery ends in the slag pit. A hauler twice the size of the ones upstairs grinds out of the heat-haze with a full tank and its nozzle already glowing.
ne_enemy_heavy_slag_bot_look,Twice the size of the line's haulers, the heavy slag bot rolls on doubled treads with a pressurised dross tank sweating heat on its back.
ne_enemy_heavy_slag_bot_down_0,The big hauler's tank vents with a long falling whistle and it settles on its treads.
ne_enemy_heavy_slag_bot_down_1,The heavy bot's beacon stutters and goes out. Its nozzle goes on dribbling slag onto the floor.
ne_weak_heavy_slag_bot_tell,A guide aerial sticks up from its hull and the whole machine twitches whenever your scanner sweeps. It steers by a line signal. Drown that signal and it won't know where the floor is.
ne_weak_heavy_slag_bot_action,Drown its guide signal with {0}
ne_weak_heavy_slag_bot_hit,Your scanner howls on the guide band. The heavy bot stops dead and then starts turning in place, hosing slag at the walls.
ne_weak_heavy_slag_bot_lost,The heavy slag bot turns in place, hunting for its line.
```

`jp.csv`
```
ne_enemy_wrecker_chief,難破屋の頭
ne_enemy_wrecker_chief_intro,暗渠の先は水没した貯水槽だった。ドラム缶を束ねた筏が黒い水に浮かび、ランプが三つ灯っている。口を開いたのは、銛撃ち銃を構えた一人だ。
ne_enemy_wrecker_chief_toll,「門も水もうちのもんだ。{0} クレジットを縁に置くか、荷をぶちまけて俺たちに選ばせろ。そうすりゃ門を巻き上げてやる、歩いて帰れ。嫌なら泳ぐんだな」
ne_enemy_wrecker_chief_paid,頭がランプを二度振った。はるか後方で巻き上げ機が鳴り出し、くぐってきた水門が上がり始める。
ne_enemy_wrecker_chief_look,ドラム缶を束ねた筏の上で踏ん張り、難破屋の頭が銛撃ち銃でこちらを追う。筏をつなぐ一本きりの係留索が、流れに逆らって軋んでいる。
ne_enemy_wrecker_chief_hit_0,{0}の銛が突き刺さり、綱で引き戻されるまでに体力を {1} 失った。
ne_enemy_wrecker_chief_hit_1,{0}が水面越しに四つ爪の鉤を振るい、引っかかれて体力を {1} 失った。
ne_enemy_wrecker_chief_miss_0,銛が煉瓦に火花を散らし、水を切って巻き戻されていった。
ne_enemy_wrecker_chief_miss_1,{0}の鉤がすぐ脇の縁に食い込み、そのまま外れた。
ne_enemy_wrecker_chief_down_0,難破屋の頭が筏から落ち、ランプだけが主を失って流れていく。
ne_enemy_wrecker_chief_down_1,銛撃ち銃がドラム缶から黒い水へ滑り落ちた。管の奥にいた手下たちは、とうに姿を消している。
ne_weak_wrecker_chief_tell,ここの流れは強い。奴の筏を射程に留めているのは、こちらの縁に結ばれた係留索一本だけだ。切ってしまえば、奴は撃つどころか竿を使うので手一杯になる。
ne_weak_wrecker_chief_action,{0}で係留索を切る
ne_weak_wrecker_chief_hit,索が切れ、流れが筏をさらっていく。頭は銛撃ち銃を放り出し、悪態をつきながら竿をつかんだ。
ne_weak_wrecker_chief_lost,難破屋の頭は、流れに逆らって筏を戻すのに必死だ。
ne_enemy_ringleader,略奪団の頭目
ne_enemy_ringleader_intro,封鎖された棟の突き当たりは記録庫だった。誰かが運び出せるように詰めた木箱が積み上がっている。その奥で、剥ぎ取った鎮圧ベストを着た略奪者が継ぎ足しの封鎖リモコンを弄び、品定めするようにこちらを眺めた。
ne_enemy_ringleader_toll,「自分で入ってきたんだろう。{0} クレジットで扉を開けてやる。今夜くすねた物を見せて、気に入った分を置いていくのでもいい。嫌なら、お前の残骸から全部いただく」
ne_enemy_ringleader_paid,頭目がリモコンを押した。落ち着いた音声が「ロックダウン解除」と告げ、背後の隔壁がひとつずつ開いていく。
ne_enemy_ringleader_look,詰め終えた木箱の壁の向こうで、頭目は箱の蓋にカービンを据えている。銃床には封鎖リモコンがテープで留めてある。
ne_enemy_ringleader_hit_0,{0}が木箱越しに撃ち、その一発で体力を {1} 失った。
ne_enemy_ringleader_hit_1,{0}が廊下に二発続けて撃ち込み、一発を食らって体力を {1} 失った。
ne_enemy_ringleader_miss_0,{0}の弾が書類棚を撃ち抜き、引き出しが転がり出た。
ne_enemy_ringleader_miss_1,{0}の連射は遠く逸れ、背後の隔壁にひびを走らせた。
ne_enemy_ringleader_down_0,頭目が木箱の陰に崩れ落ちた。カービンのリモコンだけが、押す指もないまま点滅している。
ne_enemy_ringleader_down_1,カービンが箱の蓋の上を転がった。一味が一晩かけて詰めた荷が、持ち主を失って残された。
ne_weak_ringleader_tell,連中が割り込んだのは封鎖系統だけだ。この棟の防火系統は今も勝手に動いていて、廊下には感知器とシャッターのレールが並んでいる。煙で満たせば、建物が奴の射線に防火シャッターを落としてくれる。
ne_weak_ringleader_action,感知器の下で{0}を焚く
ne_weak_ringleader_hit,煙が天井まで立ちのぼる。警報が鳴り、鋼の防火シャッターがこちらと木箱の間に落ちた。その向こうで頭目がリモコンに毒づいている。
ne_weak_ringleader_lost,頭目は防火シャッターの向こうで、効きもしないリモコンを連打している。
ne_enemy_scrap_boss,解体屋の親方
ne_enemy_scrap_boss_intro,通路は大取鍋の下の解体場で終わっていた。鋳造ラインの半分が切り刻まれ、積み上げられている。口笛で湯を落とさせた解体屋が、そのラインの部材をボルトで継いだ装甲をまとって足場から降りてくる。
ne_enemy_scrap_boss_toll,「この通路を下りてきたもんは全部、秤にかける。{0} クレジットか、今夜見つけた物をここにぶちまけるかだ。いい方の半分はこっちがもらう。済んだらリフトで上へ送ってやる」
ne_enemy_scrap_boss_paid,親方が口笛を二度吹いた。解体場の裏で貨物リフトに灯がともり、柵ががらがらと開く。
ne_enemy_scrap_boss_look,不揃いな機械の外板を装甲にして、解体屋の親方は先端から白い火を噴く溶断ランスを引きずっている。
ne_enemy_scrap_boss_hit_0,{0}のランスが体をかすめ、体力を {1} 焼き取られた。
ne_enemy_scrap_boss_hit_1,{0}が装甲ごと肩からぶつかってきて、体力を {1} 失った。
ne_enemy_scrap_boss_miss_0,ランスがすぐ脇の屑鉄の山を、溶けた筋を引いて切り裂いた。
ne_enemy_scrap_boss_miss_1,{0}の大振りは、装甲の重みに引かれてこちらを通り過ぎた。
ne_enemy_scrap_boss_down_0,解体屋の親方が装甲の音を響かせて倒れ、ランスの火が床の上で消えた。
ne_enemy_scrap_boss_down_1,外板が持ち主のまわりに崩れ落ちた。秤を待つ屑鉄の山が、また一つ増えただけだ。
ne_weak_scrap_boss_tell,あの装甲は鎧として作られた物じゃない。外板やハッチの蓋を、合うボルトで適当に留めてあるだけだ。胸の一枚は二本のボルトで浮いている。縁にバールを差し込めば剥がせる。
ne_weak_scrap_boss_action,{0}で胸の外板をこじ剥がす
ne_weak_scrap_boss_hit,外板の下にバールを差し込み、力任せに起こす。ボルトが二本ちぎれ、板は片方の肩からぶら下がって持ち主を振り回した。
ne_weak_scrap_boss_lost,解体屋の親方は、ボルト一本でぶら下がった外板と格闘している。
ne_enemy_scav_chief,漁り屋の頭
ne_enemy_scav_chief_intro,通路の先は漁り屋たちの寝床だった。水面より上の乾いた棚に、寝袋と冷えた鍋がある。ほかの連中は管の奥へ散った。頭だけは逃げず、両手に一丁ずつ手製銃を握っている。
ne_enemy_scav_chief_look,外套を三枚重ねても痩せこけた漁り屋の頭は、手製銃の一丁をこちらに向け、もう一丁も構えている。その目は何度もこちらの荷へ向く。
ne_enemy_scav_chief_down_0,漁り屋の頭は鍋にもたれて座り込み、二度と立たなかった。
ne_enemy_scav_chief_down_1,手製銃は二丁とも水に落ちた。乾いた棚は、もう誰のものでもない。
ne_weak_scav_chief_tell,鍋はきれいに掻き取られている。奴が見ているのはこちらの銃より荷のほうだ。もう何日も食べていない。食い物を放れば、こちらより先にそれへ飛びつく。
ne_weak_scav_chief_action,{0}を放ってやる
ne_weak_scav_chief_hit,奴は宙でそれをひったくり、半ば背を向けてむさぼり始めた。銃のことなど頭にない。
ne_weak_scav_chief_lost,漁り屋の頭は、これが最後の飯であるかのように食らいついている。
ne_enemy_sergeant,執行官の軍曹
ne_enemy_sergeant_intro,棟の突き当たりは当直室だった。袖に軍曹の階級章を残したはぐれ執行官が、他人の持ち物を並べた机から顔を上げ、大型のアークバトンを最大出力まで上げる。
ne_enemy_sergeant_look,袖には階級章、バッジはとうに無い。軍曹の過充電されたアークバトンが、タイルに火花を滴らせている。
ne_enemy_sergeant_down_0,軍曹が当直室の床に倒れた。階級章は何の役にも立たなかった。
ne_enemy_sergeant_down_1,大型のバトンがまだ音を立てながら机の下へ転がっていく。持ち主は追わなかった。
ne_weak_sergeant_tell,あのバトンは定格をはるかに超えて使われている。外装はひび割れてテープで巻かれ、握りを火花が這っている。水を流し込めば、握っている手を通って短絡する。
ne_weak_sergeant_action,{0}をバトンに浴びせる
ne_weak_sergeant_hit,ひび割れた外装に水が入った。バトンが銃声のような音を立て、軍曹の腕が跳ねる。電荷は抜け、その手の感覚も消えた。
ne_weak_sergeant_lost,軍曹は痺れた腕と、沈黙したバトンを振っている。
ne_enemy_heavy_slag_bot,大型スラグボット
ne_enemy_heavy_slag_bot_intro,通路はスラグ溜まりで終わっていた。上の階の運搬機の倍はある一台が、満杯のタンクを背負い、ノズルを赤く光らせて陽炎の中から這い出してくる。
ne_enemy_heavy_slag_bot_look,ラインの運搬機の倍の図体。大型スラグボットは二重の履帯で進み、背中の加圧ドロスタンクが熱を放っている。
ne_enemy_heavy_slag_bot_down_0,大型運搬機のタンクが長く尾を引く音とともに圧を吐き、履帯の上に沈み込んだ。
ne_enemy_heavy_slag_bot_down_1,大型ボットの警告灯が明滅して消えた。ノズルはまだ床にスラグを垂らし続けている。
ne_weak_heavy_slag_bot_tell,車体から誘導アンテナが突き出ていて、こちらのスキャナーが走査するたびに機体全体がびくりと震える。ラインの誘導信号で走っているのだ。信号をかき消せば、床がどこかも分からなくなる。
ne_weak_heavy_slag_bot_action,{0}で誘導信号をかき消す
ne_weak_heavy_slag_bot_hit,スキャナーが誘導帯域で唸りを上げた。大型ボットはぴたりと止まり、その場で旋回を始めて壁にスラグを撒き散らす。
ne_weak_heavy_slag_bot_lost,大型スラグボットはその場で回りながら、誘導線を探している。
```

`zh.csv`
```
ne_enemy_wrecker_chief,打劫船头目
ne_enemy_wrecker_chief_intro,暗渠尽头是一座淹了水的蓄水池。一只油桶扎成的筏子漂在黑水上，上面亮着三盏灯，开口说话的是端着鱼叉枪的那个。
ne_enemy_wrecker_chief_toll,“闸门是我们的，水也是。把 {0} 信用点放在台沿上，要不就把包倒出来让我们挑，我们就把门绞起来，你走你的。不然你就游出去。”
ne_enemy_wrecker_chief_paid,头目把灯晃了两下。身后很远的地方，绞盘哐啷响了起来，你钻过的那道闸门开始上升。
ne_enemy_wrecker_chief_look,打劫船头目在油桶扎成的筏子上站稳，用鱼叉枪跟着你。拴住筏子的只有一根缆绳，被水流拽得吱嘎作响。
ne_enemy_wrecker_chief_hit_0,{0}的鱼叉扎进你身上，又被绳子拽了回去，打掉 {1} 点生命。
ne_enemy_wrecker_chief_hit_1,{0}隔着水面甩来一只抓钩，在你身上耙掉 {1} 点生命。
ne_enemy_wrecker_chief_miss_0,鱼叉在砖墙上擦出火星，嘶嘶地划着水被收了回去。
ne_enemy_wrecker_chief_miss_1,{0}的抓钩咬住你身旁的台沿，又挣脱了。
ne_enemy_wrecker_chief_down_0,打劫船头目从筏子边栽了下去，那几盏灯没了主人，自顾自漂走。
ne_enemy_wrecker_chief_down_1,鱼叉枪从油桶上滑进了黑水。管道那头的同伙早就跑光了。
ne_weak_wrecker_chief_tell,这里水流很急，他的筏子全靠拴在你这边台沿上的一根缆绳才留在射程内。割断它，他就只顾得上撑篙，顾不上开枪了。
ne_weak_wrecker_chief_action,用{0}割断缆绳
ne_weak_wrecker_chief_hit,缆绳一断，水流就把筏子卷走了。头目扔下鱼叉枪去抓篙子，嘴里骂个不停。
ne_weak_wrecker_chief_lost,打劫船头目正忙着顶着水流把筏子撑回来。
ne_enemy_ringleader,劫掠团伙头目
ne_enemy_ringleader_intro,封锁区的尽头是一间档案厅，堆满了有人打包好准备搬走的箱子。箱子后面，一个穿着扒来的防暴背心的劫掠者拨弄着私接的封锁遥控器，像看货一样打量你。
ne_enemy_ringleader_toll,“是你自己走进来的。{0} 信用点，门就重新打开；要不就把今晚顺走的东西亮出来，我们看上的留下。不然，我们就从你剩下的那点东西里全拿走。”
ne_enemy_ringleader_paid,头目按下遥控器。那个平静的声音播报：封锁解除。身后的隔离门一道接一道地打开。
ne_enemy_ringleader_look,头目躲在一堵打包好的箱子墙后面，把卡宾枪架在箱盖上，封锁遥控器用胶带缠在枪托上。
ne_enemy_ringleader_hit_0,{0}越过箱子开火，这一枪打掉你 {1} 点生命。
ne_enemy_ringleader_hit_1,{0}朝走廊连开两枪，其中一发打中你，打掉 {1} 点生命。
ne_enemy_ringleader_miss_0,{0}的子弹打穿了一只文件柜，抽屉哗啦啦滑了出来。
ne_enemy_ringleader_miss_1,{0}的一串子弹打远了，在你身后的隔离门上崩出一片裂纹。
ne_enemy_ringleader_down_0,头目顺着箱子滑了下去。卡宾枪上的遥控器还在闪，却再没有手指去按。
ne_enemy_ringleader_down_1,卡宾枪在箱盖上哐当滚过。这伙人打包了一整夜的货，就这么成了无主之物。
ne_weak_ringleader_tell,他们私接的只是封锁系统，这片区域的消防系统还在自己运转：整条走廊都是探测器和卷帘轨道。用烟把这里灌满，大楼自己会在他的射界上落下一道防火卷帘。
ne_weak_ringleader_action,在探测器下面引燃{0}
ne_weak_ringleader_hit,烟一直涌到天花板。警报呜呜响起，一道钢制防火卷帘砸在你和箱子之间。卷帘后面，头目正冲着他的遥控器咒骂。
ne_weak_ringleader_lost,头目被挡在防火卷帘后面，狂按一只管不了它的遥控器。
ne_enemy_scrap_boss,拆解帮老大
ne_enemy_scrap_boss_intro,廊道尽头是大钢水包下面的一片拆解场，半条浇铸线被切碎了码在那里。吹口哨叫人倒铁水的那个拆解工从栈桥上爬下来，身上的甲板就是用这条线的零件拿螺栓拼成的。
ne_enemy_scrap_boss_toll,“从这条廊道下来的东西，统统要过秤。{0} 信用点，要不就把今晚找到的东西倒出来，好的那一半归我们。完事了，升降机送你上去。”
ne_enemy_scrap_boss_paid,拆解帮老大吹了两声口哨。拆解场后面，一部货运升降机亮起灯，栅门哗啦啦地打开。
ne_enemy_scrap_boss_look,拆解帮老大披着一身七拼八凑的机器外壳，拖着一根尖端喷着白焰的热切割枪。
ne_enemy_scrap_boss_hit_0,{0}的切割枪从你身上划过，烫掉 {1} 点生命。
ne_enemy_scrap_boss_hit_1,{0}连人带甲用肩膀撞上来，打掉你 {1} 点生命。
ne_enemy_scrap_boss_miss_0,切割枪在你身旁的废料堆上切出一道淌着铁水的口子。
ne_enemy_scrap_boss_miss_1,{0}抡空了，甲板的分量带着这一下从你身边甩了过去。
ne_enemy_scrap_boss_down_0,拆解帮老大哗啦一声倒下，切割枪的火在地上熄了。
ne_enemy_scrap_boss_down_1,甲板散落在主人四周，不过是又一堆等着过秤的废料。
ne_weak_scrap_boss_tell,那身甲板本来就不是当盔甲造的：机壳、舱盖，找到什么螺栓就用什么拧上。胸口那一块只靠两颗螺栓挂着，松松垮垮。把撬棍插到边沿底下，就能把它撬下来。
ne_weak_scrap_boss_action,用{0}撬掉胸口的甲板
ne_weak_scrap_boss_hit,你把撬棍插到甲板底下猛力一掀。两颗螺栓崩断，甲板挂在一边肩膀上甩开，把它的主人也带得转了半圈。
ne_weak_scrap_boss_lost,拆解帮老大正跟一块只剩一颗螺栓吊着的甲板较劲。
ne_enemy_scav_chief,拾荒者头领
ne_enemy_scav_chief_intro,岔道尽头是拾荒者睡觉的地方：水面上方一块干燥的平台，铺着铺盖，摆着一口冷锅。其他人四散钻进了管道。他们的头领没跑，两只手里各握着一把土制手枪。
ne_enemy_scav_chief_look,裹着三层外套也瘦得皮包骨的拾荒者头领，一把土制手枪指着你，另一把也端着。他的眼睛老往你的背包上瞟。
ne_enemy_scav_chief_down_0,拾荒者头领靠着那口锅坐了下去，再也没站起来。
ne_enemy_scav_chief_down_1,两把土制手枪都掉进了水里。这块干燥的平台如今不属于任何人了。
ne_weak_scav_chief_tell,那口锅刮得干干净净，他盯着你的背包比盯着你的枪还紧。他已经好几天没吃东西了。扔点吃的过去，他会先扑向吃的，再来对付你。
ne_weak_scav_chief_action,把{0}扔给他
ne_weak_scav_chief_hit,他凌空一把抓住，半背过身去狼吞虎咽，手里的枪早就忘了。
ne_weak_scav_chief_lost,拾荒者头领吃得像是这辈子最后一顿。
ne_enemy_sergeant,执法队中士
ne_enemy_sergeant_intro,这片区域的尽头是一间值班室。一个袖子上还留着中士臂章的叛逃执法者，从一张摆满别人财物的桌子后抬起头，把一根重型电弧警棍推到满功率。
ne_enemy_sergeant_look,臂章还在袖子上，警徽早就没了。中士提着一根超载的电弧警棍，火花一滴滴落在地砖上。
ne_enemy_sergeant_down_0,中士倒在值班室的地板上，臂章帮不了他。
ne_enemy_sergeant_down_1,那根大警棍还在噼啪作响，滚到了桌子底下。它的主人没有去捡。
ne_weak_sergeant_tell,那根警棍远远超出了额定功率：外壳裂了，缠着胶带，火花在握把上乱爬。往里面灌水，它就会顺着握它的那只手短路。
ne_weak_sergeant_action,用{0}浇那根警棍
ne_weak_sergeant_hit,水灌进了裂开的外壳。警棍像枪响一样炸了一声，中士的手臂猛地一抖。电放光了，那只手也没了知觉。
ne_weak_sergeant_lost,中士甩着一条发麻的手臂和一根哑了火的警棍。
ne_enemy_heavy_slag_bot,重型熔渣机器人
ne_enemy_heavy_slag_bot_intro,廊道尽头是熔渣坑。一台比上面那些搬运机大一倍的机器从热浪里碾出来，罐子满载，喷嘴已经烧得发亮。
ne_enemy_heavy_slag_bot_look,个头是产线搬运机的两倍，重型熔渣机器人靠双排履带行进，背上的加压熔渣罐冒着热气。
ne_enemy_heavy_slag_bot_down_0,大搬运机的罐子拖着一声长长的下滑音泄了压，机身沉在履带上。
ne_enemy_heavy_slag_bot_down_1,重型机器人的警示灯闪了几下就灭了，喷嘴还在往地上滴熔渣。
ne_weak_heavy_slag_bot_tell,它的机身上竖着一根引导天线，你的扫描仪每扫一次，整台机器就抽动一下。它是靠产线的引导信号行走的。把信号盖掉，它就连地板在哪儿都不知道了。
ne_weak_heavy_slag_bot_action,用{0}盖掉它的引导信号
ne_weak_heavy_slag_bot_hit,你的扫描仪在引导频段上尖啸起来。重型机器人猛地停住，接着原地打转，把熔渣喷得满墙都是。
ne_weak_heavy_slag_bot_lost,重型熔渣机器人在原地打转，寻找它的引导线。
```

**Rationale:** Same key set and argument order as the existing bosses. No `_rumor`: nobody on the street knows these six. Elites have no hit / miss lines of their own: they fight with the regular's weapon and the regular's lines already name the attacker through `{0}`; only the `_down` lines, which say "the scav" / "the enforcer" / "the slag bot", are written anew. Each leader's `_toll` states both prices in his own voice (credits, or their pick of tonight's finds; the exact count is on the button, so the line names no number for it) and ends on the threat; `_paid` shows the seal opening by the same means the area's `_branch_trap` line shut it (gate winch, lockdown remote, ladle crew's lift). `_toll` lines are speech: in `en` the value begins and ends with a straight double quote, exactly as the existing `rumour_*` lines are written (`Localization/en.csv:934`), so whatever the loader does with those it does with these; `jp` uses 「」 and `zh` “”. If the first sim run shows the en quotes swallowed where the rumour lines keep theirs, match the rumour lines byte for byte.

**Verification:** V1.

**If this fails:** remove the appended lines.

---

### Step 2: Enemy definitions

Verify-Projex: Encouraged

**Objective:** Six bosses in `enemies.json`.
**Confidence:** High
**Depends on:** Step 1

**Files:** `ExpeditionFramework/enemies.json`

**Changes:** add each area's two after that area's last boss (`ne_enemy_sluice_boss`, `ne_enemy_drone_swarm`, `ne_enemy_slag_leader`), formatted like its neighbours.

Full shape, once:

```jsonc
// Leads the wreckers who keep a Sump side culvert open as a lure and drop its gate on whoever walks in
// (areas.json branch_trappers). Met only at the end of that passage, where he first names a price to raise the gate
// again (the branch_toll event). Not in the bosses pool, so no map card or customer rumour names him and he needs no
// _rumor text; he needs _toll and _paid instead.
"ne_enemy_wrecker_chief": {
  "name": "ne_enemy_wrecker_chief",
  "tags": ["ranged_style", "human", "boss"],
  "stats": { "hp": 22, "defense": 11, "attack": 4, "dice_count": 1, "dice_sides": 8, "armor": 1, "bleeds": 0, "bribe": 0, "drop_chance": 100, "drop_credits": 30, "weak_flash": 0 },
  "behavior": "ranged_boss",
  "attacks": {
    "harpoon": { "tags": ["projectile", "single_shot"], "hit": "ne_enemy_wrecker_chief_hit_0", "miss": "ne_enemy_wrecker_chief_miss_0" },
    "grapnel": { "tags": ["thrown"], "hit": "ne_enemy_wrecker_chief_hit_1", "miss": "ne_enemy_wrecker_chief_miss_1" }
  },
  "drops": "ne_drop_sluice",
  "texts": { "weak": "ne_weak_wrecker_chief" },
  "opening": "surprised",
  "interactions": [
    { "use": "read_boss" },
    {
      "id": "weak_point",
      "label": "ne_action_weak_point", "info": [ { "icon": "item" }, { "text": "ne_weak_wrecker_chief_action", "args": [ "item.name" ] } ],
      "group": "tactics", "in": "combat",
      "when": "run.boss_read && !run.weak_used",
      "uses": { "select": "#cutter", "each": false },
      "do": [ { "weak_hit": { "lost": 2 } } ]
    }
  ]
},
```

The other five — same shape, differing in:

| id | comment says | `tags` | stats `hp, defense, attack, dice, armor, bleeds, drop_credits` | `behavior` | attacks (`tags`; hit/miss keys) | `drops` | weak point `uses` → `weak_hit` |
|---|---|---|---|---|---|---|---|
| `ne_enemy_ringleader` | leads the looters who spliced into an Annex wing's lockdown and trip it on whoever walks in; `_toll` / `_paid` as above | `ranged_style`, `human`, `boss` | 28, 12, 6, 1d8, 1, 0, 60 | `ranged_boss` | `carbine` (`projectile`, `kinetic`, `semi_auto`, `loud`; own `_0`), `double` (`projectile`, `kinetic`, `semi_auto`; own `_1`) | `ne_drop_looter` | `#smoke`, `consume: 1` → `lost: 2` |
| `ne_enemy_scrap_boss` | leads the scrappers breaking up a Foundry casting line, who pour the gallery shut behind whoever walks in; `_toll` / `_paid` | `melee_style`, `human`, `boss` | 28, 13, 5, 1d8, 2, 0, 60 | `melee_boss` | `lance` (`burn`; own `_0`), `shoulder` (`blunt`, `heavy`; own `_1`) | `ne_drop_welder` | `#pry` (kept) → `lost: 1, armor: 1` |
| `ne_enemy_scav_chief` | a desperate scav grown into the head of a camp, at the end of a Sump side passage nobody shut on purpose (areas.json branch_elites); fights with the scav's zip guns and the scav's hit and miss lines | `ranged_style`, `human`, `boss` | 20, 10, 4, 1d6, 0, 0, 20 | `ranged_boss` | copy `ne_enemy_scav`'s two attacks whole (names, tags, `ne_enemy_scav_hit_N` / `_miss_N`) | `ne_drop_scav` | `#food`, `consume: 1` → `lost: 2` |
| `ne_enemy_sergeant` | a rogue enforcer with rank, at the end of an Annex side passage; fights with the enforcer's baton and lines. Deliberately not tagged `enforcer`: that tag makes whoever walks away the rival and feeds the security handshake, and a boss room is neither | `melee_style`, `human`, `boss` | 28, 13, 6, 1d8, 2, 1, 50 | `melee_boss` | copy `ne_enemy_enforcer`'s two attacks whole | `ne_drop_enforcer` | `#water`, `consume: 1` → `lost: 1, weaken: 1` |
| `ne_enemy_heavy_slag_bot` | the big one of the Foundry's slag bots, at the end of a side passage; fights with the slag bot's nozzle and lines | `ranged_style`, `boss` | 30, 13, 5, 2d4, 2, 0, 0 | `ranged_boss` | copy `ne_enemy_slag_bot`'s two attacks whole (incl. `sound`) | `ne_drop_slag` | `#scanner` (kept): copy `ne_enemy_drone_swarm`'s `do` (`ne_weak_scan_kept` line, then `weak_hit`) with `lost: 2` only |

All: `bribe` 0, `drop_chance` 100, `weak_flash` 0, `opening` `surprised`, `texts.weak` `ne_weak_<id without ne_enemy_>`, weak action info key `<weak>_action`. No `rep_rev` on any (none is the workers' boss), so beating one never costs revolution standing.

**Rationale:** Copy-and-change keeps intents, reads and weak-point plumbing identical to tested bosses. Copying a regular's attacks whole is what makes an elite read as that enemy, bigger. Weak points and their effects follow the fiction: a raft adrift and a man behind a shutter lose turns; a pried plate is broken armor; a shorted baton hits weaker; a fed man and a blinded machine are busy.

**Verification:** V2.

**If this fails:** remove the six definitions. A4 false (lint rejects shared text keys) → give the elites their own `_hit_N` / `_miss_N` keys as copies of the regular's lines (+12 keys per language) and adjust V1's count.

---

### Step 3: Pools and the trappers switch

Do-Projex: Encouraged

**Objective:** Make them reachable.
**Confidence:** High
**Depends on:** Steps 1, 2

**Files:** `ExpeditionFramework/areas.json`

**Changes:**

```jsonc
// Before (each of the three areas, as 2611290001-branch-routes-plan.md leaves it):
"branch_trappers": [],
"branch_elites": []

// After:
"branch_trappers": ["ne_enemy_wrecker_chief"],   "branch_elites": ["ne_enemy_scav_chief"]        // ne_sump
"branch_trappers": ["ne_enemy_ringleader"],      "branch_elites": ["ne_enemy_sergeant"]          // ne_annex
"branch_trappers": ["ne_enemy_scrap_boss"],      "branch_elites": ["ne_enemy_heavy_slag_bot"]    // ne_foundry
```

`vars` of `ne_sump`, `ne_annex`, `ne_foundry`: add `"branch_trappers": 50`, with a comment at the first: of the side passages you notice yourself, how many in a hundred a crew is keeping open as a lure (`branch_offer`, `rules.json`); needs a leader in `pools.branch_trappers`.

**Rationale:** One of each per area is the floor ("at least one per area"); either pool takes more later without touching any die, which is rolled before the pool is read. The var and the pool go in together so a lure never promises a crew that cannot be cast.

**Verification:** V2, V3, V4.

**If this fails:** empty the pools and remove the var (passages fall back to accidents ending at the night's boss).

---

### Step 4: Sim, docs and re-measure

**Objective:** The deal exercised every sim run; docs true; numbers measured.
**Confidence:** Medium (measured numbers; A5)
**Depends on:** Steps 1–3

**Files:** `sim.json`, `docs/side-passages.md`, `docs/extending.md`, `docs/balance.md`, `README.md`

**Changes (`sim.json`):**

1. Bot `delver`: insert before its first `val.scene.event` rule:
```json
{ "when": "val.scene.event && player.hp * 2 <= player.max_hp", "pick": ["toll_pay", "toll_hand"] },
{ "when": "val.scene.event", "pick": ["toll_fight"] },
```
2. `expect.offered`: append `"toll_pay"`, `"toll_hand"`, `"toll_fight"`.

**Changes (docs):**

- `docs/side-passages.md`: section "Who waits at the end" — table of the six by area and kind (numbers, weak point tool, what it does); trappers: the price per area (60 / 180 / 300 cr) or 50–75% of the night's finds at their pick, what paying, handing over and refusing each cost and give; note that no card or customer names any of them and what a boss rumour means on such a night.
- `docs/extending.md`: pools table rows `branch_trappers | Enemies | The leader at the end of a trapped side passage; needs the boss keys except _rumor, plus <id>_toll ({0} = price) and <id>_paid` and `branch_elites | Enemies | The boss at the end of an untrapped side passage (60%); needs the boss keys except _rumor`; patch example line `"add": { "pools.branch_elites": ["my_mod:my_boss"] }`.
- `docs/balance.md`: re-run at `--runs 4000`; update the side-passage line (rows 57–59, now with the share that paid) and any baseline number that moved.
- `README.md:106`: "The 23 enemies" → "The 29 enemies".

**Rationale:** A bot that pays when hurt and fights when not exercises all three exits. The rules are unchanged by the goods price becoming a share: the ids are the same, and the sim can offer `toll_hand` at all only because ef-sim now counts finds as held (before that its only finds were the ground pile, emptied on every room change). The toll rules live here, not in 2611290001-branch-routes-plan.md, because there the ids can never be offered and an unused bot rule and an unmet `expect.offered` both fail the run.

**Verification:** V3–V6.

**If this fails:** `branch_paid` 0 in all pinned rows (A5) → read why from the run (never hurt on arrival, or never able to afford either price) and move the bot's health threshold, not the content; a price nobody in the sim can meet is a tuning finding to report (branch-routes D3), not to hide.

---

## Verification Plan

`<ef-root>` = Expedition Framework checkout with `reroute`. `<work-root>` = this plan's worktree. PowerShell. `\|` inside a table cell is a markdown-escaped `|`.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C3 | `python -c "import io,sys;k=[[l.split(',',1)[0] for l in io.open(f'<work-root>/Localization/{n}.csv',encoding='utf-8-sig').read().splitlines() if l.strip() and not l.startswith('#')] for n in('en','jp','zh')];b=('wrecker_chief','ringleader','scrap_boss','scav_chief','sergeant','heavy_slag_bot');c=[len([x for x in k[0] if x.startswith(('ne_enemy_'+i,'ne_weak_'+i))]) for i in b];print(c);sys.exit(0 if k[0]==k[1]==k[2] and c==[15,15,15,9,9,9] else 1)"` | prints `[15, 15, 15, 9, 9, 9]`, exit 0 | missing / misordered key |
| V2 | C1, C2 | `dotnet run -c Release --no-build --project <ef-root>/tools/EfSim -- lint <work-root>` | exit 0, no problems | bad enemy shape, unknown refs |
| V3 | C4 | `dotnet run -c Release --no-build --project <ef-root>/tools/EfSim -- run <work-root> --runs 2000 --digest --tally \| Set-Content -Encoding utf8 <scratch>/run.txt; $LASTEXITCODE` | `0` (no `FAIL`, no missing text, the three toll ids offered) | dynamic keys (`_intro`, `_toll`, `_paid`, weak texts) missing; toll never reached; runtime errors |
| V4 | C4 (who is met, deal taken) | `python -c "import io,sys;L=io.open('<scratch>/run.txt',encoding='utf-8-sig').read().splitlines();i=L.index('tally: mean of run.NAME at run end');n=L[i+1].split()[5:];R=[l.split()[-len(n):] for l in L[i+2:] if l.split() and l.split()[0] in('runs[57]','runs[58]','runs[59]')];g=lambda c:[float(r[n.index(c)]) for r in R];b,t,p=g('branch_new_boss'),g('branch_trap'),g('branch_paid');print(b,t,p);sys.exit(0 if len(R)==3 and all(0.6<=x<=0.95 for x in b) and all(0.3<=x<=0.65 for x in t) and max(p)>0 else 1)"` | `branch_new_boss` 0.6–0.95 and `branch_trap` 0.3–0.65 in all three rows (expected ≈ 0.8 and ≈ 0.5 of the ≥ 85% that branch), some `branch_paid` > 0, exit 0 | a pool not read; lure never rolled in an area; deal never taken |
| V5 | C4 | `python <work-root>/tools/matched.py <work-root>/sim.json <scratch>/run.txt; $LASTEXITCODE` and `python tools/rumour_keys.py` (from `<work-root>`) | `0` and its usual pass output | balance gate; rumour key set disturbed |
| V6 | C5 | `(Select-String -Path <work-root>/docs/side-passages.md,<work-root>/docs/extending.md -Pattern 'branch_trappers' -List).Count; Select-String -Path <work-root>/README.md -Pattern 'The 29 enemies' -Quiet` | `2`, `True` | docs left out |
| V7 | C4 (bot rules used) | `Select-String -Path <scratch>/run.txt -Pattern 'WARN.*delver'` | no output | a toll rule never picked |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| In-game (by the user): reach each of the six; intro, look, hit/miss/down and weak-point lines read right; weak point works with the tool; each leader's demand reads as a price, and each of pay / hand over / fight does what its button says | C1, C3 | ef-sim proves keys resolve, not that they read well or fit the screen |
| None of the six reads as a named character or as someone "still at a post" | C1 | the user's stated taste |
| An elite reads as the regular enemy grown, with the regular's hit and miss lines under its name | C3 | prose fit |
| Boss difficulty and toll price feel right for a sealed-in night (rows 57–59 KO, clear and paid share vs before) | C1 | tuning judgment |
| jp / zh prose quality | C3 | language judgment |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V2, V3 | lint clean; fights run |
| C2 | V2, V4, V5 (`rumour_keys.py`) | reachable through passages only, each by its own cause |
| C3 | V1, V3 | 72 keys, parallel, all resolve |
| C4 | V3, V4, V5, V7 | pass |
| C5 | V6 | pass |

---

## Rollback Plan

1. Abandon the execution branch or revert the squash commit; pools empty and no `branch_trappers` var → passages are accidents ending at the night's boss, the toll event is unreachable again.

---

## Revision Log

- **2026-11-29:** Boss set replaced. Out: three named characters (Headgate Keeper, Quartermaster, Pourmaster; 39 keys; pool `branch_bosses`; weak points `#cutter` air hose, `#keycard`, `#pry` tilt gear) — the first draft is in this file's git history. In: three trapper leaders and three elite regulars (72 keys; pools `branch_trappers`, `branch_elites`; area var `branch_trappers: 50`; `_toll` / `_paid` texts; elites reuse the regular's hit / miss keys; `sim.json` bot rules and `expect.offered`). Touched: header, Summary, C1–C4, Out of Scope, Current State, Key Files, Constraints, Assumptions, Overview, Steps 1–4, V1, V3, V4, V6, V7, judgment checks, Decisions D1–D7, Risks. Revised in place rather than superseded: the plan's job (fill the side-passage pools with boss content after the routes plan), its files and its verification shape hold; the content set is what was wrong — trigger: user rejected the three as bland ("Man keep guarding because he's not told to stop."? "Can't help to check your keycards mid-fight"?), noted the pack already has four bosses still holding a post, wants no unique lore-heavy characters, and redirected: trappers who shut you in and want your bag (a crew leader, a type like the Sluice Boss, with a way out besides a fight) and elite versions of regular enemies ("Actually I think both."); weak points must come from what the enemy is or does.

- **2026-11-29 (2):** The three `_toll` lines (× 3 languages) now offer "our pick" of tonight's finds instead of all of them; Current State, A5, the docs line and the sim rationale follow. Bot rules and `expect.offered` unchanged — trigger: user set the trappers' goods price: "Actually 50%-75%" (2611290001-branch-routes-plan.md, Revision Log (3)).

---

## Notes

### Decisions

- **D1 — Six bosses: one trapper leader and one elite regular per area.** The floor the user set (a crew per area; at least one elite per area). Each pool takes more later.
- **D2 — Never rumoured.** Not in `pools.bosses` → no map card, no customer line, no `_rumor`/`rumour_*` keys, `tools/rumour_keys.py` untouched. Leaving the known route is the point: the street knows the area's boss, not what is past a sealed door.
- **D3 — Reuse existing drop tables** (leaders: `ne_drop_sluice`, `ne_drop_looter`, `ne_drop_welder`; elites: the regular's own). `loot.json` is being edited by another session, and the passage's reward is already the ×1.5 jackpot and a fourth find. Own tables can follow.
- **D4 — Stats inside each area's current boss range, not above.** `cornered` adds +1/+1 on top. Leaders and elites are of a size; what sets a leader apart is the deal, not hit points.
- **D5 — This plan Requires branch-routes, not the reverse.** Bosses landed first would be unreachable: nothing could run their `_intro`, `_toll`, `_paid` and weak-point keys (built at run time, invisible to lint) until the passages existed. Landed second, the pinned sim rows exercise them the moment the pool lines go in, and branch-routes is playable on its own in between (accidents ending at the night's boss).
- **D6 — A leader fights alone.** The crew is in the fiction (lamps on the raft, the gantry, the packed crates) and leaves when he falls. Mustering crew members beside him would need encounter content and re-balancing of rooms that already carry `cornered`; the boss room's existing guard case (`run.alarm >= 8`) still adds a regular now and then.
- **D7 — Which regular becomes the elite, and why not the user's "hound pack leader".** Sump: the scav (the area's signature human; rats already have the Brood Mother). Annex: the enforcer (the user's own example). Foundry: the slag bot, because the hounds' elite already exists as a night boss (`ne_enemy_slag_leader`, "Slag Hound pack leader") and a second pack leader would be the same enemy twice; the welder was passed over because the scrap boss already fights with a torch.
- **D8 — Weak points, each from the enemy, with the tool following.** Wrecker chief: he is on moving water, held by a line → cut it (`#cutter`). Ringleader: his crew owns the lockdown but not the fire system → smoke makes the building act (`#smoke`; a smoke weak point exists on two other bosses, in other areas, and that is fine). Scrap boss: improvised plate → pry it (`#pry`; same effect family as the Foreman's cracked armor, different cause). Scav chief: hunger → food. Sergeant: a live baton run too hot → water shorts it (the regular enforcer's own down line already has its baton "short out with a wet hiss"). Heavy slag bot: a guided machine → drown the signal (`#scanner`, as with the drones, which are also machines). `#keycard` and `#light` stay unused: nothing here calls for them.
- **D9 — The sergeant is not tagged `enforcer`.** Keeps the rival's origin (a plain enforcer who walked away) and the security handshake out of a boss room. Cost: beating him does not count as an enforcer for security standing. Accepted.

### Risks

- Row indices 57–59 assume `sim.json` as branch-routes leaves it; another session is editing `sim.json` → re-check indices in V4 at execution.
- A tougher end boss on about 80% of pinned passages may make those rows very lethal, and the deal makes some of them cheap; both are information for tuning (branch-routes D3), not a gate here.
- A5: if `delver` rarely holds 60 / 180 / 300 credits and rarely has finds on arrival, the paid share is tiny; V4 only asks for above 0.
- Prose and names are first drafts in three languages; the in-game read is the real check. jp/zh type names (難破屋の頭 / 打劫船头目 for "wrecker chief" in particular) are the likeliest to want a native ear.
- Shared hit / miss keys (A4): a later rewording of a regular's lines changes its elite's too. Intended.

### Split Decision

`No split — single scope, within size budget` (4 steps). Itself the content half of a split from 2611290001-branch-routes-plan.md.

### Open Questions

- (none blocking; names and prose are the user's to redirect again)
