# NE HUD gauges: HP ring, alarm siren with five waves, Nerve smoke

> **Status:** Ready
> **Author:** Claude Opus 5.5 (plan-projex subagent)
> **Parent:** 2612031919-hud-gauges-plan.md
> **Source:** Direct request (user, 2026-12-03, via orchestrator): HP as a ring like the reference, alarm as a siren with a meter of up to 5 waves around it, Nerve as a smoke/breath icon with its count, all on the top edge of the inventory panel. EF side: 2612031919-hud-gauges-plan.md § Notes "For the NE consumer".
> **Related Projex:** 2612031919-hud-gauges-plan.md (ExpeditionFramework, parent; must close first) | 2612031827-ne-supplies-icons-patch.md (same NE UI area, recent) | 2611291818-steady-nerve-plan.md (Nerve) | 2611300344-area-lockdown-content-plan.md (cross-repo pattern, verification shape)
> **Worktree:** Yes

---

## Summary

The `night_area` template's `hud` gains three EF gauges, drawn on the ground-and-bag window's top edge in every NE area (Sump, Annex Nine, Foundry, Commissary): an **HP ring** (coral band, dusty-purple lost part growing counter-clockwise from 12, cream inside, dark-plum four-point star with "HP", the number and "/max"), an **alarm meter** (a red siren with five white-drawn wave pairs, one lit per 2 alarm, a half-lit wave for an odd point) and a **Nerve count** (a smoke puff and the number). Sprites are pixel art made by a committed Pillow script. The text HUD drops its Health row and its Alarm and Nerve parts; tooltips carry the exact values. UI only: sims, digests and lint stay identical.

**Scope:** NE only — `ExpeditionFramework/areas.json` (hud), `Localization/*.csv`, `tools/hud_sprites.py` (new), `Textures/Items/ne_gauge_*.png` (8 new), `docs/rules.md`.
**Estimated Changes:** 1 script + 8 PNGs new; 5 files edited.

---

## Objective

### Problem / Gap / Need

HP, alarm and Nerve are text lines in the info window; the user wants the three as graphics on the inventory panel's top edge.

### Decisions (orchestrator's and this plan's; the user may overturn any)

- **N1 Alarm → waves.** Alarm runs 0..10 (`rules.json` `alarm`: `clamp(run.alarm + arg.n, 0, 10)`); the checks it hardens add `run.alarm / 2` (`home_dc`, `sneak_dc`, `bait_dc`). So the meter is `value run.alarm, max 10, segments 5`: one full wave per 2 alarm = +1 to those checks; an odd point half-lights the next wave (EF's meter rule). Alarm 1 → ½ wave; 6 → 3 waves (the Commissary's `run.alarm >= 6` threshold); 10 → 5.
- **N2 HUD drops** the Health row and the `ne_status_alarm` and `ne_status_nerve` parts; the `ne_status_deeper` part stays where it is. The three old keys leave the CSVs (only `areas.json` uses them).
- **N3 Tooltips.** HP tip keeps the old good/heading/bad tone cases (above 60%, above 50%, else), so the colour warning survives as the tooltip's colour; alarm and Nerve tips state the rule in one line.
- **N4 Pixel art** (the game is pixel art): ring 48 px (96 screen px at 1080p), band 6; star 32 px; siren and smoke 16 px; waves on a 48 × 28 canvas. Palette from the game's machinery UI and the references: coral #cc4849, dusty purple #6e5a73, dark plum #201e24 / #292334, cream #d5d2b8, text #e8e4d0.
- **N5 Sprites by script.** `tools/hud_sprites.py` (Pillow, no anti-aliasing, deterministic) writes them; the PNGs are committed too (the build copies `Textures/Items/*.png`).
- **N6 Order** left to right: HP, alarm, Nerve.

### Success Criteria

