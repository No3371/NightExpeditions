# branch-bosses

> **Status:** Ready
> **Author:** Claude Fable 5.2 (planning agent)
> **Parent:** 2611290001-branch-routes-plan.md
> **Source:** Direct request (user, on how a side passage ends: "I think we may have new bosses, but sometimes use existing bosses.")
> **Related Projex:** 2611290001-branch-routes-plan.md (this plan Requires it) | 2611290001-reroute-effect-plan.md (Expedition Framework repo) | 2611270430-ne-content-expansion-b-imagine.md (boss lore: every boss is still doing a job)
> **Worktree:** Yes

---

## Summary

Three side-passage bosses, one per area, met only at the end of a side passage: the Headgate Keeper (Sump), the Quartermaster (Annex), the Pourmaster (Foundry). Each is the one who works the thing that sealed the player in. They fill the `branch_bosses` pools that 2611290001-branch-routes-plan.md leaves empty; from then on a taken passage ends at one of them 70% of the time and at the night's own boss 30%.

**Scope:** `ExpeditionFramework/enemies.json`, `ExpeditionFramework/areas.json` (three pool lines), `Localization/*.csv`, `docs/`, `README.md` count. No rules/kit/combat change, no new loot tables, no map cards, no customer rumours.
**Estimated Changes:** 2 JSON files, 3 CSV files (+39 lines each), 4 doc files.

---

## Objective

### Problem / Gap / Need

After 2611290001-branch-routes-plan.md a side passage can only end at the night's own boss (its `branch_bosses` pools are empty). The user wants new bosses there, with existing ones only sometimes.

### Success Criteria

- [ ] C1 — Enemies `ne_enemy_headgate_keeper`, `ne_enemy_quartermaster`, `ne_enemy_pourmaster` exist, tagged `boss`, with `read_boss` and a `weak_point` action, modelled on the area's existing bosses.
- [ ] C2 — Each area's `branch_bosses` pool holds its one new boss; `bosses` pools unchanged (no map card, no customer rumour can name them).
- [ ] C3 — 13 text keys per boss (name, `_look`, `_intro`, `_hit_0/1`, `_miss_0/1`, `_down_0/1`, weak `_tell`, `_action`, `_hit`, `_lost`) in `en`, `jp`, `zh`; files stay line-parallel.
- [ ] C4 — `ef-sim run` passes; pinned side-passage rows 57–59 meet a new boss in 40%–90% of runs (`run.branch_new_boss` tally); `tools/matched.py` exits 0; `tools/rumour_keys.py` still passes.
- [ ] C5 — Docs updated (`side-passages.md`, `extending.md` pools table, `balance.md` rows 57–59, `README.md` enemy count).

### Out of Scope

- The recast mechanism, the 70/30 split, `run.branch_new_boss`, the rumour handling (all in 2611290001-branch-routes-plan.md).
- `_rumor` keys, `rumour_<area>_boss_<id>` lines, intel slots: these bosses are never rumoured (Decisions D2).
- New loot tables (D3). Sounds. A second boss per area.

---

## Context

### Current State

