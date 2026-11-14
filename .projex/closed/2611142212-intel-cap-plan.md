# Intel Cap: at most floor(rooms/2) map cards a day [PATCHED]

> **Status:** Complete
> **Sprint:** 2611142200-night-set-pieces-sprint.md — iteration 1
> **Author:** Claude Opus 5.5 (plan)
> **Source:** Direct request, via sprint derive (iteration 1 objective)
> **Parent:** 2611142200-night-set-pieces-sprint.md
> **Related Projex:** 2611142022-night-set-pieces-proposal.md (sprint's accepted proposal) | EF `2611142108-sim-tally-and-intel-cap-plan.md` (added `intel_max`, EF `6f6b6b0`)
> **Worktree:** Yes — the sprint worktree itself (`<work-root>`); executor works in place, creates no new worktree or branch
> Partial Execution: all steps completed via 2611142229-intel-cap-areas-patch.md
> **Executor:** patch-projex, plan-execution mode, on `projex/sprint/2611142200-night-set-pieces`

---

## Summary

Cap the day's map cards per area with EF's `intel_max`: template `night_area` 3, `ne_sump` 2 (rooms 5/6/6 → floor(rooms/2)). Reorder the template's `intel` slots so the cap keeps the city's `word_*` cards first, then the boss rumour, then room tips. Rewrite the comment that explained the old order. README's "The city hears" gains one paragraph on the cap.

**Scope:** `ExpeditionFramework/areas.json` + one README paragraph. Nothing else.
**Estimated Changes:** 2 files; 1 template (3 hunks: `intel_max` + comment, slot reorder + comment, `ne_sump` override).

**Dry run (planner, scratch copy of this exact edit, EF `6f6b6b0` `--no-build`):** lint 0/0; default `run --digest` exit 0, all checks passed; only `runs[31..34]` (the four `intel: true` rows) move, every other table row and digest line byte-identical to baseline; area means Sump 52.4/24.2 → 52.5/24.3, Annex 23.7/38.8 → 23.6/39.0, Foundry 39.2/36.3 unchanged (cleared/KO). Probe: 0 days over cap, priority holds. Evidence: `<scratch>/sprint/it1/plan-dryrun/`.

---

## Objective

### Problem / Gap / Need

Human: intel "giving too many intels … almost everyday the player need to scroll the intels". No cap today: a high-standing day can show 4–5 cards (city cards + boss + up to 2 room tips). Human decisions: cap = floor(rooms/2) per area; when more roll, reputation cards first, then boss rumour, then room tips.

### Success Criteria

- [ ] C1 — `areas.json`: template `night_area` has `"intel_max": 3`; `ne_sump` has `"intel_max": 2`; Annex and Foundry inherit 3 (no override)
- [ ] C2 — A comment beside `floors` (the template's `intel_max`, right after `layout`'s `run.floors` count, plus the `ne_sump` override right after its `vars`) states floor(rooms/2), rooms = floors + final, 5/6/6 → 2/3/3
- [ ] C3 — Template `intel` slot order: `word_security`, `word_black`, `word_lower`, `boss`, `rooms`; slot bodies byte-identical to before
- [ ] C4 — The old-order comment ("these come after boss and rooms, so neither of those rolls differently") is gone; the new comment states the priority and its rationale (Source Hygiene rules 1–6)
- [ ] C5 — `lint --strict`: `0 error(s), 0 warning(s)`, exit 0; no `intel_max` warning
- [ ] C6 — `run --runs 4000`: exit 0, last line `ef-sim night_expeditions_reborn: all checks passed`
- [ ] C7 — Default `run --digest`: exit 0; table rows and digest lines other than `runs[31]`–`runs[34]` byte-identical to baseline
- [ ] C8 — Probe: capped means `pc_over`, `pc_boss_late`, `pc_rooms_late` all `0.00` on all 5 probe rows; `pc_words` equal capped vs uncapped on every row; `pc_boss` equal on rows 0, 2, 3, 4; uncapped `pc_over` > 0 on rows 0–3 (the cap had work)
- [ ] C9 — Diff vs `83bd9e2` outside `.projex/`: exactly `ExpeditionFramework/areas.json`, `README.md`
- [ ] C10 — Patch doc records the new reference: full default-run table (39 rows), 39 `--digest` lines, area means, per-area movement vs baseline

### Out of Scope

- `sim.json` (no `tally` key yet — iteration 2 adds `run.fights` + `tally`); `kit.json` (its run_start schedules `rooms` before `word_*` independently of slot order — untouched)
- Localization (no new strings), `src/`, any csproj
- Sump set pieces, Foundry difficulty, sign-off sheet (later iterations)
- Sprint nav (`2611142200-night-set-pieces-sprint.md`) — absorb's job, not this plan's
- NER `master`, the 5 untracked idea docs in the main checkout's `.projex/`

---

## Context

### Placeholders

| Name | Meaning |
|---|---|
| `<work-root>` | Sprint worktree: `NightExpeditionsReborn/.projexwt/2611142200-night-set-pieces` |
| `<repo-root>` | NER main checkout (on `master`) |
| `<ef>` | EF repo, `main` @ `6f6b6b0`, EfSim already built (Release) after that commit |
| `<scratch>` | Orchestration scratchpad root given in the handoff (holds `c-proof/`); new evidence → `<scratch>/sprint/it1/` |

Baseline (NER `0aa7964` ≡ `fc05603` pack content): table `<scratch>/c-proof/base/NER-run.txt` (default runs, no `--runs`), digest `<scratch>/c-proof/digest2/NER-digest-base.txt` (39 lines). Both were taken with **default run counts** — compare only against default-count output.

### Current State

`areas.json` template `night_area` (`:30-148`): `layout` `:39-42` uses `run.floors`; no `intel_max`; `intel` `:68-97` = `boss` (chance 50), `rooms` (counts `[35,45,20]` → 0/1/2 picks), comment `:81-84`, then `word_security` (`when game.rep.security <= -50`), `word_black` (`>= 50`), `word_lower` (`>= 50`), each chance 50. Areas: `ne_sump` floors 4 (`:155`), `ne_annex` 5 (`:167`), `ne_foundry` 5 (`:179`). City-card pools: Sump `word_black`+`word_lower`; Annex `word_security`+`word_black`; Foundry `word_black` → at most 2 city cards in any area ≤ every cap.

EF semantics (`<ef>/src/Core/ExpeditionRun.cs` `IntelCards.Roll` / `Limit`; `docs/intel.md` § Limiting the cards): every slot rolls first from intel's own random (a gated slot whose `when` fails rolls nothing); then `Limit` keeps picks in slot order up to `intel_max` and drops the rest. `intel_max` is read on the map: `run.*` reads 0 → literal numbers; lint warns on `run.` reads. Template `intel_max` is overridable by an extending area (`PackLoader` merge: keys set replace the template's).

