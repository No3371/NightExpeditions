# Area lockdown content: the Precinct's inquiry, the blackout, the cordon card

> **Status:** Complete
> **Completed:** 2026-11-30
> **Walkthrough:** 2611300344-area-lockdown-content-walkthrough.md
> **Log:** 2611300344-area-lockdown-content-log.md
> **Author:** Claude Opus 5.5 (plan-projex subagent)
> **Parent:** 2611300313-area-lockdowns-plan.md
> **Source:** Orchestrator Track B (NE as first consumer of EF area lockdowns); EF plan's § Notes "For the NE consumer"; ground truth in ExpeditionFramework 2611300245-area-lockdown-ground-truth-explore.md, re-verified below
> **Related Projex:** 2611300313-area-lockdowns-plan.md (ExpeditionFramework, parent; must close first) | 2611300245-area-lockdown-ground-truth-explore.md (ExpeditionFramework) | 2611300248-night-desk-news-links-imagine.md (direction 3, drivers and reporters) | 2611300305-trade-tools-keys-plan.md, 2611300304-trade-eye-first-three-plan.md, 2611300304-trade-eye-other-six-plan.md, 2611300304-trade-deal-plan.md (same files; serialized, see § Overlaps) | 2611300230-patrol-areas (landed bf11eac)
> **Worktree:** Yes
> **Reviewed:** 2026-11-30 — 2611300350-area-lockdown-content-plan-review.md — Verdict: Revise (two verification must-fixes; design weight to the user before execute)

---

## Summary

Killing the Precinct's people in Annex Nine (an enforcer or the sergeant; wrecked machines don't count) starts a **Precinct inquiry**: the Annex is shut for 2 days after tonight (1 at security 50+, 3 at -50 or less), its map card greyed with the reason and the days left. The same for a Commissary guard killed on the job (the stores). A station-wide blackout seals the Annex's blast doors while it runs. While the Annex inquiry runs, the Sump and the Foundry may show a told **cordon card**: the cart-runners who sold in the Annex are working there tonight (a peddler on the way). Text in en/ja/zh; rumour lines for the card.

**Scope:** NE data, text, sim rows, `tools/matched.py`, docs. No EF, ZF-story or C# change.
**Estimated Changes:** 12 files: `ExpeditionFramework/{enemies,combat,events,areas,kit}.json`, `Localization/{en,ja,zh}.csv`, `sim.json`, `tools/matched.py`, `docs/lockdowns.md` (new) + 8 docs edits (`README.md`, `docs/README.md`, `reputation.md`, `commissary.md`, `non-lethal.md`, `extending.md`, `testing.md`, `balance.md`).

**Lockdown rules as shipped:**