- Boss template (e.g. `ne_enemy_pump_warden`, `ExpeditionFramework/enemies.json:160-214`): `tags` incl. `boss` + style + optional `human`; `stats` `hp`, `defense`, `attack`, `dice_count`, `dice_sides`, `armor`, `bleeds`, `bribe`, `drop_chance: 100`, `drop_credits`, `weak_flash`; `behavior` `melee_boss` | `ranged_boss`; two `attacks` with `tags`/`hit`/`miss`; `drops`; `texts.weak`; `opening: surprised`; `interactions`: `{ "use": "read_boss" }` + a `weak_point` action (`uses` an item group, `do: weak_hit`).
- Existing numbers — Sump: hp 18–24, def 10–11, atk 3–5, armor 0–1. Annex: Lockdown hp 32, def 12, atk 6, 2d4, armor 2. Foundry: Foreman hp 25, def 14, atk 5, 1d6, armor 2.
- Weak points in use: `#smoke` ×2, `#food` ×2, flashbang (`weak_flash`), `#explosive`, `#smokes`, `#scanner`, `#water`. Unused tool groups (`rules.json:3-23`): `#cutter`, `#keycard`, `#pry`, `#light`.
- Text keys a boss needs (`docs/extending.md:188-189`, `combat.json:163,190,505`, `rules.json:351`): `<id>`, `<id>_intro`, `<weak>_tell`, `<weak>_hit`, `<weak>_lost`, plus `_look`, `_hit_N`, `_miss_N`, `_down_N` like every enemy, plus the weak action's own info key. `<id>_rumor` only for `pools.bosses` members.
- `combat_end` sets `run.rep_rev_boss` from `role.boss.rep_rev` (only the slag leader has it).
- After 2611290001-branch-routes-plan.md: `pools.branch_bosses: []` in the three areas; taking a passage rolls 70% to cast `branch_boss` from that pool and recast `boss` from it; an empty pool leaves the night's boss.

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/enemies.json` | enemies | 3 boss definitions |
| `ExpeditionFramework/areas.json` | pools | fill `branch_bosses` ×3 |
| `Localization/en.csv`, `jp.csv`, `zh.csv` | text | 39 keys each, appended |
| `docs/side-passages.md`, `docs/extending.md`, `docs/balance.md`, `README.md` | docs | bosses, pool row, numbers, count |

### Dependencies

- **Requires:** 2611290001-branch-routes-plan.md executed and closed (pools, recast, pinned sim rows, `branch_new_boss` tally exist). Transitively the Expedition Framework `reroute` effect.
- **Blocks:** nothing.

### Constraints

- Follow the existing boss shape exactly (copy the area's closest boss, change numbers/texts).
- CSVs line-parallel; append in the same order to all three.
- Source Hygiene: JSONC comments say what and why, no projex IDs.
- Another session is editing `ExpeditionFramework/loot.json`, `sim.json`, `docs/extending.md`: this plan does not touch `loot.json` or `sim.json`; re-read `docs/extending.md` at execution.

### Assumptions

- A1 — `uses` without `consume` leaves the tool in the bag (as the scanner weak point; verify on `ne_enemy_drone_swarm`).
- A2 — Attack tags used here (`blunt`, `heavy`, `projectile`, `kinetic`, `single_shot`, `semi_auto`, `loud`, `spray`) are all in use already or named in `docs/extending.md:152`.
- A3 — Sim rows 57–59 and tally column `branch_new_boss` exist as 2611290001-branch-routes-plan.md specifies (re-check indices: another session may have added rows).

### Impact Analysis

- **Direct:** files above.
- **Adjacent:** pinned side-passage rows' KO/clear change (a tougher end boss most nights); baseline rows only where the `random` bot takes a passage.
- **Downstream:** players meet bosses no rumour names; extension packs can add their own with a `pools.branch_bosses` patch.

---

## Implementation

### Overview

Texts first, then enemies, then pools (the pool line is what makes them reachable), then docs + re-measure.

Design of the three (each "still doing a job", and the job is the seal):

| Boss | Area | Style | hp / def / atk / dice / armor / credits | Weak point | Why this one |
|---|---|---|---|---|---|
| Headgate Keeper | Sump | melee, human | 24 / 11 / 4 / 1d8 / 2 / 30 | `#cutter`: cut his air hose → loses 2 turns | He dropped the sluice gate behind you |
| Quartermaster | Annex | ranged, human | 30 / 12 / 6 / 2d4 / 1 / 60 | `#keycard`: he must stop and check it → loses 2 turns | The lockdown seals the wing around his armory cage |
| Pourmaster | Foundry | melee, human | 30 / 13 / 5 / 1d8 / 2 / 60 | `#pry`: jam the ladle's tilt gear → loses 2 turns | He tipped the pour that filled the corridor |

Numbers sit at the top of each area's existing range, not above it: the side passage already adds `cornered` (+1/+1), a longer road and no way home.

### Step 1: Texts

Do-Projex: Encouraged

**Objective:** 39 keys × 3 languages, appended in this order.
**Confidence:** High
**Depends on:** None

**Files:** `Localization/en.csv`, `Localization/jp.csv`, `Localization/zh.csv`

**Changes:** append.