Run effects: `kit.json` `on.run_start` reads `intel(boss)`, schedules `intel: rooms`, and schedules each `word_*` event only `if intel(word_*) > 0` → a dropped city card would remove its event, not just its warning (basis for the priority comment).

Sim: `ef-sim run` rolls intel only on rows with `"intel": true` — `runs[31]` Annex seed 2009, `runs[32]` Annex 2010, `runs[33]` Sump 2011, `runs[34]` Sump 2012. All other 35 rows cannot move.

At standing 0 the cap binds only in the Sump (boss + 2 tips ≈ 10% of days, probe: 0.11); Annex/Foundry max 3 = cap.

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/areas.json` | Area template + three areas | `intel_max` 3 (template) + comment; slot reorder + rewritten comment; `ne_sump` `intel_max` 2 + comment |
| `README.md` | Design record; "The city hears" describes map cards | One paragraph on the cap and priority |

### Dependencies

- **Requires:** EF `6f6b6b0` (`intel_max`, `--tally`, `--digest`) built at `<ef>/tools/EfSim/bin/Release/net8.0/ef-sim.dll` — present, newer than the commit
- **Blocks:** iteration 2 (Sump set pieces) measures against this iteration's reference table/digest/means

### Constraints

- EfSim only, always `dotnet run -c Release --no-build --project tools/EfSim -- …` from `<ef>`. **Never build any csproj** (NER's and EF's install into the live game; `--no-build` also skips EfSim's).
- Sim invocations strictly sequential (one at a time).
- Do not touch NER `master` or the main checkout's untracked idea docs.
- Git hook blocks `--amend`, branch deletion, `stash drop`.
- Comments obey SKILL.md § Source Hygiene: no projex IDs/labels, present tense, rationale names the rejected alternative.
- JSONC: full-line `//` comments only (no trailing comments after values — none exist in the pack; don't introduce the pattern).