| Rule | Value |
|---|---|
| Tag `security` (who is security) | `ne_enemy_enforcer`, `ne_enemy_sergeant`, `ne_enemy_riot_frame`, `ne_enemy_lockdown`, `ne_enemy_commissary_guard` (content and rumours may read it) |
| Who counts for an inquiry | Tagged **people** only: the enforcer, the sergeant, the Commissary guard. The riot frame and the Lockdown Unit are security but wrecking them opens nothing |
| What counts | A lethal death: killed outright, or finished after surrendering or being subdued. A person (boss) dropped by a soft hit does not count |
| Where it shuts | The area it happened in, only Annex Nine and the Commissary. Foundry enforcer deaths start nothing |
| How long | `val.lockdown_days`: 2; security ≥ 50 → 1; ≤ -50 → 3 (read at run end, after tonight's settle). EF: shut the rest of tonight + N days; again keeps the later end |
| News | Annex reason `blackout`, `when: news(stationWideBlackout)` (live: shut on each day it runs, card "today only") |
| Told | Night log line when an inquiry starts; cordon card (Sump, Foundry) while the Annex inquiry runs, 50%, not on days the black-market card applies |

**Sim/digest impact:** ef-sim tables (cleared/KO/extracted) byte-identical for every existing row and the matched gate unchanged (lock writes are at run end, draw no dice, and no existing row reads a lock in play). Digests: identical for every Sump and Foundry row and for ButcherHunt `--with NE`; **move on Annex and Commissary rows whose nights kill security** (memory dump gains `lockdown.ne_annex` / `lockdown.ne_commissary`, night log gains one line). Proved by a scratch copy without the two `run_end` blocks: all existing digests identical to base (V4).

---

## Objective

### Problem / Gap / Need

The brief's Track B wants NE to be the lockdown's first consumer: "killing security in the Annex locks it for a few days; one news-driven lockdown; text en/ja/zh; rumour lines checked with `rumour_keys.py`", sane with security standing, the Commissary job, the night insert and map cards. NE has no security tag and no security-kill count (ground-truth explore § NE security enemies, § kill tracking); EF supplies only the effect, the area field and the read.

### Decisions (orchestrator calls and this plan's; the user may overturn any)

| # | Decision | Source / reason |
|---|---|---|
| N1 | Tag `security` on the brief's candidate list: Annex enforcers (the enforcer and the "Enforcer sergeant"), the riot frame, the Lockdown Unit, Commissary guards. Not drones, the drone swarm, the Riot Captain, Kade, looters | Orchestrator brief's candidate list (under "ground truth to find"), not the human's: the human's request says only "security killed". Lore conflict per explore finding 4 (rogue/abandoned units). Sergeant read as an Annex enforcer by name (`ne_enemy_sergeant` = "Enforcer sergeant"). User to confirm; either can be dropped with one edit |
| N2 | The inquiry counts **lethal deaths of tagged people only** (enforcer, sergeant, Commissary guard). Wrecking the riot frame or the Lockdown Unit opens nothing; they keep the tag | Orchestrator decision after review (supersedes the brief default "destroyed machines count"): with machines counting, the inquiry fired on a third of Annex clears whatever the style (the Lockdown Unit is 1 of 3 bosses), non-lethal play included, so it read as a cooldown, not a consequence. User may overturn; alternatives: machines count too; a 1-day base; two or more deaths; loud nights only (`run.ledger_noise >= 12`). A soft-downed boss still counts in `run.kills` (explore § quirks); the new counter excludes it. Existing counts unchanged |
| N3 | Lore: **Precinct inquiry**. Annex Nine is still Precinct ground on paper ("Precinct brass" already likes its old mess swept, `ne_rep_up_security`); its deserters dead are its paperwork, its scrap isn't. The Commissary guards answer to the precinct (areas.json comment) | Orchestrator left wording to NE; "whoever still answers for that ground" = the Precinct |
| N4 | Shut where it happened, only on Precinct ground: Annex and Commissary. A Foundry enforcer death (upper-level turf) starts nothing | Brief "killing security in the Annex locks it"; explore open question 2 |
| N5 | 2 days; 1 at security ≥ 50, 3 at ≤ -50. Not scaled by the number of deaths (EF keeps the later end, so a second death the same night changes nothing) | Brief "a few days", "(2 days)", "low rep → longer"; NE's ±50 standing thresholds |
| N6 | News trigger `stationWideBlackout`, Annex only, live (`when`) | Fires unmodded (decompile: `normalEventBlueprints` weight 4, `NORMALE`, 2 d, `all.cs:135778`, `:134294`); lore: the annex seals itself when the power goes. Rejected: `sec_martial_law` / `sec_increase_patrols` (dormant unmodded, explore § news), `crackdown` (already shuts every night), NE's own story (circular), the Sump (starter area; imagine Q6) |
| N7 | Cordon card: told slot `word_cordon` in `night_area`, **borrowing pool `word_black`** (a peddler); `when` Annex inquiry runs and black market < 50 | "A closure names where the people went" (imagine direction 3). Rejected: its own `word_cordon` pool (every area extending `night_area` would fail to load until it adds one, docs/extending.md "Every intel pool"); a warning-only card (spends a scarce card on what the shut card already says); a patrol sweetener (Sump/Foundry patrols are crews and hired guns, not Precinct). Excluding the black-market day keeps ≤ 2 city cards per area and one peddler |
| N8 | Night log line when an inquiry starts | The cause→effect anchor (imagine § "The paper lies") |
| N9 | Commissary inquiry shuts the stores; a booking inside it lapses, its card greyed with the reason (EF D14). The ZF story can't read the lock and still offers | Collision is rare: the next offer comes on day D+1 at the earliest and books D+2..D+4; only D+2 falls in a 2-day lock. Alternative for the user: guards count but shut nothing |
| N10 | No paper story, no rep cost per death, no in-run read of the lock in the shut area itself | Out of scope (imagine N2 is its own plan); sweeteners read the lock, never the area (imagine § gate risk) |

**Frequency (probe on today's master, scratch copy with tags + the people-only counter, 2000 fresh nights per row; re-probed for N2):** Annex nights that start an inquiry: handmade careful 9.3%, smg-5med careful 26.9%, smg-5med greedy 27.4%, pack_baton careful 0% (non-lethal play starts none), random 0.7%. Commissary smg-5med 45–46% (unchanged: the guard is a person). Foundry (no lock) 0–13%. For comparison, with machines counting (superseded): 33% / 56% / 58% / 14% / 3.7%. With the lock emulated (D5, max) on 300-night `days`+`carry` rows, smg-5med careful: locked 85 (security from 80), 137 (from 0), 167 (from -80) of 300 (was 174 / 224 / 265); handmade careful 48 / 52 / 73; smg-5med greedy 109 / 146 / 156. Security drifts down over the row (80 → 35, 0 → -50, -80 → -126; loud nights). In play, an armed careful player who takes the Annex whenever it is open gets it about 2 days in 3 (1/(1 + 0.27 × 2)); a handmade player about 5 in 6. See Open Questions.

### Success Criteria

- [ ] C1 Five enemies carry `security`; `run.kills_security` (lethal deaths of tagged people) is added at the three kill sites as N2; `run.kills` / `run.kills_human` lines unchanged
- [ ] C2 `ne_annex` declares `investigation` and `blackout`, `ne_commissary` `investigation`; each `run_end` shuts its own area for `val.lockdown_days` when `run.kills_security > 0`, sets `run.inquiry`, writes the night log line
- [ ] C3 `word_cordon` slot in `night_area` (told, pool `word_black`, `when` as N7); the night kit schedules from `word_black` when it shows
- [ ] C4 Text: 10 keys + 1 section header + 3 rumour lines in en/ja/zh at the same line numbers; no placeholders, no wrapping quotes, no leading/trailing spaces
- [ ] C5 Gate: existing ef-sim table rows byte-identical; matched gate PASS; Sump/Foundry digests identical; ButcherHunt digests identical; all existing digests identical in the no-lock copy
- [ ] C6 New rows pass at `--runs 4000` and at their own counts: inquiry length by standing, blackout every night, Commissary booked night shut, cordon card shown / withheld; tally `inquiry` is 0.00 on every Sump and Foundry row
- [ ] C7 Lint: 0 errors, warnings identical to base; `rumour_keys.py`, `zoh_members.py` exit 0; NE builds (plain, `SelfTests`) and ZF ScanCheck clean
- [ ] C8 Docs: `docs/lockdowns.md`, indexes, reputation, commissary, non-lethal, extending, testing, balance, README install line

### Out of Scope

- EF changes (the lockdown mechanism, a ZF read of locks, the news `notice` field); ZF story changes (the thief skipping a shut day)
- A paper story for an inquiry (imagine N2/N3 reporting), customer lines keyed on news, a rep cost per death
- `sec_martial_law` as a second news reason (dormant unmodded; one `when` line later if wanted)
- Drones, the drone swarm and the Riot Captain as security (not on the brief's list)
- Wrecked security machines opening an inquiry (N2; one expression to restore)
- Changing soft-downed bosses counting as `run.kills` (explore open question; unchanged)

---

## Context

### Current State

- **Kill sites** (re-read 2026-11-30): `combat.json` kit `fighting` `defeated` — soft hit on a human non-boss non-rival → list `subdued`; else `run.kills += 1`, `run.kills_human += self.#human && !self.#rival`, line, `drop` (`combat.json:443-457`). `events.json` `surrender.finish` (`:317-321`) and `subdued.finish_off` (`:361-365`): `for_each` over the list, each as `target` (EF docs/effects.md), +1 kill and kill_human each.
- **Tags:** `ne_enemy_enforcer` `[melee_style, human, enforcer]`; `ne_enemy_sergeant` `[melee_style, human, boss]` (same as `ne_enemy_riot_captain`); `ne_enemy_riot_frame` `[melee_style]`; `ne_enemy_lockdown` `[ranged_style, boss]`; `ne_enemy_commissary_guard` `["melee_style", "human"]` (one line). No `security` tag anywhere in NE or ButcherHunt.
- **Hook order** (EF `ExpeditionRun.Emit`): kits' hooks, then the area's, then room/fight/subject. An area `run_end` runs after `kit.json`'s settle. `ne_annex` has no `on`; `ne_commissary` has `run_start`/`run_end` (`areas.json:323-336`).
- **Intel:** `RollDay` skips a slot whose `when` fails before any dice (EF `ExpeditionRun.cs:1628`); the loader only checks the slot's pool exists (`PackLoader.cs:2020`), so two slots may share a pool. City cards: `word_security` (Annex), `word_black` (all three, `["peddler"]`), `word_lower` (Sump); comment "at most two city cards apply in any area". `kit.json:291` schedules `word_black` at a random depth.
- **Values in any file:** `events.json` has its own top-level `values`; `areas.json` can too.
- **Sim:** 82 rows (`runs[0..81]`); `--runs 4000` is NE's gate run (docs/testing.md), so new expects must hold at 4000 and at their own counts. Annex `intel` rows (2009, 2010) have no `carry`, so a lock written at run end never reaches the next night; the Annex `days`+`carry` row (2013) has no `intel` and no `expect.locked`, so EF never evaluates its lock. `matched.py` requires every Annex row in `PAIRS` or `EXCLUDED`.
- **Lint now:** `0 error(s), 30 warning(s)` (26 quoted en values, 4 ja/zh placeholder notes). Unquoted commas are fine in values; wrapping a value in quotes adds a warning.
- **Probe:** scratch copy with tags + counter (no lock): lint 0/30, ef-sim loads and plays; counts above.

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/enemies.json` | Enemies | `security` tag on 5 enemies; guard comment |
| `ExpeditionFramework/combat.json` | Kit `defeated` | `run.kills_security` add + comment |
| `ExpeditionFramework/events.json` | `surrender`, `subdued` | `run.kills_security` add in both finish loops |
| `ExpeditionFramework/areas.json` | Areas, template | `values.lockdown_days`; `lockdowns` + `run_end` on `ne_annex`, `ne_commissary`; `word_cordon` slot; comments |
| `ExpeditionFramework/kit.json` | Night kit `run_start` | schedule `word_black` when `word_cordon` shows; comment |
| `Localization/{en,ja,zh}.csv` | Text | 1 header + 10 keys (new section), 3 rumour lines |
| `sim.json` | Sim | 9 rows appended, tally `inquiry` |
| `tools/matched.py` | Gate | 4 new Annex rows in `EXCLUDED` |
| `docs/lockdowns.md` (new) + 8 docs | Docs | Step 5 |

### Dependencies

- **Requires:** EF `2611300313-area-lockdowns-plan.md` closed on EF `main` (after `2611300256-game-start-reads-plan.md`); ef-sim built from that `main`. NE `master` with the patrol change (bf11eac, landed). Rebase on the latest `master` before close (keep other plans' work).
- **Blocks:** nothing. A later N2/N3 news plan can read `lockdown(ne_annex, investigation)`.
- **Serialized with** T1–T3 NE plans (shared files): may run before, between or after them; anchors below avoid their lines (§ Overlaps).

### Constraints

- No reflection, no C#; data, text, tools, docs only.
- Source hygiene in JSON comments (SKILL.md § Source Hygiene): no projex ids, labels (N1, C2, V3, D5…) or line numbers; non-obvious choices name the rejected alternative.
- Text: native en/ja/zh in NE's terse voice; "people, not monsters"; no ASCII comma-wrapping quotes, no leading/trailing spaces; identical key order and line numbers in the three CSVs.
- Worktree builds: absolute `-p:GameManaged`, `-p:ZohApi`, `-p:ZohApi2`, scratch `-p:InstallDir`. No install into the game, no launch, push or publish.
- Commits via `stage-n-commit` with explicit paths, `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`, trailer `Projex: 2611300344-area-lockdown-content-plan.md`.
- `<S>` = the execution's own scratch subfolder; never shared names.

### Assumptions

- A1 EF closed with the parent plan's shape: area `lockdowns: { ID: { title, description, when? } }`; effect `{ "lockdown": { "reason", "days"[, "area"] } }` (no `area` → the run's area); read `lockdown(AREA[, REASON])` accepting `PACK:AREA`; sim row `lockdowns` and `expect.locked`; a locked night rolls no intel; ef-sim plays locked nights. **Verify first** (Step 0) against EF `docs/areas.md` § Lockdowns, `docs/testing.md`; on any rename adapt mechanically and log a deviation.
- A2 The template slot's `lockdown(night_expeditions:ne_annex, investigation)` compiles in each area extending `night_area` (EF qualifies a bare name to the extending area's pack, hence the prefix). V6 (lint) proves it.
- A3 Sim rep: `game.rep.security` at run end reads the standing after the kit's settle (ef-sim bridge). Only lengths depend on it; V10 checks the ordering.
- A4 A sim preset on another area (`lockdowns: { "ne_annex": … }` on a Foundry/Sump row) shuts it for that row's runs (EF plan Step 3: presets are the way to test a cross-area read).

### Impact Analysis

- **Direct:** files above.
- **Adjacent:** every NE area's kit `defeated` (one `add`); ButcherHunt's areas use NE's `fighting` kit (their enemies carry no `security`: 0) and extend `night_base` (no intel: no cordon slot). Areas of other packs extending `night_area`: the cordon card may show there while NE's Annex inquiry runs and schedules from their `word_black` pool (documented in extending.md).
- **Downstream:** players: the Annex is shut about one day in three for an armed player who kills, never for non-lethal play (see Frequency); booked Commissary jobs can lapse after a killing. EF's DevTools build lists "lock down Annex Nine (investigation/blackout) 2 days" and "lift lockdowns" buttons for NE areas by itself.

### Overlaps with the trade plans (all Ready, 927a8ae)

| File | Trade plans touch | This plan touches | Anchor used here |
|---|---|---|---|
| `enemies.json` | eye-other-six: snapper tags | 5 other enemies' tags | each enemy's own block |
| `events.json` | standoff, cooler, vent, stranger, sunken, tainted, locker, peddler, `round_stop` | `surrender.finish`, `subdued.finish_off` loops | the `run.kills_human` add lines |
| `areas.json` | deal: `events` pool lines of Sump/Annex/Foundry; eye-first-three: `sump_flood` | template intel list, `values` before `"areas"`, `ne_annex` after `vars`, Commissary `pools` line + `run_end` | lines not touched by them |
| `kit.json` | deal: `run_end` lower-level `rep_book`; tools-keys: `head_home` info | `run_start` after the `word_black` schedule | `kit.json` `word_black` line |
| `rules.json` | all | none | — |
| CSVs | all append at EOF | new section before `# Customer rumours`; rumour lines after three `*_word_*` lines | mid-file, never EOF |
| `sim.json` | all append rows; deal/eye add tally names | rows appended; `inquiry` in `tally` | end of `runs`; `tally` line (textual merge) |
| `tools/matched.py` | deal: `EXCLUDED`; eye-first-three: `EYE_TWINS` | `EXCLUDED` | textual merge of the dict |
| docs | testing.md rows table, balance.md, reputation.md, README | same files, own sections | own headings |

Row indices in sim.json, testing.md and `EXCLUDED` are counted at execution time (`N` = row count before appending).

---

## Implementation

### Overview

Step 0 baselines; Step 1 who counts (digests must stay identical); Step 2 the two areas' lockdowns; Step 3 the cordon card; Step 4 sim rows and gate tooling; Step 5 docs; Step 6 full suite. One commit per step on `projex/2611300344-area-lockdown-content`.

### Step 0: Preconditions and baselines

**Objective:** confirm A1; base outputs for V2–V6.
**Confidence:** High
**Depends on:** None
Do-Projex: Encouraged

1. `git -C <EF> log --oneline -5 main` shows the area-lockdowns squash (`Projex: 2611300313-area-lockdowns-plan.md`). Read EF `docs/areas.md` § Lockdowns, `docs/expressions.md` (`lockdown(`), `docs/testing.md` (`lockdowns`, `locked`): record names in the log; adapt Steps 2–4 if they differ.
2. Build ef-sim from EF `main` (a `git archive` export to `<S>/ef` is fine): `dotnet build -c Release <S>/ef/tools/EfSim`; `$sim` = its `ef-sim.dll`.
3. NE worktree from latest `master` (`projex-worktree`); `<W>` = its path. Log the head SHA as `M0` and `N` (= `B`) = number of `runs` rows (`python -c "import json;print(len(json.load(open('sim.json',encoding='utf-8'))['runs']))"`).
4. Base outputs from `<W>` before any edit:
   - `dotnet $sim run <W> --runs 4000 --digest --tally | Set-Content -Encoding utf8 <S>/base-run.txt`
   - `dotnet $sim lint <W> --strict | Set-Content -Encoding utf8 <S>/base-lint.txt`
   - `dotnet $sim run <BH> --with <W> --digest | Set-Content -Encoding utf8 <S>/base-bh.txt`

**Verification:** base-run has `all checks passed`; base-lint last line `0 error(s), <K> warning(s)` (K = 30 today); base-bh `all checks passed`. Log `M0`, `B`, `K` and the ef-sim build (EF SHA).
**If this fails:** EF not closed or ef-sim broken → stop, report (Blocked).

---

### Step 1: Who counts — tags and `run.kills_security`

**Objective:** C1.
**Confidence:** High (probed)
**Depends on:** Step 0

**Files:** `ExpeditionFramework/enemies.json`, `ExpeditionFramework/combat.json`, `ExpeditionFramework/events.json`

**Changes:**

`enemies.json` — in each named block only (the sergeant's and the Riot Captain's tags read the same; edit the sergeant's):

```jsonc
// ne_enemy_commissary_guard — Before:
    // The Commissary job's night guard. No enforcer tag: that tag feeds the rival logic, and a night porter is no
    // enforcer. A low bribe and a surprised opening, because he is staff on a round, not someone hunting you.
    "ne_enemy_commissary_guard": {
      "name": "ne_enemy_commissary_guard",
      "tags": ["melee_style", "human"],
// After:
    // The Commissary job's night guard. No enforcer tag: that tag feeds the rival logic, and a night porter is no
    // enforcer. He is security all the same: the precinct opens an inquiry when one is killed (areas.json lockdowns). A
    // low bribe and a surprised opening, because he is staff on a round, not someone hunting you.
    "ne_enemy_commissary_guard": {
      "name": "ne_enemy_commissary_guard",
      "tags": ["melee_style", "human", "security"],

// ne_enemy_riot_frame:  "tags": [ "melee_style" ]                  → [ "melee_style", "security" ]
// ne_enemy_enforcer:    "tags": [ "melee_style", "human", "enforcer" ] → [ "melee_style", "human", "enforcer", "security" ]
// ne_enemy_lockdown:    "tags": [ "ranged_style", "boss" ]          → [ "ranged_style", "boss", "security" ]
// ne_enemy_sergeant:    "tags": [ "melee_style", "human", "boss" ]  → [ "melee_style", "human", "boss", "security" ]
```
(Multi-line arrays: add `"security"` as a new last element line, comma on the line before.) Add above the `ne_enemy_riot_frame` entry a comment (wrapped ≤ 120 columns): `// security (here, the enforcers, the sergeant, the Lockdown Unit and the Commissary guard): the Precinct's people and machines. Killing one of its people in Annex Nine or the Commissary opens an inquiry that shuts that area (areas.json lockdowns); wrecking this frame or the Lockdown Unit doesn't, since scrap files no report and counting it would shut the Annex after every clear the Unit guards, however quietly it was won. Drones and the Riot Captain are not the Precinct's.`

`combat.json` `defeated`, else branch:

```jsonc
// Before:
              { "add": { "var": "run.kills_human", "value": "self.#human && !self.#rival" } },
// After:
              { "add": { "var": "run.kills_human", "value": "self.#human && !self.#rival" } },
              // The Precinct's dead, for the inquiry that shuts Annex Nine or the Commissary (areas.json lockdowns): a
              // security person killed outright. A person reaching this branch on a soft hit is a boss knocked out
              // cold, alive, so does not count, though run.kills still does. Security machines are left out: counting
              // a wrecked riot frame or Lockdown Unit was rejected because it shut the Annex on a third of its clears
              // whatever the style, non-lethal included.
              { "add": { "var": "run.kills_security", "value": "self.#security && self.#human && !hit.soft" } },
```

`events.json` — in both loops (`surrender` choice `finish`, `subdued` choice `finish_off`):

```jsonc
// Before:
              { "add": { "var": "run.kills_human", "value": 1 } },
              { "bind": { "self": "target", "do": [ { "drop": {} } ] } }
// After:
              { "add": { "var": "run.kills_human", "value": 1 } },
              { "add": { "var": "run.kills_security", "value": "target.#security && target.#human" } },
              { "bind": { "self": "target", "do": [ { "drop": {} } ] } }
```
(`target.#human` is redundant today, since only people surrender or are subdued, but keeps the rule the same as `combat.json` if a machine ever can. Exactly 2 occurrences of the Before pair. A comment on the first: `// Finishing someone who gave up is a kill the Precinct counts too (combat.json defeated).`)

**Rationale:** the counter follows NE's existing kill semantics site by site (explore § kill tracking); EF has no per-tag counter by design (EF D3).

**Verification:** V1 (counts), V3/V4 partial: run `dotnet $sim run <W> --runs 4000 --digest --tally` → every `digest runs[i]` line identical to base for i < N (run vars are not in digests); table identical.
**If this fails:** a digest moved → a tag is read somewhere generically; find it with `git grep -n "#security\|tags" -- ExpeditionFramework` and stop. Revert the three files.

Commit: `feat(enemies): the Precinct's people and machines carry a security tag; its people count when killed`.

---

### Step 2: The inquiry and the blackout on the map

**Objective:** C2, C4 (reason and night-log text).
**Confidence:** High
**Depends on:** Step 1

**Files:** `ExpeditionFramework/areas.json`, `Localization/{en,ja,zh}.csv`

**Changes — `areas.json`:**

(a) New top-level block, inserted between the `templates` block's closing `},` and the line `  "areas": {` (keep the existing `"areas"` comment block after it):

```jsonc
  // How long an inquiry shuts an area (the lockdown in ne_annex's and ne_commissary's run_end), in days after tonight:
  // 2, or 1 when security thinks well of you (50 or more) and 3 when it is hunting you (-50 or less), NE's two standing
  // lines elsewhere. Read at run end after the night kit's settle, so a loud night that costs the standing can lengthen
  // its own inquiry. Not scaled by the number of dead: the framework keeps the later end of two locks, so a count would
  // only matter on the first, and every fight in the Annex would push toward the cap.
  "values": {
    "lockdown_days": "game.rep.security >= 50 ? 1 : game.rep.security <= -50 ? 3 : 2"
  },

```

(b) `ne_annex`: after the `"vars": { … "turf_security": 1, "branch": 1, "branch_trappers": 50 },` line insert:

```jsonc
      // Why Annex Nine can be shut (lockdowns): the map card is greyed with the reason's title and description and the
      // game's days left. investigation: the Precinct still owns the annex on paper, so its people killed here (the
      // security count in combat.json) open an inquiry; Foundry deaths don't, the Foundry being someone else's turf. blackout: with the station's power out the blast doors drop, on each day the game's blackout runs.
      // stationWideBlackout was picked because it fires in an unmodded game; the precinct's own martial law and patrol
      // drives never do unless another mod moves the game's dials, and the crackdown already keeps the shop door shut.
      "lockdowns": {
        "investigation": { "title": "ne_lockdown_investigation", "description": "ne_lockdown_investigation_desc" },
        "blackout": { "title": "ne_lockdown_blackout", "description": "ne_lockdown_blackout_desc", "when": "news(stationWideBlackout)" }
      },
      "on": {
        "run_end": [
          // run.inquiry is for ef-sim's tally only: the share of nights that started one.
          { "if": { "when": "run.kills_security > 0", "then": [
            { "set": { "var": "run.inquiry", "value": 1 } },
            { "lockdown": { "reason": "investigation", "days": "val.lockdown_days" } },
            { "night_log": { "text": "ne_night_lockdown_investigation", "color": "9c3738" } }
          ] } }
        ]
      },
```

(c) `ne_commissary`: after its `"pools": { "fights": [...], … "keypad": [] },` line insert:

```jsonc
      // A guard killed on the job opens the precinct's inquiry here too (val.lockdown_days). The area shows only on its
      // booked night, so the lock is seen only when the thief books a night inside it: the card is greyed with the
      // reason and the job lapses with the day. The story can't read the lock, so it may still offer such a night;
      // shutting nothing for the guards was rejected, since the inquiry is the precinct's answer to a dead guard.
      "lockdowns": {
        "investigation": { "title": "ne_lockdown_investigation", "description": "ne_lockdown_investigation_commissary_desc" }
      },
```
and extend its `run_end`:

```jsonc
// Before (end of the last line of ne_commissary's run_end):
              { "text": "ne_commissary_rep_lower", "args": ["run.$rep"] } ] } } } ] } } ]
// After:
              { "text": "ne_commissary_rep_lower", "args": ["run.$rep"] } ] } } } ] } },
          { "if": { "when": "run.kills_security > 0", "then": [
            { "set": { "var": "run.inquiry", "value": 1 } },
            { "lockdown": { "reason": "investigation", "days": "val.lockdown_days" } },
            { "night_log": { "text": "ne_night_lockdown_commissary", "color": "9c3738" } }
          ] } } ]
```

**Changes — CSVs** (same lines in all three): insert immediately before the line starting `# Customer rumours:` a header line and 7 keys (the 3 cordon keys come in Step 3, after `ne_night_lockdown_commissary`):

```
# Lockdowns: why an area is shut on the night map (title, then description; the game adds the days left), the night log line when an inquiry starts, and the cordon card the Annex's inquiry puts on the other areas
```

| Key | en | ja | zh |
|---|---|---|---|
| `ne_lockdown_investigation` | Precinct inquiry | 保安局の現場検証 | 安保调查 |
| `ne_lockdown_investigation_desc` | Annex Nine is still Precinct ground on paper, and somebody left one of its old officers dead on the floor. Officers on the blast doors until the forms are filed. | 第9別館は書類の上ではまだ保安局の持ち物だ。そこで元執行官の死体が出たとなれば、調書が仕上がるまで耐爆扉に警官が張りつく。 | 九号附楼在文件上仍归安保管。有人在那里打死了一名旧执法者，笔录做完之前，防爆门口一直有警员把守。 |
| `ne_lockdown_investigation_commissary_desc` | A night guard didn't make it to the end of his shift. The precinct has a man on the service door until it's written up. | 夜警がひとり、勤務明けを迎えられなかった。調書が仕上がるまで、通用口には保安局の人間が立っている。 | 有个夜班警卫没能熬到下班。案子写完之前，后门一直有安保的人守着。 |
| `ne_lockdown_blackout` | Blast doors down | 耐爆扉が降りている | 防爆门已落下 |
| `ne_lockdown_blackout_desc` | With the station dark, Old Security's annex did what it was built to do and sealed itself. The doors lift when the power comes back. | ステーション全域の停電で、旧保安局の別館は設計どおり自らを封鎖した。電力が戻れば扉も上がる。 | 全站停电，旧安保附楼照着设计把自己封死了。等电力恢复，门才会升起来。 |
| `ne_night_lockdown_investigation` | What you left on the floor of Annex Nine is Precinct business. They'll have the doors taped off by morning. | 第9別館の床に残してきたものは保安局の案件だ。朝までには扉に規制線が張られるだろう。 | 你在九号附楼地上留下的东西归安保管。天亮前门口就会拉上警戒线。 |
| `ne_night_lockdown_commissary` | A Commissary guard won't be going home. The precinct will be at the stores by morning. | 売店の警備員がひとり、もう家には帰れない。朝には保安局が倉庫に来ている。 | 配给站有个警卫回不了家了。天亮时安保就会到仓库来。 |

(Plain values: no wrapping quotes; ASCII commas in en are fine unquoted; ja/zh use full-width punctuation.)

**Rationale:** each area's own `run_end` (not the shared kit) so the lock names no area and ButcherHunt's areas, which share NE's kits, never shut anything. The reason title is shared by both areas; the description says which place.

Note: `ne_annex` gains `on` for the first time; if Step 0 shows EF merges an area's `on` with the template's (it does for `vars`/`pools` by key), nothing else changes, since `night_area` declares no `on`.

**Verification:** V6 (lint: no new warning; EF's "nothing shuts the area" warning absent); V2 (tables); V8 greps; V9 (CSV).
**If this fails:** lint problem on `lockdowns`/`lockdown` → re-check A1 names; revert `areas.json` and the CSV block.

Commit: `feat(areas): killing the Precinct's people opens an inquiry that shuts the Annex or the Commissary; a blackout seals the Annex`.

---

### Step 3: The cordon card on the other areas

**Objective:** C3, C4 (card and rumour text).
**Confidence:** High
**Depends on:** Step 2

**Files:** `ExpeditionFramework/areas.json`, `ExpeditionFramework/kit.json`, `Localization/{en,ja,zh}.csv`

**Changes — `areas.json` template `night_area`:**

Insert after the `word_lower` slot object (the one ending `"effect": "ne_forecast_word_lower_help"` + `},`):

```jsonc
        // While the Precinct's inquiry keeps Annex Nine shut, the cart-runners who sold in there work the other areas:
        // a peddler on the way, from word_black's pool, which this slot borrows. A word_cordon pool of its own was
        // rejected: every area extending night_area, other packs' included, would fail to load until it named one. Not
        // on a day the black-market card applies, so a night gets one peddler and an area at most two city cards. The
        // Annex itself never shows it: a shut area rolls and tells no intel. The area is named with its pack because a
        // template's text is read as the extending area's own.
        {
          "id": "word_cordon", "pool": "word_black", "chance": 50, "tone": "good", "told": true,
          "when": "lockdown(night_expeditions:ne_annex, investigation) > 0 && game.rep.black_market < 50",
          "title": "ne_forecast_word_cordon_title", "description": "ne_forecast_word_cordon_desc", "effect": "ne_forecast_word_cordon_help"
        },
```

Template comment edits (same block, above `"intel": [`):
- "The city's standing, past 50 either way, adds a card of its own" → append: "; so does the Annex's inquiry on the other areas (word_cordon)".
- "At most two city cards apply in any area" → "At most two city cards apply in any area (word_cordon stands down on a black-market day)".
- "The event a card schedules sits in the area's pool of the same name" → append ", except word_cordon, which borrows word_black's".

**`kit.json` night kit `run_start`:** after the line `{ "if": { "when": "intel(word_black) > 0", "then": [ { "schedule": { "pool": "word_black", "at": "dice(1, run.rooms - 1)" } } ] } },` insert:

```jsonc
          { "if": { "when": "intel(word_cordon) > 0", "then": [ { "schedule": { "pool": "word_black", "at": "dice(1, run.rooms - 1)" } } ] } },
```
and rewrap the comment block above `word_security` (it starts `// The city's own cards (areas.json word_* slots)`; its first sentence spans two lines) so that sentence reads "The city's own cards (areas.json word_* slots) show only past a standing of 50 either way or, for word_cordon, while Annex Nine's inquiry runs, and only ef-sim's intel rows roll them, so no balance row reaches these." Rest of the block unchanged; lines ≤ 120 columns as around it.

**CSVs:** after `ne_night_lockdown_commissary` (Step 2's block):

| Key | en | ja | zh |
|---|---|---|---|
| `ne_forecast_word_cordon_title` | Annex Nine is taped off | 第9別館に規制線が張られている | 九号附楼拉起了警戒线 |
| `ne_forecast_word_cordon_desc` | The Precinct has the blast doors. The cart-runners who sold in there packed up and went looking for custom elsewhere. | 耐爆扉は保安局が押さえている。中で商売していた闇商人たちは店をたたみ、よそで客を探している。 | 防爆门被安保把着。原先在里头做买卖的夜市小贩收了摊，换地方找生意去了。 |
| `ne_forecast_word_cordon_help` | Tonight: a friendly peddler is likely waiting along your route | 今夜の影響：道中で闇商人と遭遇しやすい | 今晚：路上极可能遇到黑市小贩 |

Rumour lines (told card; key `rumour_<area>_word_cordon_peddler`), each inserted right after the named line:

| After | Key | en | ja | zh |
|---|---|---|---|---|
| `rumour_ne_sump_word_lower_stranger` | `rumour_ne_sump_word_cordon_peddler` | Annex Nine's taped off with the Precinct on the doors. The cart-runner who works in there says he's trying the Sump tonight. | 第9別館に規制線が張られて、扉には保安局が立ってる。あそこで商売してた闇商人は、今夜は集水層に回るってさ。 | 九号附楼拉了警戒线，门口站着安保。在里头摆摊的那个夜市小贩说今晚改去集水坑。 |
| `rumour_ne_annex_word_black_peddler` | `rumour_ne_annex_word_cordon_peddler` | Annex Nine's taped off. The cart-runner who works in there is waiting outside the doors for the tape to come down. | 第9別館に規制線が張られてる。あそこの闇商人は、規制が解けるのを扉の外で待ってるらしい。 | 九号附楼拉了警戒线。那边的夜市小贩在门外等着撤线呢。 |
| `rumour_ne_foundry_word_black_peddler` | `rumour_ne_foundry_word_cordon_peddler` | The Precinct's got Annex Nine taped off. The cart-runner who sells in there is hauling up to the Foundry tonight. | 保安局が第9別館に規制線を張った。あそこで売ってた闇商人は、今夜は旧鋳造所まで荷台を引いていくそうだ。 | 安保把九号附楼封了。在里头卖货的那个夜市小贩今晚要把车推到铸造厂去。 |

(`rumour_keys.py` builds the Annex key from its `word_black` pool; the Annex never tells it while shut, but the key must exist.)

**Rationale:** N7. `chance` 50 and `tone` good as `word_black`; the help line is the black-market card's verbatim in all three languages ("friendly" kept), since the same `word_black` event runs. "Cart-runner" is NE's existing rendering: 闇商人 (ja), 夜市小贩 (zh), 荷台 for the cart (ja).

**Verification:** V7 (`rumour_keys.py`); V3/V4 (Sump/Foundry digests identical: the slot's `when` is false in every existing row and rolls no dice); V6; V9.
**If this fails:** a Sump/Foundry digest moved → the slot draws before `when` (contradicts `RollDay`): stop and report. Revert Step 3 files.

Commit: `feat(areas): an Annex inquiry sends its cart-runners to the Sump and the Foundry`.

---

### Step 4: Sim rows, tally, gate tooling

**Objective:** C6; `matched.py` coverage.
**Confidence:** Medium (lock-length thresholds are probe-calibrated)
**Depends on:** Steps 1–3

**Files:** `sim.json`, `tools/matched.py`

**Changes — `sim.json`:** `tally` gains `"inquiry"` (last). Append to `runs` (indices `N`…`N+8`):

```json
    { "area": "ne_annex", "kit": "smg-5med", "bot": "careful", "runs": 300, "seed": 5101, "days": true, "game": { "rep.security": 80 },
      "memory": { "carry": true }, "expect": { "locked": { "min": 50 } } },
    { "area": "ne_annex", "kit": "smg-5med", "bot": "careful", "runs": 300, "seed": 5102, "days": true,
      "memory": { "carry": true }, "expect": { "locked": { "min": 90 } } },
    { "area": "ne_annex", "kit": "smg-5med", "bot": "careful", "runs": 300, "seed": 5103, "days": true, "game": { "rep.security": -80 },
      "memory": { "carry": true }, "expect": { "locked": { "min": 110 } } },
    { "area": "ne_annex", "kit": "smg-5med", "bot": "careful", "runs": 200, "seed": 5104, "intel": true, "game": { "news:stationWideBlackout": 1 },
      "expect": { "locked": { "min": 200 }, "intel.rooms": 0, "intel.boss": 0, "intel.keypad": 0 } },
    { "area": "ne_commissary", "kit": "smg", "bot": "lifter", "runs": 3, "seed": 5105, "days": true, "game": { "day": 2 },
      "lockdowns": { "ne_commissary": { "investigation": 2 } },
      "memory": { "start": { "commissary_day": 3 }, "carry": true }, "expect": { "shown": 1, "locked": { "min": 2 } } },
    { "area": "ne_foundry", "kit": "smg-5med", "bot": "careful", "runs": 2000, "seed": 5106, "intel": true,
      "lockdowns": { "ne_annex": { "investigation": 2 } }, "expect": { "intel.word_cordon": { "min": 1 } } },
    { "area": "ne_foundry", "kit": "smg-5med", "bot": "careful", "runs": 2000, "seed": 5106, "intel": true },
    { "area": "ne_foundry", "kit": "smg-5med", "bot": "careful", "runs": 2000, "seed": 5107, "intel": true, "game": { "rep.black_market": 80 },
      "lockdowns": { "ne_annex": { "investigation": 2 } }, "expect": { "intel.word_cordon": 0, "intel.word_black": { "min": 1 } } },
    { "area": "ne_sump", "kit": "handmade", "bot": "careful", "runs": 2000, "seed": 5108, "intel": true, "game": { "rep.lower_level": 80 },
      "lockdowns": { "ne_annex": { "investigation": 2 } }, "expect": { "intel.word_cordon": { "min": 1 }, "intel.word_lower": { "min": 1 } } }
```
Why each holds at its own count and at `--runs 4000`: `locked` only grows with more nights (min-only); the blackout row is locked every night (live `when`), so `min` = its own run count; the Commissary preset shuts its first 2 nights (days 2–3) whatever the count, and day 3 is the only booked night (`shown` 1); presets without `days` shut every run's night. Rows `N`–`N+2` (min 50/90/110 vs the people-only probe's 85/137/167 of 300, about 60% of it, as the rows use other seeds) check that kills lock the Annex at all; V10 checks their order.

**`tools/matched.py`:** add to `EXCLUDED` the four Annex rows `N`, `N+1`, `N+2`, `N+3`, reason `"lockdown row: inquiry length or blackout, own checks, not a gate row"` (keep existing entries, including any a trade plan added).

**Verification:** V1, V2 (matched exit 0 with the 4 excluded), V10, V11.
**If this fails:** a `locked` min fails → print the row's value with V10's scratch trick; if the arithmetic is right (EF D5) and the count is low only from fewer kills, record it and stop (don't tune thresholds silently). `intel.word_cordon` 0 on `N+5` → A2/A4 wrong; stop.

Commit: `test(sim): rows for the Precinct's inquiry, the blackout, and the cordon card`.

---

### Step 5: Docs

**Objective:** C8.
**Confidence:** High
**Depends on:** Steps 1–4 (numbers from Step 6's run)
Do-Projex: Encouraged

**Files:** `docs/lockdowns.md` (new), `docs/README.md`, `README.md`, `docs/reputation.md`, `docs/commissary.md`, `docs/non-lethal.md`, `docs/extending.md`, `docs/testing.md`, `docs/balance.md`

**Changes:**
- `docs/lockdowns.md` (`# Lockdowns`, `[All docs](README.md)` line, house style of `commissary.md`): `## Who the Precinct counts` (the five tagged security; only its people's deaths open an inquiry, the three ways one counts; soft takedowns; wrecked machines open nothing; Kade; Foundry deaths); `## The inquiry` (Annex and Commissary, days by standing with the worked line "killed on night 10 at standing 0: shut nights 10–12, the card on day 11 says 2 days left, open on day 13"; a second inquiry keeps the later end; read after tonight's settle); `## The blackout`; `## The cordon card` (Sump/Foundry, 50%, a peddler, not on black-market days, told by customers with Zoh Framework); `## What a shut area does` (greyed card, can't be chosen, no cards for it, a booked Commissary night lapses visibly, the way home: The Butcher Hunt's ambush still follows other trips and an Annex night that started an inquiry; a crackdown's shut door still lets the days count down); `## Save keys` (`lockdown.ne_annex`, `lockdown.ne_commissary` text in NE's memory, kept by Expedition Framework; saved with the day); `## Testing it` (rows `N`–`N+8`, DevTools buttons from Expedition Framework's DevTools build).
- `docs/README.md` and `README.md` doc tables: row `[Lockdowns](…lockdowns.md) | The Precinct's inquiry and the blackout that shut an area, and the cordon card`. `README.md` § Install item 1: require "a version with area lockdowns (`lockdowns`, see its changelog) or later"; § Where you can go, after the Annex bullet's text: "Kill the Precinct's people there and it is taped off for a few days."
- `docs/reputation.md` § Standing map cards: a fourth bullet (the cordon card, not a standing card but rolled with them; stands down on black-market days) and one sentence: the inquiry's length follows security standing (link).
- `docs/commissary.md` § Being seen: paragraph "A guard killed opens the precinct's inquiry" (link); § Save keys row `memory:night_expeditions:lockdown.ne_commissary`.
- `docs/non-lethal.md`: paragraph: soft takedowns open no inquiry; finishing one does; wrecking the riot frame or the Lockdown Unit opens none, so a non-lethal night never shuts an area.
- `docs/extending.md`: pools table note — `word_cordon` reads `word_black`; § Key details "Every intel pool" unchanged (still four); new bullet: `security` marks the Precinct's people and machines; only tagged people killed in NE's two areas open an inquiry; another pack reads `lockdown(night_expeditions:ne_annex, investigation)`.
- `docs/testing.md`: rows table line `N–N+8`; matched section's excluded list; tally list gains `inquiry`; in the intro paragraph above `## What `sim.json` rows check` that lists what Expedition Framework `ef-sim` must come from (anchor by that heading and the words "must come from an Expedition Framework", not by line, since the trade plans edit testing.md too): add area lockdowns (`lockdowns`, `lockdown`, sim `lockdowns`/`locked`).
- `docs/balance.md`: `## Lockdowns`: share of nights starting an inquiry (tally `inquiry`) for the baseline Annex rows and the Commissary rows from Step 6's run; Frequency paragraph (probe numbers above); tables unchanged; cordon twin `N+5` vs `N+6` cleared/KO (information).

**Verification:** V12.
**If this fails:** docs only.

Commit: `docs: lockdowns, the Precinct's inquiry and the cordon card`.

---

### Step 6: Full suite

**Objective:** C5–C7 end to end on the final tree.
**Confidence:** High
**Depends on:** Steps 1–5

1. **Re-baseline if `master` moved.** If `git -C <repo> rev-parse master` ≠ `M0` (a trade plan or other work landed since Step 0): `git -C <repo> worktree add --detach <S>/base-M1 master`, log its SHA as `M1`; retake Step 0.4's three outputs from `<S>/base-M1` with the **same** `$sim` into `<S>/base-run.txt`, `<S>/base-lint.txt`, `<S>/base-bh.txt` (keep the `M0` ones as `*-M0.txt`); record the new `B` (its row count) and `K`; remove the detached worktree. Then rebase the branch on `M1` (`N` = new `B`; fix the `EXCLUDED` indices, testing.md and lockdowns.md row numbers). Rows other plans added (e.g. the deal plan's 3 Annex rows) are then inside `i < B`, so V3/V4 digest-check them, and V6 compares against the warnings they brought.
2. Run V1–V12 from `<W>` against the current base; NE builds and ScanCheck (V13). Log both SHAs (`M0`, and `M1` if taken), `B`, `K` and outputs. No commit (unless docs numbers change, then fix Step 5's docs in a new commit).

---

## Verification Plan

`$sim` = ef-sim from EF `main` with lockdowns; `<W>` = NE worktree; `<S>` = scratch; `<BH>` = ButcherHunt checkout; `<G>` = game root; `<ZF>` = ZohFramework checkout; `B` = `N` (existing rows). PowerShell; write outputs with `Set-Content -Encoding utf8`.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C5 C6 | `dotnet $sim run <W> --runs 4000 --digest --tally \| Set-Content -Encoding utf8 <S>/run.txt`; same without `--runs` to `<S>/run-own.txt` | both contain `ef-sim night_expeditions: all checks passed` | broken pack; a new row's expect |
| V2 | C5 | `python tools/matched.py sim.json <S>/run.txt <S>/base-run.txt` | `existing table rows identical: B/B`; `gate: … PASS`; exit 0 | a table moved; uncovered Annex row; gate |
| V3 | C5 | python: for i < B, compare `digest runs[i]` lines of `run.txt` and `base-run.txt`; group by area | every `ne_sump`/`ne_foundry` line identical; differing lines only `ne_annex`/`ne_commissary`; print counts | lock written outside its areas; cordon slot drawing dice |
| V4 | C5 | copy `<W>` to `<S>/nolock` (files only); python removes from its `areas.json` the two `{ "if": { "when": "run.kills_security > 0", … } }` blocks (Annex: the whole `"on"` object; Commissary: the appended entry, restoring the Before text); `dotnet $sim run <S>/nolock --runs 4000 --digest` | first B `digest runs[i]` lines identical to `base-run.txt` (B/B); new rows' FAILs ignored | any change but the lock writes moving a digest |
| V5 | C5 | `dotnet $sim run <BH> --with <W> --digest`; `cmp` vs `<S>/base-bh.txt` | identical | NE kit change reaching ButcherHunt |
| V6 | C7 | `dotnet $sim lint <W> --strict`; sorted `WARN` lines vs `base-lint.txt`; last line | identical; `0 error(s), K warning(s)` | bad key, unused reason, template read failing (A2) |
| V7 | C4 C7 | `python tools/rumour_keys.py`; `python tools/zoh_members.py <ZF>` | exit 0 both | missing rumour line |
| V8 | C1–C3 | `git -C <W> grep -c '"security"' -- ExpeditionFramework/enemies.json`; `git -C <W> grep -c "run.kills_security" -- ExpeditionFramework/combat.json ExpeditionFramework/events.json ExpeditionFramework/areas.json`; `git -C <W> grep -c -e '"lockdown": {' -e '"lockdowns": {' -e '"id": "word_cordon"' -- ExpeditionFramework/areas.json`; `git -C <W> grep -c "intel(word_cordon)" -- ExpeditionFramework/kit.json`; `git -C <W> grep -c -F 'self.#security && self.#human && !hit.soft' -- ExpeditionFramework/combat.json`; `git -C <W> grep -c -F 'target.#security && target.#human' -- ExpeditionFramework/events.json` | 5; combat 1, events 2, areas 2 (the two `when` lines; no comment names the symbol); areas 5 (2 + 2 + 1); kit 1; combat 1; events 2 | missed or doubled edit; machines counting |
| V9 | C4 | python over `Localization/{en,ja,zh}.csv`: same line count; the 10 + 3 new keys present once each, at the same line number in all three; header line identical; values not starting/ending with space or `"`, no `{` | all true | parity, quoting, placeholders |
| V10 | C6 | copy `<W>` to `<S>/order`; python sets rows `N..N+2` `"locked": { "min": … }` to `"locked": -1`; `dotnet $sim run <S>/order` (own counts); parse `FAIL runs[k]: … locked … got X` | got(N) < got(N+1) < got(N+2), each > 0; record the three | rep not lengthening/shortening; lock never written |
| V11 | C6 | python over `<S>/run.txt` tally block: column `inquiry` | 0.00 on every `ne_sump`/`ne_foundry` row; ≤ 0.01 on the 3 Annex `pack_baton` rows (probe: 0 of 2000; a rare bleed death or a finished surrender may count, a wrecked machine never does); > 0 on rows `N..N+2` and on the baseline Annex smg/shotgun rows | lock reaching the Foundry; counter dead; machines or soft takedowns counting |
| V12 | C8 | `git -C <W> grep -c -i "lockdown\|inquiry" -- docs/lockdowns.md docs/README.md README.md docs/reputation.md docs/commissary.md docs/non-lethal.md docs/extending.md docs/testing.md docs/balance.md` | each ≥ 1 | doc missing |
| V13 | C7 | `dotnet build NightExpeditions.csproj -c Release -p:GameManaged=<G>/Probably Stolen_Data/Managed/ -p:ZohApi=<G>/Mods/ZohFramework/ZohFramework.Api.dll -p:ZohApi2=<G>/Mods/ZohFramework/ZohFramework.Api2.dll -p:InstallDir=<S>/ne-install/`; same + `-p:SelfTests=true -p:InstallDir=<S>/ne-install-st/`; ZF ScanCheck (scratch copy of `<ZF>/tests/ScanCheck`, absolute `-p:GameManaged`) on both install folders | builds exit 0; each `HARD FLAGS: 0`, `PENDING: 0`, `CAPABILITIES: none` | build break (data copied into the build) |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 Text voice: en terse/hardboiled; ja plain-form narration and street speech in rumours; zh natural; terms match existing (保安局/第9別館/集水層/旧鋳造所/闇商人/荷台; 安保/九号附楼/集水坑/铸造厂/夜市小贩); cordon help line identical to `ne_forecast_word_black_help` in all three | C4 | language quality |
| J2 In game (user, DevTools build): kill an enforcer in the Annex → night log line; next map: Annex greyed, "Precinct inquiry", description, "(2 days left)"; Sump/Foundry cordon card on some days; a night that only wrecks the riot frame or the Lockdown Unit, or only subdues, leaves the Annex open; the DevTools "lock down Annex Nine (blackout)" button stores a lock, so it reads "Blast doors down (3 days left)"; "(today only)" shows only while the game's own blackout runs; a booked Commissary inside an inquiry shows greyed | C2 C3 | needs the running game; launching it is out of bounds |
| J3 JSON comments: no projex labels, no line numbers, rejected alternatives named (count vs max, own pool, Foundry turf, martial law, kit vs area hook, machines counting) | Constraints | wording |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V8, V11 | tags 5, counter at 3 sites, Foundry inquiry 0 |
| C2 | V8, V1, V10 | reasons and run_end present; rows lock; order holds |
| C3 | V8, V1 (rows N+5, N+7, N+8), V7 | card shown / withheld |
| C4 | V9, V7, J1 | parity, rumour keys, voice |
| C5 | V2, V3, V4, V5 | tables identical; digests move only by the lock writes |
| C6 | V1, V10, V11 | rows pass at 4000 and own counts |
| C7 | V6, V7, V13 | lint K, tools, builds, ScanCheck |
| C8 | V12 | docs present |

---

## Rollback Plan

1. Before close: `projex-abandon` the branch with `--worktree`; nothing reaches `master`.
2. After close: `git revert` the squash commit. Saves keep only inert data: `lockdown.ne_annex` / `lockdown.ne_commissary` text nothing reads, and EF's afterhour entries, which expire by their end day (EF Rollback).

---

## Revision Log

- **2026-11-30:** Inquiry trigger narrowed to lethal deaths of the Precinct's people (enforcer, sergeant, Commissary guard); the riot frame and the Lockdown Unit keep the `security` tag but open nothing. Edited: Summary, rules table, N1, N2, N3, Frequency (re-probed), C1, Out of Scope, Impact, Step 1 (counter expressions, comments, commit subject), Step 2 Annex comment and `ne_lockdown_investigation_desc` (en/ja/zh: one dead officer, not "deserters and hardware"), Step 4 `locked` mins (100/150/200 → 50/90/110), Step 5 docs (lockdowns, non-lethal, extending), V8, V11, J2, Risks, Open Questions. Trigger: orchestrator decision on the review's weight question (2611300350-area-lockdown-content-plan-review.md § Design weight): machines counting fired the inquiry on a third of Annex clears whatever the style, non-lethal included, so it read as a cooldown, not a consequence. Re-probe (people-only counter, scratch copy of master): Annex nights 9.3% / 26.9% / 27.4% / 0% / 0.7% (handmade careful / smg-5med careful / greedy / pack_baton / random), Commissary 45–46%; 300-night lock emulation smg-5med careful 85 / 137 / 167 locked at security 80 / 0 / -80.
- **2026-11-30:** Review fixes. M1: the Annex `lockdowns` comment no longer names `run.kills_security`, so V8's areas count of 2 holds. M2: Step 6.1 re-baselines from a detached worktree at the new `master` with the same ef-sim when `master` moved since Step 0 (log `M0`/`M1`, new `B`/`K`); Risks updated. L1: N1 attributes the enemy list to the brief's candidate list. L2: ja/zh use NE's existing 闇商人 / 夜市小贩 / 荷台; the cordon help line keeps "friendly" (verbatim black-market help line). L3: J2 expects "(3 days left)" from the DevTools blackout button, "today only" only from the live news. L4: moot after machines were dropped; the description now names one death. L5: testing.md edit anchored by heading and text, not line. Trigger: 2611300350-area-lockdown-content-plan-review.md § Must-fix, § Lesser.

## Notes

### Risks

- **Frequency** (see Decisions): an armed player who kills loses the Annex about one day in three (smg-5med careful; handmade about one in six); non-lethal play never does; early saves without the Foundry fall back to the Sump. Mitigation: one value (`lockdown_days`) and one expression (the counter) to tune; numbers in balance.md.
- **EF shape shifts in review** (A1): names are mechanical to adapt; Step 0 records them.
- **Merge order with T1–T3:** textual conflicts in `sim.json` (rows, `tally`), `tools/matched.py` (`EXCLUDED`), docs tables. Keep both sides; re-baseline at the new `master` (Step 6.1), recount `N` and fix indices in `EXCLUDED`, testing.md and lockdowns.md; re-run V1–V11 against the new base. Re-running on the `M0` base would leave rows landed meanwhile undigested and miss warnings they brought.
- **Rep drift in rows `N..N+2`:** security falls over 300 loud nights (probe: 80 → 35, 0 → -50, -80 → -126); the order still held in the people-only probe (85 < 137 < 167). If V10's order fails, report before changing rows.
- **Commissary lapse:** the thief may book a shut night (≈ only bookings for D+2 made on D+1). Shown on the card; ZF can't avoid it without an EF read verb (out of scope).

### Split decision

`No split — heuristic tripped (> 500 lines? no, ~450; > 5 steps: yes, 7 incl. baselines and suite) but steps tightly coupled`: one feature in one scope (NE data); Steps 2–4 consume Step 1's counter and Step 2's reasons; one suite (V1–V13) and one baseline cycle prove them together.

### Open Questions

- [ ] **Non-blocking, for the user (orchestrator decision N2, overturnable):** the inquiry counts only lethal deaths of the Precinct's people, not wrecked machines: about 27% of armed Annex nights (Annex open ~2 days in 3), 9% handmade, 0% non-lethal. Alternatives: machines count too (56% / 33% / 14%, the brief's default); a 1-day base; two or more deaths; only on a loud night (`run.ledger_noise >= 12`).
- [ ] **Non-blocking, for the user:** the enemy list is the brief's candidate list, not the user's (N1); the sergeant counted as an "Annex enforcer" (N1) and Commissary guards shutting the stores (N9) are this plan's readings, kept by the orchestrator; either can be dropped with one edit.