`en.csv`
```
ne_enemy_headgate_keeper,The Headgate Keeper
ne_enemy_headgate_keeper_intro,The culvert opens on the old headgate chamber. A figure in a brass diving helmet turns from the wheel he has guarded since the water came up—nobody ever told him to stop.
ne_enemy_headgate_keeper_look,Sealed in a patched canvas diving suit and trailing a rubber air hose into the dark, the Headgate Keeper hefts a long iron gate-key like a mace.
ne_enemy_headgate_keeper_hit_0,The iron gate-key swings round and stoves you in for {1} health.
ne_enemy_headgate_keeper_hit_1,{0} drives a lead-soled boot into your ribs for {1} health.
ne_enemy_headgate_keeper_miss_0,The gate-key rings off the wheel housing and showers you in rust.
ne_enemy_headgate_keeper_miss_1,{0} lunges and the air hose snaps taut and hauls him up short.
ne_enemy_headgate_keeper_down_0,The Headgate Keeper sinks to the chamber floor. The glass of his helmet fogs over and does not clear.
ne_enemy_headgate_keeper_down_1,He folds over the wheel he guarded. Somewhere below you the gates stay shut.
ne_weak_headgate_keeper_tell,Every breath he takes comes down the one rubber hose trailing behind him. Cut it and he'll be fighting his own helmet.
ne_weak_headgate_keeper_action,Cut the air hose with {0}
ne_weak_headgate_keeper_hit,The hose parts with a hiss. The Keeper claws at his collar bolts and forgets you entirely.
ne_weak_headgate_keeper_lost,Starved of air, the Keeper wrestles with his own helmet.
ne_enemy_quartermaster,The Quartermaster
ne_enemy_quartermaster_intro,The sealed wing ends at an armory cage. Behind the issue window a man in a pressed and rotting uniform racks a riot gun. No requisition form and no entry—he has turned people away for years.
ne_enemy_quartermaster_look,Behind a steel issue counter stacked with yellowed forms, the Quartermaster sights down a riot gun with a clerk's patience.
ne_enemy_quartermaster_hit_0,The riot gun booms through the issue window and takes {1} health off you.
ne_enemy_quartermaster_hit_1,{0} fires again without hurry and the pattern clips you for {1} health.
ne_enemy_quartermaster_miss_0,Buckshot chews the doorframe beside you into splinters.
ne_enemy_quartermaster_miss_1,{0} stops to work the slide and stamp something. The shot goes into the ceiling.
ne_enemy_quartermaster_down_0,The Quartermaster slides down behind his counter and a drift of forms settles over him.
ne_enemy_quartermaster_down_1,He sets the riot gun on the counter like a returned item and does not get up.
ne_weak_quartermaster_tell,His eyes keep flicking to the card reader bolted to his counter. Show him a security keycard and he will stop to check it—he can't help himself.
ne_weak_quartermaster_action,Hold {0} up to the issue window
ne_weak_quartermaster_hit,He lowers the gun and leans in to read the card. Procedure. It costs him everything.
ne_weak_quartermaster_lost,The Quartermaster squints at the keycard and mouths the serial number.
ne_enemy_pourmaster,The Pourmaster
ne_enemy_pourmaster_intro,The gallery ends under the big ladle. A figure in a silvered heat suit stands at the tilt lever—the one who poured the corridor shut behind you—and reaches for a skimming rod still glowing at the tip.
ne_enemy_pourmaster_look,In a silvered heat suit and a smoked-glass faceplate, the Pourmaster rests one glove on the ladle's tilt lever and holds a ten-foot skimming rod in the other.
ne_enemy_pourmaster_hit_0,The glowing rod whips across you and burns {1} health away.
ne_enemy_pourmaster_hit_1,{0} flicks a ribbon of slag off the rod and it catches you for {1} health.
ne_enemy_pourmaster_miss_0,The rod scores a smoking line across the floor plates at your feet.
ne_enemy_pourmaster_miss_1,{0} throws slag wide. It spatters the wall and hangs there glowing.
ne_enemy_pourmaster_down_0,The Pourmaster drops the rod and it lies there cooling from orange to grey.
ne_enemy_pourmaster_down_1,The silvered suit crumples at the foot of the ladle. Overhead the last of the pour ticks as it sets.
ne_weak_pourmaster_tell,The tilt gear behind him is all that holds the ladle level and his hand never leaves the lever. Jam a bar in the teeth and he'll have to fight the ladle instead of you.
ne_weak_pourmaster_action,Jam {0} into the tilt gear
ne_weak_pourmaster_hit,The gear bites the bar and shrieks. The ladle lurches and the Pourmaster throws his whole weight on the lever to hold it.
ne_weak_pourmaster_lost,The Pourmaster hangs off the tilt lever, holding the ladle back.
```