### Assumptions

- A1 — EfSim build at `<ef>` matches `6f6b6b0` (verify: `git -C <ef> log -1 --format=%h` = `6f6b6b0`, `git -C <ef> status --porcelain` empty).
- A2 — Comment text has no effect on sim output, so the executor's run output equals the planner's dry run byte-for-byte (verified by V4).

### Impact Analysis

- **Direct:** `areas.json` template + `ne_sump`; README paragraph.
- **Adjacent:** `kit.json` run_start (reads `intel()` — sees only post-cap picks, per EF docs); `sim.json` intel rows' `expect` (`intel.SLOT` counted after cap) — dry run: all pass.
- **Downstream:** in-game map shows ≤ 2/3/3 cards; balance rows (standing 0, no intel) unchanged. Annex area-mean KO +0.2 pp moves the Foundry target of a later iteration (Foundry ≥ Annex + 3 pp) by that much.

---

## Implementation

### Overview

One data edit (3 hunks), one README paragraph, gates + probe, one commit, patch doc. The full planned `areas.json` is at `<scratch>/sprint/it1/plan-dryrun/areas.json.planned` — after Step 1 the executor's file must equal it byte-for-byte (V1).

### Step 1: Cap, reorder, comments in `areas.json`

**Objective:** C1–C4.
**Confidence:** High (dry-run linted and simulated).
**Depends on:** None.
**Do-Projex:** Encouraged

**Files:**
- `ExpeditionFramework/areas.json`

**Changes:**

Hunk A — after the template's `layout` (the `run.floors` count):

```jsonc
// Before:
      "layout": [
        { "room": "floor", "count": "run.floors", "unique": false },
        { "room": "final" }
      ],
      "texts": {

// After:
      "layout": [
        { "room": "floor", "count": "run.floors", "unique": false },
        { "room": "final" }
      ],
      // At most half the rooms in map cards a day, rounded down: floor(rooms / 2), where rooms = floors + the final room.
      // Sump 4 + 1 = 5 → 2 (set on ne_sump), Annex and Foundry 5 + 1 = 6 → 3. The cards are rolled on the map before a run
      // lays out its rooms, where run.floors reads 0, so the number is written out: an area that changes its floors
      // changes its intel_max with it.
      "intel_max": 3,
      "texts": {
```

Hunk B — replace the whole `"intel": [ … ],` block (old `:68-97`, including the old comment `:81-84`) with:

```jsonc
      // Slot order is the order cards survive intel_max: the city's cards, then the boss rumour, then room tips. The
      // city's standing, past 50 either way, adds a card of its own, and kit.json schedules that card's event only while
      // the card shows; below room tips, a day with a tip or two would lose the sweep, peddler or stranger itself, not
      // just the warning. At most two city cards apply in any area, never more than its intel_max, so a city card is
      // never dropped. The event a card schedules sits in the area's pool of the same name, left empty in areas the card
      // does not belong to: an intel slot must name one of its area's pools, and an empty pool never picks, so the card
      // never shows there. A slot whose when fails rolls no dice, so on a day no city card applies the boss and rooms
      // slots roll as if these three were not there; on a day one applies, its roll comes first and the later slots
      // draw different numbers.
      "intel": [
        {
          "id": "word_security", "pool": "word_security", "chance": 50, "tone": "bad", "when": "game.rep.security <= -50",
          "title": "ne_forecast_word_security_title", "description": "ne_forecast_word_security_desc", "effect": "ne_forecast_word_security_help"
        },
        {
          "id": "word_black", "pool": "word_black", "chance": 50, "tone": "good", "when": "game.rep.black_market >= 50",
          "title": "ne_forecast_word_black_title", "description": "ne_forecast_word_black_desc", "effect": "ne_forecast_word_black_help"
        },
        {
          "id": "word_lower", "pool": "word_lower", "chance": 50, "tone": "good", "when": "game.rep.lower_level >= 50",
          "title": "ne_forecast_word_lower_title", "description": "ne_forecast_word_lower_desc", "effect": "ne_forecast_word_lower_help"
        },
        {
          "id": "boss", "pool": "bosses", "chance": 50, "tone": "bad",
          "title": { "text": "ne_forecast_boss_title", "args": [ { "text": "{run.$pick}" } ] },
          "description": "{run.$pick}_rumor"
        },
        {
          "id": "rooms", "pool": "events", "counts": [35, 45, 20],
          "title": "ne_forecast_{run.$pick}_title",
          "description": "ne_forecast_{run.$pick}_desc",
          "effect": "ne_forecast_{run.$pick}_help",
          "good": ["locker", "sunken", "peddler", "slots", "cooler", "stranger"]
        }
      ],
```