- [ ] C1 `night_area.hud.gauges` holds the three gauges of Step 2 in order; the text HUD no longer has Health, Alarm or Nerve; deeper finds still shows.
- [ ] C2 8 sprites exist with the sizes of Step 1, regenerate byte-identical, and pass the shape checks of V5.
- [ ] C3 Localization: 4 new keys in en/ja/zh at the same line numbers; 3 old keys gone; key sets equal across the three.
- [ ] C4 Sims: digest/tally output, lint output and the ButcherHunt digest identical to the baselines.
- [ ] C5 In game (J1): the three gauges on the bag window's top edge in all four areas, values live, tooltips right, text HUD trimmed.
- [ ] C6 `docs/rules.md` says where HP, alarm and Nerve show and what a wave means.

### Out of Scope

- EF code (parent plan) | other HUD rows (round, tight, statuses, guns, kit) | animation or blinking at high alarm | ButcherHunt's own HUD | Workshop text and screenshots.

---

## Context

### Current State

- `ExpeditionFramework/areas.json` `templates.night_area.hud` (extended by `ne_sump`, `ne_annex`, `ne_foundry`, `ne_commissary`; ButcherHunt extends `night_base`, which has no `hud`): `rows[0]` = Health (three tone cases over `ne_status_health` with a `bar`); `rows[1]` = `ne_status_alarm` (bar over 10), `ne_status_nerve`, `ne_status_deeper` (with its `when`).
- Player HP `max(10, 30 - game.wounds * 2)` (`night_base.player.hp`): max 10..30.
- Nerve: `run.nerve`, 1 a night, +1 from a smoke (`kit.json`), spent by *Steel yourself* (`ne_action_steady`).
- `Localization/{en,ja,zh}.csv`: `ne_status_health` line 8, `ne_status_alarm` line 496, `ne_status_nerve` line 1362 in all three (LF; en 1467 lines, ja/zh 1468).
- `NightExpeditions.csproj` copies `Textures\Items\*.png` to the install's `Textures\Items` (game: point-filtered, keyed by file name; EF: `night_expeditions:NAME`).
- Python 3.11 with Pillow 10.4 on this machine.

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `tools/hud_sprites.py` (new) | sprite generator | draws the 8 PNGs |
| `Textures/Items/ne_gauge_*.png` (new ×8) | sprites | star, siren, smoke, wave_1..5 |
| `ExpeditionFramework/areas.json` | `night_area.hud` | `gauges` added; Health row and two parts removed |
| `Localization/en.csv`, `ja.csv`, `zh.csv` | texts | 4 keys in, 3 out |
| `docs/rules.md` | player rules | where the three show; a wave = 2 alarm |

### Dependencies

- **Requires:** 2612031919-hud-gauges-plan.md closed on EF `main` (`hud.gauges` loads; ef-sim calls `Gauges()`).
- **Blocks:** nothing.

### Constraints

- JSON comments stay (the pack is JSONC): no projex labels, no line numbers, rejected alternatives named where a choice is made (N1 floor-with-half vs ceil; N2 keeping text duplicates).
- LF endings everywhere touched. Edit by exact-match replacement; check sizes before/after. Never rewrite a whole file from a read that may be a stub.
- Do not install into the game's Mods folder or upload; the user does.

### Assumptions

- A1 EF's key names and messages are as in the parent plan's Step 1; if the merged EF differs, follow EF `docs/areas.md` § Gauges and log the difference.
- A2 HUD text is not part of the digest or of any `sim.json` expect (so dropping rows keeps outputs identical); V1 settles it.
- A3 The locale font draws 体力/生命 legibly at 6 px in the ring; else Open Question 2's fallback.

### Impact Analysis

- **Direct:** files above.
- **Adjacent:** ButcherHunt (`--with` NE) — no `hud` inherited; V3.
- **Downstream:** none.

---

## Implementation

### Overview

Baselines, sprites, the HUD edit, texts, docs, full suite.

### Step 0: Preconditions and baselines

**Objective:** EF with gauges; base outputs.
**Confidence:** High
**Depends on:** None
Do-Projex: Encouraged