`jp.csv`
```
ne_enemy_headgate_keeper,堰門の番人
ne_enemy_headgate_keeper_intro,暗渠の先は古い堰門室だった。真鍮の潜水ヘルメットをかぶった人影が、水が上がったあの日から守り続けてきたハンドルから振り向く。やめていいと告げる者は、ついに現れなかったのだ。
ne_enemy_headgate_keeper_look,継ぎはぎだらけの帆布の潜水服に身を包み、ゴムの送気ホースを闇の奥へ引きずっている。堰門の番人は、長い鉄の門鍵を戦棍のように構えた。
ne_enemy_headgate_keeper_hit_0,鉄の門鍵が唸りを上げて叩き込まれ、体力を {1} 失った。
ne_enemy_headgate_keeper_hit_1,{0}の鉛底の靴が脇腹にめり込み、体力を {1} 失った。
ne_enemy_headgate_keeper_miss_0,門鍵がハンドルの覆いに当たって鳴り響き、錆が降りかかった。
ne_enemy_headgate_keeper_miss_1,{0}が踏み込んだが、送気ホースが張りつめてつんのめった。
ne_enemy_headgate_keeper_down_0,堰門の番人が床に沈み込む。ヘルメットのガラスが曇り、二度と晴れなかった。
ne_enemy_headgate_keeper_down_1,守り続けたハンドルに覆いかぶさるように倒れた。足元のどこかで、門は閉じたままだ。
ne_weak_headgate_keeper_tell,奴の息はすべて、背後に引きずる一本のゴムホースを通っている。切ってしまえば、奴は自分のヘルメットと格闘する羽目になる。
ne_weak_headgate_keeper_action,{0}で送気ホースを切る
ne_weak_headgate_keeper_hit,ホースが音を立てて切れた。番人は襟元のボルトをかきむしり、こちらのことなど忘れている。
ne_weak_headgate_keeper_lost,息が続かず、番人は自分のヘルメットと格闘している。
ne_enemy_quartermaster,補給係長
ne_enemy_quartermaster_intro,封鎖された棟の突き当たりは武器庫の金網だった。払出窓口の奥で、折り目正しく朽ちた制服の男が暴徒鎮圧銃の遊底を引く。申請書なき者は通さない。何年もそうして追い返してきたのだ。
ne_enemy_quartermaster_look,黄ばんだ書類が積まれた鉄の払出台の向こうで、補給係長は事務員の辛抱強さで暴徒鎮圧銃の照準を合わせている。
ne_enemy_quartermaster_hit_0,払出窓口越しに暴徒鎮圧銃が轟き、体力を {1} 失った。
ne_enemy_quartermaster_hit_1,{0}が急ぐでもなくもう一発撃ち、散弾がかすめて体力を {1} 失った。
ne_enemy_quartermaster_miss_0,散弾がすぐ脇の戸枠を木っ端に変えた。
ne_enemy_quartermaster_miss_1,{0}は手を止めて遊底を引き、何かに判を押した。弾は天井に吸い込まれた。
ne_enemy_quartermaster_down_0,補給係長が払出台の陰に崩れ落ち、書類の束がその上に降り積もった。
ne_enemy_quartermaster_down_1,返納品のように暴徒鎮圧銃を台に置き、彼はそのまま起き上がらなかった。
ne_weak_quartermaster_tell,奴の目は、払出台に据え付けられたカードリーダーへ何度も泳ぐ。保安キーカードを見せれば、確認せずにはいられないはずだ。
ne_weak_quartermaster_action,{0}を払出窓口にかざす
ne_weak_quartermaster_hit,彼は銃を下ろし、カードを読もうと身を乗り出した。手順どおりに。その代償はあまりに大きい。
ne_weak_quartermaster_lost,補給係長は目を細めてキーカードを見つめ、通し番号を口の中で読み上げている。
ne_enemy_pourmaster,鋳込み頭
ne_enemy_pourmaster_intro,通路は大取鍋の真下で終わっていた。銀色の耐熱服の人影が傾動レバーの前に立っている。背後の通路を湯で埋めた張本人だ。先端がまだ赤く光る湯かき棒に手を伸ばした。
ne_enemy_pourmaster_look,銀色の耐熱服に遮光ガラスの面。鋳込み頭は片手を取鍋の傾動レバーに置き、もう片方の手に三メートルの湯かき棒を握っている。
ne_enemy_pourmaster_hit_0,赤熱した棒が横薙ぎに走り、体力を {1} 焼き取られた。
ne_enemy_pourmaster_hit_1,{0}が棒の先からノロを振り飛ばし、それを浴びて体力を {1} 失った。
ne_enemy_pourmaster_miss_0,棒が足元の床板に煙を上げる線を刻んだ。
ne_enemy_pourmaster_miss_1,{0}の飛ばしたノロは大きく逸れ、壁に張りついて光っている。
ne_enemy_pourmaster_down_0,鋳込み頭が棒を取り落とした。棒は橙から灰色へと冷めていく。
ne_enemy_pourmaster_down_1,銀色の耐熱服が取鍋の足元に崩れた。頭上では、最後の湯が固まりながらぱちぱちと鳴っている。
ne_weak_pourmaster_tell,奴の背後の傾動ギアだけが取鍋を水平に保っていて、奴の手は決してレバーを離れない。歯車に棒を噛ませれば、奴の相手はこちらではなく取鍋になる。
ne_weak_pourmaster_action,{0}を傾動ギアに噛ませる
ne_weak_pourmaster_hit,ギアが棒を噛んで悲鳴を上げた。取鍋がぐらりと傾き、鋳込み頭は全体重をレバーにかけて押さえ込む。
ne_weak_pourmaster_lost,鋳込み頭はレバーにぶら下がり、取鍋を必死に押さえている。
```