The five slot objects are moved verbatim (no field edits); the comment moves above `"intel": [`.

Hunk C — `ne_sump`, right after its `vars` line (where `floors` is):

```jsonc
// Before:
      "vars": { "floors": 4, "hazard_dc": 10, "hazard_die": 4, "search_dc": 8, "loot_tier": 0, "tip": 25, "jackpot": 200, "area_no": 1, "turf_lower": 1 },
      "pools": {

// After:
      "vars": { "floors": 4, "hazard_dc": 10, "hazard_die": 4, "search_dc": 8, "loot_tier": 0, "tip": 25, "jackpot": 200, "area_no": 1, "turf_lower": 1 },
      // 4 floors + the final room = 5 rooms, half rounded down (the template's rule beside intel_max).
      "intel_max": 2,
      "pools": {
```

`ne_annex`, `ne_foundry`: no change.

**Rationale:** Literal numbers — `intel_max` is read on the map where `run.*` = 0 (lint would warn on `run.floors`). Template value + one override beats three per-area values (Annex/Foundry share 6 rooms). Comment placed beside the `run.floors` layout and beside the Sump's `floors` var, per the derive objective. Slot order is the human's priority; rationale in the comment is the concrete consequence (kit.json drops a city event with its card).

**Verification:** V1, V2.

**If this fails:** `git -C <work-root> checkout -- ExpeditionFramework/areas.json`, re-apply from `areas.json.planned`.

---

### Step 2: README paragraph

**Objective:** Keep the design record true (README describes the map cards in "The city hears").
**Confidence:** High.
**Depends on:** None.
**Do-Projex:** Encouraged

**Files:**
- `README.md`

**Changes:** insert one paragraph after the paragraph ending `over first. The upper level and the revolution have no card.` (before the blank line and `At a standing of 0 nothing here changes a night.`):

```markdown
// Before:
A card's room only goes where the street's own room card left space, and like any forecast room it can be picked
over first. The upper level and the revolution have no card.

At a standing of 0 nothing here changes a night. Your save keeps the weekly budget in `memory.rep_week`,

// After:
A card's room only goes where the street's own room card left space, and like any forecast room it can be picked
over first. The upper level and the revolution have no card.

The map shows at most half an area's rooms in cards a day, rounded down: two in the Sump, three in the Annex and the
Foundry (`intel_max` in `areas.json`). When more come up, the city's cards stay first, then the boss rumour, then room
tips, so a city card still shows on its 50% days and a crowded day loses a room tip first. At a standing of 0 only the
Sump ever has more, on about one day in ten (the boss rumour and two room tips); that day it shows one tip.

At a standing of 0 nothing here changes a night. Your save keeps the weekly budget in `memory.rep_week`,
```

Wrap at the file's ~120-column style; wording may be trimmed, facts not changed.

**Rationale:** README is the pack's design record and already states the 50% city-card odds; the cap changes what the map shows.

**Verification:** V9 (only listed files changed); judgment J1.

**If this fails:** `git -C <work-root> checkout -- README.md`.

---

### Step 3: Gates, reference snapshot, probe

**Objective:** C5–C8, C10 evidence.
**Confidence:** High (all commands dry-run).
**Depends on:** Step 1.
**Verify-Projex:** Encouraged