1. `git -C <EF> log --oneline -5 main` shows the hud-gauges squash (`Projex: 2612031919-hud-gauges-plan.md`); read EF `docs/areas.md` § Gauges; log key names (A1).
2. Build ef-sim from EF `main` (a `git archive` export to `<S>/ef` is fine): `dotnet build -c Release <S>/ef/tools/EfSim`; `$sim` = its `ef-sim.dll`.
3. NE worktree from latest `master` (`projex-worktree`); `<W>` = its path; log head SHA.
4. Before any edit, from `<W>`:
   - `dotnet $sim run <W> --runs 4000 --digest --tally | Set-Content -Encoding utf8 <S>/base-run.txt`
   - `dotnet $sim lint <W> --strict | Set-Content -Encoding utf8 <S>/base-lint.txt`
   - `dotnet $sim run <BH> --with <W> --digest | Set-Content -Encoding utf8 <S>/base-bh.txt`

**Verification:** base-run and base-bh contain `all checks passed`; base-lint last line `0 error(s), K warning(s)` (log K).
**If this fails:** EF not closed or ef-sim broken → stop: **Blocked**.

---

### Step 1: Sprites

**Objective:** the 8 pixel-art PNGs and their generator.
**Confidence:** Medium (looks need J1)
**Depends on:** Step 0
Do-Projex: Encouraged

**Files:** `tools/hud_sprites.py` (new), `Textures/Items/ne_gauge_*.png` (new)

Script: `python -I tools/hud_sprites.py` from `<W>` writes into `Textures/Items/`; `PIL.Image.new("RGBA", …, (0,0,0,0))`, `ImageDraw` primitives only (no anti-aliasing, no resampling), `save(path, "PNG", optimize=False)`; constants for every colour and size at the top; a docstring naming what each sprite is and that EF tints the waves.