`zh.csv`
```
ne_enemy_headgate_keeper,闸门看守
ne_enemy_headgate_keeper_intro,暗渠尽头是旧闸门室。一个戴着黄铜潜水头盔的身影从绞轮前转过身来——自打水漫上来那天起他就守在这里，从没有人叫他停下。
ne_enemy_headgate_keeper_look,闸门看守裹在打满补丁的帆布潜水服里，身后拖着一根伸进黑暗的橡胶输气管，手里像抡钉锤一样掂着一把长长的铁闸钥。
ne_enemy_headgate_keeper_hit_0,铁闸钥抡圆了砸在你身上，打掉 {1} 点生命。
ne_enemy_headgate_keeper_hit_1,{0}的铅底靴一脚踹进你的肋下，打掉 {1} 点生命。
ne_enemy_headgate_keeper_miss_0,闸钥砸在绞轮罩上当的一声，铁锈落了你一身。
ne_enemy_headgate_keeper_miss_1,{0}猛扑过来，输气管却一下绷直，把他拽了个趔趄。
ne_enemy_headgate_keeper_down_0,闸门看守瘫倒在地。头盔的玻璃起了雾，再也没有散开。
ne_enemy_headgate_keeper_down_1,他伏倒在自己守了多年的绞轮上。脚下某处，闸门依旧紧闭。
ne_weak_headgate_keeper_tell,他的每一口气都靠身后拖着的那根橡胶管。把它割断，他就只顾得上跟自己的头盔较劲了。
ne_weak_headgate_keeper_action,用{0}割断输气管
ne_weak_headgate_keeper_hit,管子嘶的一声断开。看守拼命去抠领口的螺栓，早把你忘在了脑后。
ne_weak_headgate_keeper_lost,看守喘不上气，正跟自己的头盔较劲。
ne_enemy_quartermaster,军需官
ne_enemy_quartermaster_intro,封锁区的尽头是军械库的铁笼。发放窗口后面，一个制服笔挺却早已朽烂的男人拉动防暴枪的枪栓。没有申领单就不许进——这些年他一直这样把人挡在外面。
ne_enemy_quartermaster_look,铁制发放台上堆着发黄的表格，军需官隔着台子，以办事员的耐心端着防暴枪瞄准。
ne_enemy_quartermaster_hit_0,防暴枪隔着发放窗口轰响，打掉你 {1} 点生命。
ne_enemy_quartermaster_hit_1,{0}不紧不慢地又开一枪，霰弹擦中你，打掉 {1} 点生命。
ne_enemy_quartermaster_miss_0,霰弹把你身旁的门框啃成了碎木片。
ne_enemy_quartermaster_miss_1,{0}停下来拉了拉枪栓，又在什么东西上盖了个章。这一枪打进了天花板。
ne_enemy_quartermaster_down_0,军需官顺着发放台滑了下去，一沓表格飘落在他身上。
ne_enemy_quartermaster_down_1,他把防暴枪像归还物品一样放在台面上，再也没有起身。
ne_weak_quartermaster_tell,他的目光不停瞟向固定在台面上的读卡器。亮出一张安保门禁卡，他一定会停下来核对——他忍不住。
ne_weak_quartermaster_action,把{0}举到发放窗口前
ne_weak_quartermaster_hit,他放下枪，探身去看那张卡。这是规程。代价是他的一切。
ne_weak_quartermaster_lost,军需官眯眼盯着门禁卡，嘴里默念着编号。
ne_enemy_pourmaster,浇铸长
ne_enemy_pourmaster_intro,廊道在大钢水包下方到了头。一个穿镀银隔热服的身影站在倾转杆旁——正是他把你身后的走廊浇死的——伸手去拿一根尖端还在发红的扒渣杆。
ne_enemy_pourmaster_look,镀银隔热服，烟色玻璃面罩。浇铸长一手搭在钢水包的倾转杆上，另一手握着三米长的扒渣杆。
ne_enemy_pourmaster_hit_0,烧红的杆子横扫过来，烫掉你 {1} 点生命。
ne_enemy_pourmaster_hit_1,{0}从杆头甩出一道熔渣，溅在你身上，打掉 {1} 点生命。
ne_enemy_pourmaster_miss_0,杆子在你脚边的地板上划出一道冒烟的痕。
ne_enemy_pourmaster_miss_1,{0}甩出的熔渣偏得老远，糊在墙上兀自发亮。
ne_enemy_pourmaster_down_0,浇铸长松开了杆子，它躺在地上由橙转灰，渐渐冷却。
ne_enemy_pourmaster_down_1,镀银的隔热服瘫倒在钢水包脚下。头顶上，最后一点铁水在凝固中噼啪作响。
ne_weak_pourmaster_tell,全靠他身后的倾转齿轮才稳住那只钢水包，他的手一刻也不离开杆子。往齿轮里卡根撬棍，他要对付的就是钢水包而不是你了。
ne_weak_pourmaster_action,把{0}卡进倾转齿轮
ne_weak_pourmaster_hit,齿轮咬住撬棍，发出尖啸。钢水包猛地一歪，浇铸长把全身重量压上杆子才稳住它。
ne_weak_pourmaster_lost,浇铸长吊在倾转杆上，死命稳住钢水包。
```