All from `<ef>`, sequential, outputs into `<scratch>/sprint/it1/` (create it; `plan-dryrun/` already there — leave it). Shell: Git Bash.

```bash
cd "<ef>"
SIM="dotnet run -c Release --no-build --project tools/EfSim --"
W="<work-root>"; O="<scratch>/sprint/it1"; mkdir -p "$O"
$SIM lint "$W" --strict > "$O/NER-lint.txt"; echo "lint exit $?"                          # V2
$SIM run "$W" --runs 4000 > "$O/NER-run4000.txt"; echo "run4000 exit $?"                   # V3 (~5 min)
$SIM run "$W" --digest > "$O/NER-run-digest.txt"; echo "digest exit $?"                    # V4–V6 (~3 min)
grep -av '^digest ' "$O/NER-run-digest.txt" > "$O/NER-run.txt"
grep -a  '^digest ' "$O/NER-run-digest.txt" > "$O/NER-digest.txt"
bash "$O/plan-dryrun/probe.sh" "$W" "$O/probe" "<ef>" 2000                                  # V7
```

Area means (V6) — `$O/plan-dryrun/means.py` (inlined below), area mean = plain mean of the area's rows' `cleared` and `knocked out` columns; two decimals so `.x5` values don't round ambiguously:

```python
import re, sys
from collections import defaultdict
def means(p):
    d = defaultdict(list)
    for l in open(p, encoding="utf-8"):
        if re.match(r"^ne_\w+\s", l):
            f = l.split(); d[f[0]].append([float(x.rstrip("%")) for x in f if x.endswith("%")])
    return {a: (sum(r[0] for r in v)/len(v), sum(r[1] for r in v)/len(v), len(v)) for a, v in d.items()}
b, n = means(sys.argv[1]), means(sys.argv[2])
for a in b:
    print(f"{a:11} rows {b[a][2]:2}  cleared {b[a][0]:6.2f} -> {n[a][0]:6.2f} ({n[a][0]-b[a][0]:+.2f})  KO {b[a][1]:6.2f} -> {n[a][1]:6.2f} ({n[a][1]-b[a][1]:+.2f})")
```

Run (Windows Python needs Windows paths): `python "$(cygpath -w "$O/plan-dryrun/means.py")" "$(cygpath -w "<scratch>/c-proof/base/NER-run.txt")" "$(cygpath -w "$O/NER-run.txt")" > "$O/NER-means.txt"`.