| File | Size | Drawing |
|---|---|---|
| `ne_gauge_star.png` | 32×32 | four-point star, concave sides: polygon with outer points at the four edge midpoints (top, right, bottom, left, touching the ring's inner rim) and inner points at radius 5 on the diagonals; fill #292334 |
| `ne_gauge_siren.png` | 16×16 | base rows 13–15, x 1–14, #201e24; dome rows 3–12, a half-ellipse 10 px wide centred, #cc4849 with a 1 px #201e24 outline and a 2 px #e0806c highlight top-left; "!" in #e8e4d0: x 7–8, rows 5–9 bar, rows 11 dot |
| `ne_gauge_smoke.png` | 16×16 | a breath/smoke puff: three overlapping discs (r 3–4) rising to the upper right plus a 1 px wisp, #c4c4b0 with #8e96a3 lower shade, 1 px #201e24 outline |
| `ne_gauge_wave_<k>.png`, k 1..5 | 48×28 | only wave k: two arcs, white #ffffff, 2 px thick, inner radius `8 + 3k` (11, 14, 17, 20, 23) about the centre (24, 14), spanning ±30° about the horizontal — ")" on the right, "(" on the left; transparent elsewhere |

The siren sits centred on the waves' canvas (EF centres icon and segments), x 16–31, so wave 1's inner edge clears it by 3 px.

**Verification:** V5, V6.
**If this fails:** fix the script; sizes are what EF and the ring need (ring 48 band 6 → inside diameter 32).

---

### Step 2: HUD gauges in `night_area`

**Objective:** the three gauges; the text HUD trimmed.
**Confidence:** High
**Depends on:** Step 1

**Files:** `ExpeditionFramework/areas.json`

```jsonc
// Before (templates.night_area.hud, after "title"):
        "rows": [
          { "parts": [
            { "cases": [
              { "when": "player.hp * 10 > player.max_hp * 6", "text": "ne_status_health", … "tone": "good" },
              { "when": "player.hp * 2 > player.max_hp", "text": "ne_status_health", … "tone": "heading" },
              { "text": "ne_status_health", … "tone": "bad" }
            ] }
          ] },
          { "parts": [
            { "text": "ne_status_alarm", "args": [ { "bar": ["run.alarm", 10] }, "run.alarm", 10 ] },
            // Always shown, 0 included: a resource the player cannot see is not a decision (Steel yourself, kit.json).
            { "text": "ne_status_nerve", "args": ["run.nerve"] },
            // Shown only where a find can go deeper: …
            { "when": "val.deeper > 0 && …", "text": "ne_status_deeper", … }
          ] },

// After:
        // HP, alarm and Nerve are drawn on the bag window's top edge, left to right; the text rows no longer repeat
        // them (two readouts of one number drift apart in wording, and the info window is short).
        "gauges": [
          { "ring": { "value": "player.hp", "max": "player.max_hp" }, "label": "ne_gauge_hp", "icon": "ne_gauge_star",
            "size": 48, "band": 6,
            "colors": { "fill": "#cc4849", "lost": "#6e5a73", "edge": "#201e24", "inside": "#d5d2b8", "text": "#e8e4d0" },
            // The tip keeps the old Health line's colours: green above 60%, amber above half, red below.
            "tip": { "cases": [
              { "when": "player.hp * 10 > player.max_hp * 6", "text": "ne_gauge_hp_tip", "args": ["player.hp", "player.max_hp"], "tone": "good" },
              { "when": "player.hp * 2 > player.max_hp", "text": "ne_gauge_hp_tip", "args": ["player.hp", "player.max_hp"], "tone": "heading" },
              { "text": "ne_gauge_hp_tip", "args": ["player.hp", "player.max_hp"], "tone": "bad" }
            ] } },
          // One wave per 2 alarm, as the checks add alarm / 2; an odd point half-lights the next wave, so a single
          // point still shows (rounding up instead would show alarm 1 and 2 alike).
          { "meter": { "value": "run.alarm", "max": 10, "segments": 5 }, "icon": "ne_gauge_siren", "segment": "ne_gauge_wave_{n}",
            "colors": { "on": "#cc4849", "half": "#cc484980", "off": "#201e2480" },
            "tip": { "text": "ne_gauge_alarm_tip", "args": ["run.alarm"] } },
          // Always shown, 0 included: a resource the player cannot see is not a decision (Steel yourself, kit.json).
          { "count": "run.nerve", "icon": "ne_gauge_smoke", "tip": { "text": "ne_gauge_nerve_tip", "args": ["run.nerve"] } }
        ],
        "rows": [
          { "parts": [
            // Shown only where a find can go deeper: … (comment and part unchanged)
            { "when": "val.deeper > 0 && …", "text": "ne_status_deeper", … }
          ] },
```

(`…` = unchanged text; replace by exact match of the real lines.)

**Verification:** V1, V2, V4.
**If this fails:** revert `areas.json`.

---

### Step 3: Texts

**Objective:** labels and tips in three languages; old keys out.
**Confidence:** Medium (wording)
**Depends on:** Step 2
Do-Projex: Encouraged

**Files:** `Localization/en.csv`, `ja.csv`, `zh.csv`

In each file: replace line 8 (`ne_status_health,…`) with the four lines below in this order; delete the `ne_status_alarm` and `ne_status_nerve` lines. Key order and line numbers stay equal across the three.

| Key | en | ja | zh |
|---|---|---|---|
| `ne_gauge_hp` | HP | 体力 | 生命 |
| `ne_gauge_hp_tip` | Health {0}/{1} | 体力 {0}/{1} | 生命 {0}/{1} |
| `ne_gauge_alarm_tip` | Alarm {0} of 10. Groups are likelier to jump you, and every 2 points make sneaking, bait and the way home 1 harder. | 警戒 {0}/10。相手に先手を取られやすくなり、2ごとに潜入・誘い出し・帰り道の判定が1ずつ厳しくなる。 | 警戒 {0}/10。更容易被抢先袭击，每2点让潜行、诱饵和回家的检定难1点。 |
| `ne_gauge_nerve_tip` | Nerve {0}. Steel yourself spends 1: your next get-away, entry or search roll takes the better of two dice. | 胆力 {0}。「呼吸を整える」で1使い、次の逃走・侵入・捜索の判定はダイス2つの良い方。 | 胆气 {0}。「定一定神」花1点：下一次脱身、进入或搜索的检定取两颗骰子中较好的一颗。 |

Before writing, check each claim against `docs/rules.md` (Nerve section; Heading home; Sneak) and `rules.json` (`home_dc`, `sneak_dc`, `bait_dc`; `meet_fight`: `15 + run.alarm * 2` percent to be jumped) and the action names against `ne_action_steady` in each file; a value containing a comma is quoted as the CSVs already quote (check how; zh uses full-width punctuation, so no ASCII comma above).

**Verification:** V7, V8.
**If this fails:** revert the three CSVs.

---

### Step 4: Docs

**Objective:** players know where the three show and what a wave is.
**Confidence:** High
**Depends on:** Step 3
Do-Projex: Encouraged

**Files:** `docs/rules.md` (and any hit of the grep below)

- `docs/rules.md` Nerve section: "You start each night with **1 Nerve**, shown beside the alarm." → "…, shown as the smoke above your bag, beside the alarm's siren."
- Where `docs/rules.md` first explains the alarm: one sentence — "Above your bag, the siren's waves show the alarm: each full wave is 2 points (+1 to sneak, bait and heading-home checks), a dim one an odd point; your health is the ring beside it."
- `git -C <W> grep -n -i -e "beside the alarm" -e "health line" -e "alarm line" -e "status line" -- README.md docs`: fix any line that says HP/alarm/Nerve are text in the info window; leave the rest.

**Verification:** V9.
**If this fails:** revert docs.

---

### Step 5: Full suite

Run V1–V10; log outputs. Commit per execute-projex.

---

## Verification Plan

`$sim` = ef-sim from EF `main` with gauges; `<W>` = NE worktree; `<S>` = scratch; `<BH>` = ButcherHunt checkout; `<G>` = game root; `<ZF>` = ZohFramework checkout. PowerShell; outputs with `Set-Content -Encoding utf8`.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C4 | `dotnet $sim run <W> --runs 4000 --digest --tally \| Set-Content -Encoding utf8 <S>/run.txt`; `cmp <S>/base-run.txt <S>/run.txt` | identical; contains `all checks passed` | a gauge expression rolling or breaking a run; HUD text in an expect (A2) |
| V2 | C1 C4 | `dotnet $sim lint <W> --strict` → `<S>/lint.txt`; `cmp` vs `base-lint.txt` | identical (`0 error(s), K warning(s)`) | bad gauge keys, colours, segments; unknown key on an old ef-sim |
| V3 | C4 | `dotnet $sim run <BH> --with <W> --digest` → `<S>/bh.txt`; `cmp` vs `base-bh.txt` | identical | NE change reaching ButcherHunt |
| V4 | C1 | `git -C <W> grep -c -e '"ring": { "value": "player.hp", "max": "player.max_hp" }' -e '"meter": { "value": "run.alarm", "max": 10, "segments": 5 }' -e '"count": "run.nerve"' -- ExpeditionFramework/areas.json`; `git -C <W> grep -c -e ne_status_health -e ne_status_alarm -e ne_status_nerve -- ExpeditionFramework Localization docs README.md`; `git -C <W> grep -c '"text": "ne_status_deeper"' -- ExpeditionFramework/areas.json` | 3; no match (exit 1); 1 | gauge missing; old text left; deeper lost |
| V5 | C2 | `python -I <S>/check_sprites.py <W>/Textures/Items` (scratch script: Pillow opens each; asserts mode RGBA and sizes star 32², siren 16², smoke 16², waves 48×28; each wave's opaque pixels all at distance `[8+3k, 8+3k+2]` ±1 from (24, 14) and \|angle from horizontal\| ≤ 31°; waves pairwise disjoint; star touches all four edges; prints `sprites ok`) | `sprites ok`, exit 0 | wrong sizes, overlapping waves, star not reaching the rim |
| V6 | C2 | `python -I tools/hud_sprites.py` (in `<W>`, after commit); `git -C <W> status --porcelain -- Textures/Items` | no output | script and PNGs out of step; non-deterministic output |
| V7 | C3 | python over the three CSVs: key column sets equal; `ne_gauge_hp`, `ne_gauge_hp_tip`, `ne_gauge_alarm_tip`, `ne_gauge_nerve_tip` once each, same line numbers in all three; the three old keys absent; no value starts/ends with a space; `{0}` present in the three tips, `{1}` only in `ne_gauge_hp_tip` | all true | parity, placeholders |
| V8 | C3 | `python tools/rumour_keys.py`; `python tools/zoh_members.py <ZF>` | exit 0 both | key tooling broken by the CSV edit |
| V9 | C6 | `git -C <W> grep -c -i -e "siren" -e "ring" -- docs/rules.md` | ≥ 2 | docs missing |
| V10 | C2 C5 | `dotnet build NightExpeditions.csproj -c Release -p:GameManaged=<G>/Probably Stolen_Data/Managed/ -p:ZohApi=<G>/Mods/ZohFramework/ZohFramework.Api.dll -p:ZohApi2=<G>/Mods/ZohFramework/ZohFramework.Api2.dll -p:InstallDir=<S>/ne-install/`; `(Get-ChildItem <S>/ne-install/Textures/Items/ne_gauge_*.png).Count`; ZF ScanCheck on `<S>/ne-install` | exit 0; `8`; `HARD FLAGS: 0`, `PENDING: 0`, `CAPABILITIES: none` | sprites not shipped; build break |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 In game (user installs EF + NE builds): each of Sump, Annex, Foundry (and a Commissary job if booked): ring with star, "HP", the number and "/max" on the bag window's top edge, siren with five dim waves, smoke with "1"; a hit takes a slice counter-clockwise from 12; a loud action → waves light (1 alarm = half, 2 = one); *Steel yourself* → "0", smoke dimmed; a smoke → "2"; tooltips read right (HP tip coloured by health); text HUD shows no Health/Alarm/Nerve but still deeper finds, statuses, guns; ja and zh labels legible | C1 C5 | needs the running game and eyes |
| J2 Language: en terse; ja plain form, terms 体力/警戒/胆力 and 「呼吸を整える」; zh 生命/警戒/胆气 and 「定一定神」, natural | C3 | language quality |
| J3 Pixel art reads at 1080p and 1440p (star centred, "!" legible, waves distinct) | C2 C5 | taste |
| J4 JSON comments name the rejected alternative (rounding up; keeping text duplicates), no projex labels | Constraints | wording |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V2, V4, J1 | pass |
| C2 | V5, V6, V10, J3 | pass |
| C3 | V7, V8, J2 | pass |
| C4 | V1, V2, V3 | identical |
| C5 | J1 | pass |
| C6 | V9 | ≥ 2 |

---

## Rollback Plan

1. Abandon the ephemeral branch (`projex-abandon` with `--worktree`).
2. Nothing installed or uploaded.

---

## Notes

### Risks

- The 6 px locale font in the ring may render CJK blurry (A3): Open Question 2.
- If EF lands with different key names (A1), Step 2's JSON follows EF's docs; the plan's checks adapt by name.
- Wave colours over bright stage art may be faint in their `off` state: by design dim; J3.

### Split decision

No split — single scope (NE), within size budget; EF is the separate parent plan (cross-repo split required).

### Open Questions (defaults applied; the user may overturn)

1. **Art style** — default: low-res pixel art in the game's machinery palette (N4), a cream inside and a dark-plum star as in the reference, coral fill, dusty-purple lost part. Alternative: a hand-drawn set later (`art-reference/ARTIST-BRIEF.md` route), same file names.
2. **Ring text in ja/zh** — default: 体力 / 生命 at 6 px; fallback: show no label in ja/zh (the star and the number are enough) if J1 finds it illegible.
3. **Sizes** — default ring 48, icons 16, waves 48×28. Alternative: ring 40 (smaller star, tighter text).
4. **What the text HUD drops** — default: Health, Alarm, Nerve (N2). Alternative: keep the Health line for its colour while the ring settles in.
5. **Alarm mapping** — default: 2 alarm per wave, half wave for an odd point (N1). Alternative: `ceil(alarm / 2)` waves, no half state.