**Rationale:** Same key set and argument order as the existing bosses (`{0}` name, `{1}` damage; weak action `{0}` = item name). No `_rumor`: nobody on the street knows these three.

**Verification:** V1.

**If this fails:** remove the appended lines.

---

### Step 2: Enemy definitions

Verify-Projex: Encouraged

**Objective:** Three bosses in `enemies.json`.
**Confidence:** High
**Depends on:** Step 1

**Files:** `ExpeditionFramework/enemies.json`

**Changes:** add each after its area's last boss (`ne_enemy_sluice_boss`, `ne_enemy_drone_swarm`, `ne_enemy_slag_leader`), formatted like its neighbours.

```jsonc
// Met only at the end of a Sump side passage (areas.json branch_bosses): he works the gate that dropped behind you.
// Not in the bosses pool, so no map card or customer rumour names him and he needs no _rumor text.
"ne_enemy_headgate_keeper": {
  "name": "ne_enemy_headgate_keeper",
  "tags": ["melee_style", "human", "boss"],
  "stats": { "hp": 24, "defense": 11, "attack": 4, "dice_count": 1, "dice_sides": 8, "armor": 2, "bleeds": 0, "bribe": 0, "drop_chance": 100, "drop_credits": 30, "weak_flash": 0 },
  "behavior": "melee_boss",
  "attacks": {
    "gate_key": { "tags": ["blunt", "heavy"], "hit": "ne_enemy_headgate_keeper_hit_0", "miss": "ne_enemy_headgate_keeper_miss_0" },
    "boot": { "tags": ["blunt"], "hit": "ne_enemy_headgate_keeper_hit_1", "miss": "ne_enemy_headgate_keeper_miss_1" }
  },
  "drops": "ne_drop_sluice",
  "texts": { "weak": "ne_weak_headgate_keeper" },
  "opening": "surprised",
  "interactions": [
    { "use": "read_boss" },
    {
      "id": "weak_point",
      "label": "ne_action_weak_point", "info": [ { "icon": "item" }, { "text": "ne_weak_headgate_keeper_action", "args": [ "item.name" ] } ],
      "group": "tactics", "in": "combat",
      "when": "run.boss_read && !run.weak_used",
      "uses": { "select": "#cutter", "each": false },
      "do": [ { "weak_hit": { "lost": 2 } } ]
    }
  ]
},
```