Probe (`probe.sh`, inlined below in case the scratch copy is lost): copies the pack twice into `$O/probe/{capped,uncapped}` (no csproj, no `.git`), injects run-start `set`s that record `intel()` counts into `run.pc_*`, replaces `sim.json` `runs` with 5 probe rows + a `tally` list (drops `expect.offered`, which 5 rows can't satisfy), sets `intel_max` to 99 in `uncapped`, runs both with `--tally`. The probe's exit code is not a gate; its tally table is. `WARN tally: run.pc_* was 0 in every run` lines for the three violation counters are expected (that is the pass).

```bash
#!/usr/bin/env bash
# Usage: probe.sh <pack-dir> <out-dir> <ef-dir> [runs]
set -u
PACK="$1"; OUT="$2"; EF="$3"; RUNS="${4:-2000}"
SIM="dotnet run -c Release --no-build --project tools/EfSim --"
rm -rf "$OUT"; mkdir -p "$OUT"
for v in capped uncapped; do
  mkdir -p "$OUT/$v"
  cp -r "$PACK/ExpeditionFramework" "$PACK/Localization" "$PACK/Textures" "$PACK/manifest.xml" "$PACK/sim.json" "$OUT/$v/"
done
python - "$OUT" <<'PY'
import json, sys, pathlib
out = pathlib.Path(sys.argv[1])
probe = '''        "run_start": [
          { "set": { "var": "run.pc_words", "value": "intel(word_security) + intel(word_black) + intel(word_lower)" } },
          { "set": { "var": "run.pc_boss", "value": "intel(boss)" } },
          { "set": { "var": "run.pc_rooms", "value": "intel(rooms)" } },
          { "set": { "var": "run.pc_total", "value": "run.pc_words + run.pc_boss + run.pc_rooms" } },
          { "set": { "var": "run.pc_cap", "value": "run.floors >= 5 ? 3 : 2" } },
          { "set": { "var": "run.pc_over", "value": "run.pc_total > run.pc_cap" } },
          { "set": { "var": "run.pc_full", "value": "run.pc_total == run.pc_cap" } },
          { "set": { "var": "run.pc_boss_late", "value": "run.pc_boss > 0 && run.pc_words >= run.pc_cap" } },
          { "set": { "var": "run.pc_rooms_late", "value": "run.pc_rooms > 0 && run.pc_words + run.pc_boss >= run.pc_cap" } },
'''
rows = [
  {"area": "ne_sump",    "kit": "smg-5med", "bot": "careful", "runs": 2000, "seed": 9101, "intel": True},
  {"area": "ne_sump",    "kit": "smg-5med", "bot": "careful", "runs": 2000, "seed": 9102, "intel": True, "game": {"rep.lower_level": 80, "rep.black_market": 80}},
  {"area": "ne_annex",   "kit": "smg-5med", "bot": "careful", "runs": 2000, "seed": 9103, "intel": True, "game": {"rep.security": -80, "rep.black_market": 80}},
  {"area": "ne_foundry", "kit": "smg-5med", "bot": "careful", "runs": 2000, "seed": 9104, "intel": True, "game": {"rep.black_market": 80}},
  {"area": "ne_annex",   "kit": "smg-5med", "bot": "careful", "runs": 2000, "seed": 9105, "intel": True},
]
for v in ("capped", "uncapped"):
    d = out / v
    k = d / "ExpeditionFramework" / "kit.json"
    t = k.read_text(encoding="utf-8")
    assert t.count('        "run_start": [\n') == 1, "run_start anchor"
    k.write_text(t.replace('        "run_start": [\n', probe, 1), encoding="utf-8")
    s = d / "sim.json"
    j = json.loads(s.read_text(encoding="utf-8"))
    j["runs"] = rows
    j["tally"] = ["pc_words", "pc_boss", "pc_rooms", "pc_total", "pc_over", "pc_full", "pc_boss_late", "pc_rooms_late"]
    j["expect"].pop("offered", None)
    s.write_text(json.dumps(j, indent=2), encoding="utf-8")
    if v == "uncapped":
        a = d / "ExpeditionFramework" / "areas.json"
        t = a.read_text(encoding="utf-8")
        assert t.count('"intel_max": 3') == 1 and t.count('"intel_max": 2') == 1, "intel_max anchors"
        a.write_text(t.replace('"intel_max": 3', '"intel_max": 99').replace('"intel_max": 2', '"intel_max": 99'), encoding="utf-8")
print("probe packs ready")
PY
cd "$EF"
for v in capped uncapped; do
  $SIM run "$OUT/$v" --runs "$RUNS" --tally > "$OUT/$v.txt" 2>&1; echo "$v exit $?"
done
for v in capped uncapped; do echo "== $v"; sed -n '/^tally:/,$p' "$OUT/$v.txt"; done
```

Probe rows: 0 Sump standing 0 (cap 2 binds via boss + 2 tips); 1 Sump lower 80 + black 80 (2 city cards = cap); 2 Annex security −80 + black 80 (2 city cards + boss + tips > 3); 3 Foundry black 80; 4 Annex standing 0 (control: cap never binds).

Expected tally (planner dry run, `<scratch>/sprint/it1/plan-dryrun/dryrun-probe-*.txt`; intel uses its own seeded random → must match exactly):

| row | pc_words cap / uncap | pc_boss cap / uncap | pc_rooms cap / uncap | pc_over cap / uncap | late (boss, rooms) cap |
|---|---|---|---|---|---|
| 0 Sump 0 | 0.00 / 0.00 | 0.51 / 0.51 | 0.75 / 0.86 | 0.00 / 0.11 | 0.00, 0.00 |
| 1 Sump high | 0.96 / 0.96 | 0.37 / 0.49 | 0.39 / 0.88 | 0.00 / 0.44 | 0.00, 0.00 |
| 2 Annex high | 0.99 / 0.99 | 0.51 / 0.51 | 0.67 / 0.85 | 0.00 / 0.16 | 0.00, 0.00 |
| 3 Foundry high | 0.52 / 0.52 | 0.49 / 0.49 | 0.79 / 0.84 | 0.00 / 0.05 | 0.00, 0.00 |
| 4 Annex 0 | 0.00 / 0.00 | 0.51 / 0.51 | 0.85 / 0.85 | 0.00 / 0.00 | 0.00, 0.00 |

Reading: `pc_over` 0 → never above 2 (Sump) / 3 (Annex, Foundry). `pc_words` equal → city cards never dropped (first priority). `pc_boss` equal where city cards can't fill the cap (rows 0, 2, 3, 4) and lower only on row 1 where they can → boss outranks tips. `pc_rooms` capped ≤ uncapped → tips are what the cap cuts. `*_late` 0 → no lower slot shows while higher slots already fill the cap.

**Verification:** V2–V8 (V8 first: confirms EF state before any sim).

**If this fails:** lint/run failure → back to Step 1 (compare `areas.json` with `areas.json.planned`); a non-intel row or digest line moved → STOP, report (contradicts EF's "no intel unless `intel: true`"); probe mismatch vs table above → report the numbers, do not tune data.

---

### Step 4: Commit + patch document

**Objective:** Land the change on the sprint branch; record the reference (C9, C10).
**Confidence:** High.
**Depends on:** Steps 1–3 green.

Commit (patch-projex convention, via `stage-n-commit` with `<work-root>`):

```bash
{projex-scripts}/stage-n-commit.sh <work-root> "feat(areas): cap map cards at half the rooms, city cards first" "--trailer Projex: {patch-doc-stem}" ExpeditionFramework/areas.json README.md
```

Patch document (`.projex/`, stamped `> **Sprint:** 2611142200-night-set-pieces-sprint.md — iteration 1`, Parent this plan) must contain, as the sprint's new reference:

1. Area-means table: per area, rows, baseline cleared/KO → new cleared/KO, delta (from `NER-means.txt`).
2. The 4 moved rows: baseline line vs new line (`runs[31]`–`runs[34]`), and their new digest lines.
3. The full new default-run table (39 rows + header, from `NER-run.txt`) and all 39 `digest` lines (`NER-digest.txt`), in fenced blocks.
4. `--runs 4000` result line + lint line; probe tally tables (capped, uncapped).
5. Paths of the evidence files under `<scratch>/sprint/it1/`.

Commit the patch doc on the sprint branch (`projex(patch): …`). Do not edit the sprint nav.

**Verification:** V9, V10.

**If this fails:** `stage-n-commit` rolls back its own index; fix the lint note it prints and rerun.

---

## Verification Plan

### Deterministic Suite

Run from `<ef>` (sim) or anywhere (git/cmp), Git Bash. `O=<scratch>/sprint/it1`, `B=<scratch>/c-proof`, `P=$O/plan-dryrun`.

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C1–C4, Step 1 | `diff --strip-trailing-cr "<work-root>/ExpeditionFramework/areas.json" "$P/areas.json.planned"` (working copy is CRLF, `core.autocrlf=true`; keep CRLF, no mixed endings) | exit 0, no output | Any drift from the planned edit (order, values, comment text) |
| V1b | C4 | `grep -c "these come after boss and rooms" "<work-root>/ExpeditionFramework/areas.json"` | `0` | Old-order comment left behind |
| V2 | C5 | `cat "$O/NER-lint.txt"` | exactly `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`; lint exit 0 | Parse errors, `intel_max` warnings (run.* read, no intel), repeated slot ids |
| V3 | C6 | `tail -n 1 "$O/NER-run4000.txt"` + recorded exit | `ef-sim night_expeditions_reborn: all checks passed`, exit 0 | Intel-row `expect` (`intel.boss`/`intel.rooms` min 1 etc.) or any row failing after the cap |
| V4 | C7, A2 | `cmp "$O/NER-run-digest.txt" "$P/dryrun-run-digest.txt"` | exit 0 | Executor result differs from planned behavior |
| V5a | C7 | `diff <(grep -n . "$B/digest2/NER-digest-base.txt") <(grep -n . "$O/NER-digest.txt") \| grep '^[<>]' \| sed -E 's/^[<>] ([0-9]+):.*/\1/' \| sort -un \| tr '\n' ' '` | `32 33 34 35 ` (1-based line = `runs[31..34]`) | Cap leaking into a non-intel row's outcome/logs/memory |
| V5b | C7 | `diff <(grep -a '^ne_' "$B/base/NER-run.txt" \| grep -n .) <(grep -a '^ne_' "$O/NER-run.txt" \| grep -n .) \| grep '^[<>]' \| sed -E 's/^[<>] ([0-9]+):.*/\1/' \| sort -un \| tr '\n' ' '` | `32 33 34 35 ` | Same, on the table |
| V5c | C7 | `diff <(grep -av '^ne_' "$B/base/NER-run.txt") <(grep -av '^ne_' "$O/NER-run.txt")` | exit 0 (header, WARN lines, packing/loot, final line identical) | New warnings, packing/loot drift |
| V6 | C10 | `cat "$O/NER-means.txt"` | identical to `$P/dryrun-means.txt`: Sump cleared 52.35→52.51 (+0.16) KO 24.23→24.31 (+0.07); Annex 23.70→23.58 (−0.11) / 38.84→39.02 (+0.18); Foundry 39.23→39.23 (+0.00) / 36.29→36.29 (+0.00) | Means off; Foundry moved (it has no intel row) |
| V7 | C8 | probe tally (`$O/probe/capped.txt`, `uncapped.txt`) | equals the Step 3 expected table; capped `pc_over`/`pc_boss_late`/`pc_rooms_late` 0.00 on all rows | Cap not applied; wrong priority; a city card dropped |
| V8 | Step 3 | `git -C "<ef>" log -1 --format=%h; git -C "<ef>" status --porcelain` | `6f6b6b0`, empty | Wrong/stale EF (A1) |
| V9 | C9 | `git -C "<work-root>" diff --name-only 83bd9e2..HEAD -- . ':!.projex'` | exactly `ExpeditionFramework/areas.json`, `README.md` | Scope creep (sim.json, kit.json, csv) |
| V10 | Constraints | `git -C "<repo-root>" log -1 --format=%h master; git -C "<repo-root>" status --porcelain` | `fc05603`; only the 5 `?? .projex/26111202…` idea docs | Touching base or idea docs |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 — README paragraph accurate, in voice, ~120-col wrap | Step 2 | Prose quality; facts are covered by V7 numbers (Sump ~0.11 over at standing 0) |
| J2 — Comments meet Source Hygiene (no projex refs, present tense, rationale names rejected alternative) | C2, C4 | Wording judgment; V1 pins the planned text, which was written to the rules |
| J3 — Movement judged by area means/bands, not byte identity, for `runs[31..34]` | C10 | Expected movement; human sign-off sheet comes at sprint close |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V1 | template 3, Sump 2 |
| C2 | V1, J2 | formula comment beside `run.floors` layout and Sump `floors` |
| C3 | V1 | word_security, word_black, word_lower, boss, rooms |
| C4 | V1, V1b, J2 | old comment gone, new rationale present |
| C5 | V2 | 0/0 |
| C6 | V3 | all checks passed |
| C7 | V4, V5a–c | only runs[31..34] differ |
| C8 | V7 | ≤2 Sump, ≤3 Annex/Foundry; priority holds |
| C9 | V9 | 2 files |
| C10 | V6, Step 4 doc | reference recorded; per-area movement reported |

---

## Rollback Plan

1. Before commit: `git -C <work-root> checkout -- ExpeditionFramework/areas.json README.md`.
2. After commit: `git -C <work-root> revert <commit>` on the sprint branch (no amend — hook blocks it). Scratch evidence is disposable.

---

## Notes

### Risks

- Executor runs sims in parallel or without `--no-build` → builds/locks: mitigated by the single sequential script in Step 3.
- 4000-run gate is slower (~5 min) and has no baseline at that count; it is pass/fail only. All comparisons use default counts, matching how the baseline was taken.
- Annex area-mean KO rises 38.8 → 39.0 (intel rows only); the later Foundry ≥ Annex + 3 pp target should read Annex from this iteration's reference.

### Split Decision

`No split — single scope, within size budget` (2 files, 4 steps, one projex scope).

### Open Questions

- [x] None.