`ne_enemy_quartermaster` — same shape with: comment (end of an Annex side passage; the lockdown seals the wing around his cage); `tags` `["ranged_style", "human", "boss"]`; stats `hp 30, defense 12, attack 6, dice_count 2, dice_sides 4, armor 1, bleeds 0, bribe 0, drop_chance 100, drop_credits 60, weak_flash 0`; `behavior` `ranged_boss`; attacks `"riot_gun": { "tags": ["projectile", "kinetic", "single_shot", "loud"], hit/miss _0 }`, `"follow_up": { "tags": ["projectile", "kinetic", "semi_auto", "loud"], hit/miss _1 }`; `drops` `ne_drop_lockdown`; `texts.weak` `ne_weak_quartermaster`; weak point `uses` `#keycard`, info key `ne_weak_quartermaster_action`, `weak_hit lost 2`.

`ne_enemy_pourmaster` — same shape with: comment (end of a Foundry side passage; he tipped the pour that filled the corridor); `tags` `["melee_style", "human", "boss"]`; stats `hp 30, defense 13, attack 5, dice_count 1, dice_sides 8, armor 2, bleeds 0, bribe 0, drop_chance 100, drop_credits 60, weak_flash 0`; `behavior` `melee_boss`; attacks `"rod": { "tags": ["blunt", "heavy"], _0 }`, `"slag": { "tags": ["spray"], _1 }`; `drops` `ne_drop_foreman`; `texts.weak` `ne_weak_pourmaster`; weak point `uses` `#pry`, info key `ne_weak_pourmaster_action`, `weak_hit lost 2`.

No `rep_rev` on any of the three (none is the workers' boss), so beating one never costs revolution standing.

**Rationale:** Copy-and-change keeps intents, reads and weak-point plumbing identical to tested bosses. Weak points use the three tool groups no boss uses yet, so a kit packed for the rumoured boss does not also solve the passage's.

**Verification:** V2.

**If this fails:** remove the three definitions.

---

### Step 3: Pools

Do-Projex: Encouraged

**Objective:** Make them reachable.
**Confidence:** High
**Depends on:** Steps 1, 2

**Files:** `ExpeditionFramework/areas.json`

**Changes:**

```jsonc
// Before (each of the three areas, as 2611290001-branch-routes-plan.md leaves it):
"branch_bosses": []

// After:
"branch_bosses": ["ne_enemy_headgate_keeper"]     // ne_sump
"branch_bosses": ["ne_enemy_quartermaster"]       // ne_annex
"branch_bosses": ["ne_enemy_pourmaster"]          // ne_foundry
```

**Rationale:** One per area is the floor the user set ("new bosses"); the pool takes more later without touching the 70/30 split, which is rolled before the pool is read.

**Verification:** V2, V3, V4.

**If this fails:** empty the pools again (passages fall back to the night's boss).

---

### Step 4: Docs and re-measure

**Objective:** Docs true; numbers measured.
**Confidence:** Medium (measured numbers)
**Depends on:** Steps 1–3

**Files:** `docs/side-passages.md`, `docs/extending.md`, `docs/balance.md`, `README.md`

**Changes:**

- `docs/side-passages.md`: section "Who waits at the end" — 70% the area's side-passage boss, 30% the night's own; table of the three (numbers, weak point tool, what it does); note that no card or customer names them and what a boss rumour means on such a night.
- `docs/extending.md`: pools table row `branch_bosses | Enemies | The boss at the end of a side passage (70% of passages); needs the boss keys except _rumor`; patch example line `"add": { "pools.branch_bosses": ["my_mod:my_boss"] }`.
- `docs/balance.md`: re-run at `--runs 4000`; update the side-passage line (rows 57–59) and any baseline number that moved.
- `README.md:106`: "The 23 enemies" → "The 26 enemies".

**Verification:** V5, V6.

**If this fails:** docs only.

---

## Verification Plan

`<ef-root>` = Expedition Framework checkout with `reroute`. `<work-root>` = this plan's worktree. PowerShell. `\|` inside a table cell is a markdown-escaped `|`.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C3 | `python -c "import io,sys;k=[[l.split(',',1)[0] for l in io.open(f'<work-root>/Localization/{n}.csv',encoding='utf-8-sig').read().splitlines() if l.strip() and not l.startswith('#')] for n in('en','jp','zh')];new=[x for x in k[0] if any(b in x for b in('headgate_keeper','quartermaster','pourmaster'))];print(len(new));sys.exit(0 if k[0]==k[1]==k[2] and len(new)==39 else 1)"` | prints `39`, exit 0 | missing / misordered key |
| V2 | C1, C2 | `dotnet run -c Release --no-build --project <ef-root>/tools/EfSim -- lint <work-root>` | exit 0, no problems | bad enemy shape, unknown refs |
| V3 | C4 | `dotnet run -c Release --no-build --project <ef-root>/tools/EfSim -- run <work-root> --runs 2000 --digest --tally \| Set-Content -Encoding utf8 <scratch>/run.txt; $LASTEXITCODE` | `0` (no `FAIL`, no missing text) | dynamic keys (`_intro`, weak texts) missing; runtime errors |
| V4 | C4 (new boss met) | `python -c "import io,sys;L=io.open('<scratch>/run.txt',encoding='utf-8-sig').read().splitlines();i=L.index('tally: mean of run.NAME at run end');n=L[i+1].split()[5:];v=[float(l.split()[-len(n):][n.index('branch_new_boss')]) for l in L[i+2:] if l.split() and l.split()[0] in('runs[57]','runs[58]','runs[59]')];print(v);sys.exit(0 if len(v)==3 and all(0.4<=x<=0.9 for x in v) else 1)"` | three values in 0.4–0.9, exit 0 | pool not read; recast broken in an area |
| V5 | C4 | `python <work-root>/tools/matched.py <work-root>/sim.json <scratch>/run.txt; $LASTEXITCODE` and `python tools/rumour_keys.py` (from `<work-root>`) | `0` and its usual pass output | balance gate; rumour key set disturbed |
| V6 | C5 | `(Select-String -Path <work-root>/docs/side-passages.md,<work-root>/docs/extending.md -Pattern 'branch_bosses\|Pourmaster' -List).Count; Select-String -Path <work-root>/README.md -Pattern 'The 26 enemies' -Quiet` | `2`, `True` | docs left out |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| In-game (by the user): reach each new boss; intro, look, hit/miss/down and weak-point lines read right; weak point works with the tool | C1, C3 | ef-sim proves keys resolve, not that they read well or fit the screen |
| Boss difficulty feels right for a sealed-in fight (rows 57–59 KO vs before) | C1 | tuning judgment |
| jp / zh prose quality | C3 | language judgment |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V2, V3 | lint clean; fights run |
| C2 | V2, V4, V5 (`rumour_keys.py`) | reachable through passages only |
| C3 | V1, V3 | 39 keys, parallel, all resolve |
| C4 | V3, V4, V5 | pass |
| C5 | V6 | pass |

---

## Rollback Plan

1. Abandon the execution branch or revert the squash commit; passages fall back to the night's boss (empty pools).

---

## Notes

### Decisions

- **D1 — Three bosses, one per area.** The floor for "new bosses"; each is a full content set. More go in the pool later.
- **D2 — Never rumoured.** Not in `pools.bosses` → no map card, no customer line, no `_rumor`/`rumour_*` keys, `tools/rumour_keys.py` untouched. Leaving the known route is the point: the street knows the area's boss, not what is past a sealed door.
- **D3 — Reuse the area's existing boss drop table** (`ne_drop_sluice`, `ne_drop_lockdown`, `ne_drop_foreman`). `loot.json` is being edited by another session, and the passage's reward is already the ×1.5 jackpot and a fourth find. Own tables can follow.
- **D4 — Stats at the top of each area's current range, not above.** `cornered` adds +1/+1 on top.
- **D5 — This plan Requires branch-routes, not the reverse.** Bosses landed first would be unreachable: nothing could run their `_intro` and weak-point keys (built at run time, invisible to lint) until the passages existed. Landed second, the pinned sim rows exercise them the moment the pool lines go in, and branch-routes is playable on its own in between (passages end at the night's boss).

### Risks

- Row indices 57–59 assume `sim.json` as branch-routes leaves it; another session is editing `sim.json` → re-check indices in V4 at execution.
- A tougher end boss on 70% of passages may make pinned rows very lethal; that is information for tuning (branch-routes D3), not a gate here.
- Prose and names are first drafts in three languages; the in-game read is the real check.

### Split Decision

`No split — single scope, within size budget` (4 steps). Itself the content half of a split from 2611290001-branch-routes-plan.md.

### Open Questions

- (none)
