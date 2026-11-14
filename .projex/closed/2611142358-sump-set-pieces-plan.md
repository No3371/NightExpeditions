# Sump Set Pieces: dry ledge, rising water, rat warren (NER data only) [PATCHED]

> **Status:** Complete
> **Sprint:** 2611142200-night-set-pieces-sprint.md — iteration 3
> **Author:** Claude Opus 5.5 (plan)
> **Source:** Direct request, via sprint derive (iteration 3 objective); design from 2611142022-night-set-pieces-proposal.md (Complete (Accepted))
> **Parent:** 2611142200-night-set-pieces-sprint.md
> **Related Projex:** 2611142022-night-set-pieces-proposal.md (§ Overview, § Variants Sump, § Balance Target, § Risks) | 2611142229-intel-cap-areas-patch.md (iteration-1 table + digest reference) | 2611142322-fights-tally-patch.md (tally baseline) | 2611142311-fights-tally-plan.md (previous iteration's plan shape)
> Partial Execution: all three steps completed via 2611150016-sump-set-pieces-patch.md (code commit 51fbba2); nothing remains open.
> **Worktree:** Yes — the sprint worktree itself (`<work-root>`); executor works in place, creates no new worktree or branch
> **Executor:** patch-projex, plan-execution mode, on `projex/sprint/2611142200-night-set-pieces`

---

## Summary

The Sump gets one set piece on about one night in three: a dry ledge, rising water or a rat warren in place of the room roll on floor 2, 3 or 4 (never floor 1), with no map hint. This is NER data only: a Sump `set_at` var, a Sump `layout` override with one `set_pieces` pool slot, four new rooms (`sump_plain` + three set pieces), `run.next_mod` in `room_table`, and `enter_floor` split into the shared effects `forecast_room`, `hot_room` and `floor_tail` that the set pieces call too. Five en + five zh keys, three appended pinned sim rows, and a README section. Annex and Foundry rows and digest lines stay byte-identical.

**Scope:** `ExpeditionFramework/areas.json`, `rules.json`, `kit.json` (1 memory write), `Localization/en.csv`, `zh.csv`, `sim.json`, `README.md`.
**Estimated Changes:** 7 files; 4 rooms, 3 new shared effects, 1 param on `hazard`, 10 text lines, 3 sim rows, ~15 README lines.

**Dry run (planner; exact final files; EF `6f6b6b0`, `--no-build`): every band passes on the first tuning round with the proposal's own numbers.** Nothing needed tuning. Figures: § Expected Results. Evidence: `<scratch>/sprint/it3/plan-dryrun/`.

---

## Objective

### Problem / Gap / Need

Every Sump night has the same shape: four rolls on one table, then the boss. The accepted proposal (Option B, first slice) adds Sump set pieces with real mechanics, inside the noise bands. Human decisions: about 1 in 3 nights, a surprise with no map hint, keep all three variants.

### Carry-over rule (stated, as the derive requires)

What an earlier room left for "the next room", when the next room is a set piece:

| Carry-over | Source today | On a set-piece room |
|---|---|---|
| Forecast scheduled at this depth (`scheduled(run.depth)`) | map `rooms` card, city cards | **Wins.** `forecast_room` runs, as on a plain floor (including the 10% "picked over"), `late` is let go as on a plain floor, and that night has no set piece |
| `run.next_hot` (blown door) | Annex `door` event only, so never in the Sump | **Honored.** `hot_room` runs (the crowd fight), `late` is let go, and that night has no set piece |
| `late` role (an enemy who called for help 20% of the time) | `call_for_help`, `combat.json` | **Deferred** to the next plain floor. The set piece neither musters it nor uncasts it, and the next `room_table` musters it. If the next room is the final room, `enter_final` drops it, as it already does today |
| `run.next_quiet` (peddler) | `peddler` event | **Deferred** to the next plain floor. The set piece does not read or clear it |
| `run.free_searches` (tainted cache, clean water) | `tainted` event | **Lands** via `floor_tail`, as on every floor (it waits while the room is a fight, as today) |
| `run.next_mod` (new, dry ledge +2) | `sump_ledge` | Read and cleared by the next `room_table` roll; a forecast room in between leaves it for the next roll |

"Fight first, then scene" for `next_hot` (the proposal's risk table) was rejected: in the warren that is two fights in one room. The forecast and the blown door both take the room outright, which makes them the same rule.

### Success Criteria

- [ ] C1: `rules.json`: `hazard` takes `params { harder: 0 }`; new `hot_room`, `forecast_room`, `floor_tail`; `room_table` mod is `run.alarm / 2 + run.next_mod`, clears `run.next_mod` first in `do`, and its `next_hot` branch calls `hot_room`; `enter_floor` = `enter_room` → cond(forecast_room | room_table) → `uncast late` → `floor_tail`. Text equals `planned/` (V1).
- [ ] C2: `areas.json`: rooms `sump_plain` (weight 6), `sump_ledge`, `sump_flood`, `sump_warren`, each pinned by `memory.ne_sim_set_piece`. Sump `vars.set_at = "1 + dice(1, 3)"`, Sump `layout` override (floors before, the `set_pieces` pool slot, floors after, final), and the `set_pieces` pool. Template layout unchanged (V1).
- [ ] C3: `kit.json` `run_end` ends with `set memory.ne_sim_set_piece 0`, the key's only write (V1, V1b).
- [ ] C4: en + zh: five keys each (`ne_sump_ledge`, `ne_sump_ledge_echo`, `ne_sump_flood`, `ne_sump_warren`, `ne_sump_warren_hoard`), placed before `# Annex Nine` (V1). zh is in the existing zh voice (J2).
- [ ] C5: `sim.json`: three rows appended after `runs[38]` (seeds 2017/2018/2019, Sump, handmade, careful, `memory.start.ne_sim_set_piece` 1/2/3). Existing rows untouched (V1).
- [ ] C6: README: a `## Set pieces` section before `## Testing`, a pinned-row paragraph after the tally paragraph, and "The last eight use" → "The next eight use" (V1, J3).
- [ ] C7: `lint --strict` exactly `lint night_expeditions_reborn: 0 error(s), 0 warning(s)` (V2). `run --digest --tally` exit 0, `all checks passed` (V3).
- [ ] C8: Annex + Foundry table rows (27) and digest lines (27) byte-identical to iteration 1 (V4).
- [ ] C9: Bands, all from the run in V3 (V5 runs `bands.py`, which prints `RESULT: PASS`):
  - each of the 12 existing Sump rows moves ≤ ±3 pp in cleared and KO; a 3–5 pp move is explained in the patch doc; >5 pp → STOP, human sign-off;
  - the Sump area mean moves ≤ ±1.5 pp;
  - Sump tally per night is within ±5% of 2.468 / 6.760 / 109.958, with found_items and credits never above +5%;
  - pinned rows vs `runs[3]`: the warren's KO is at most +5 pp and its finds at most +1.5; the ledge's and the flood's KO are at most +3 pp.
- [ ] C10: Output equals the planner's dry run byte-for-byte: `run.txt`, digest and tally (V6).
- [ ] C11: Probe: set pieces reach ~1/3 of unpinned Sump nights; pinned rows play their own set piece only; forecasts take the room on intel rows; the ledge's `next_mod` is spent (V7).
- [ ] C12: Diff outside `.projex/`: exactly the 7 files (V9). The worktree is clean after commit (V11). `master` and the idea docs are untouched (V10).
- [ ] C13: The patch doc carries a sign-off table in the proposal's format (rows, area mean, tally, pinned rows, Annex/Foundry identical) plus the 3–5 pp explanation (J4).

### Out of Scope

- Annex and Foundry set pieces (later slices). Foundry difficulty. The sprint sign-off sheet (later iteration). The sprint nav (absorb's job).
- Any EF change and any csproj build. `src/`. `combat.json`, `events.json`, `enemies.json`, `loot.json`, `main.json`.
- A map-card hint for set pieces (human: surprise).
- Tuning beyond the planned values: they already pass. A band miss at execution means the executor's output differs from the dry run (V6), which is a STOP, not a tuning task.

---

## Context

### Placeholders: the executor fills each before running anything

| Name | Meaning |
|---|---|
| `<work-root>` | Sprint worktree `NightExpeditionsReborn/.projexwt/2611142200-night-set-pieces` (absolute path from the handoff) |
| `<repo-root>` | NER main checkout (on `master`) |
| `<ef>` | EF repo, `main` @ `6f6b6b0`, EfSim built (Release) |
| `<scratch>` | Orchestration scratchpad root from the handoff. Evidence goes to `<scratch>/sprint/it3/`; the planner's dry run is `<scratch>/sprint/it3/plan-dryrun/` (leave it as is); references are in `<scratch>/sprint/it1/` (table, digest) and `<scratch>/sprint/it2/` (tally) |
| `{projex-scripts}` | Directory holding the projex `SKILL.md` |
| `{patch-doc-stem}` | Patch doc filename without `.md`, from `new-projex` |

### Current State (verified at sprint tip `c1739d5`)

- `areas.json:3-7`: rooms `entrance | floor | final`. The template layout (`:39-42`) is `floor × run.floors` (`unique: false`), then `final`. `ne_sump` (`:162-174`): vars floors 4, hazard_dc 10, hazard_die 4, … `turf_lower 1`; `intel_max 2`; no `layout`. Pools: fights | bosses | events | word_*.
- `rules.json`: `hazard` (`:453-471`) is a plain list, DC `run.hazard_dc`, with a find on `natural >= dc + 5`. `quiet_room` (`:473-476`). `room_table` (`:479-526`) is a `roll` d20 with mod `run.alarm / 2`, then a cond: next_hot → late → next_quiet → nat 1 → nat 20 → ≤4 → ≤7 → ≤10 → ≤13 → fight. `enter_room` (`:528-534`). `enter_floor` (`:536-554`): forecast cond, `uncast late`, free-search `if`. `enter_final` (`:557`+) uncasts late and clears next_hot.
- `kit.json:174`: `schedule intel rooms depths run.rooms - 1`, so forecasts land on floors 1–4 and can hit `set_at`.
- `combat.json` `combat_end`: a won fight sets `searches = max(searches, 1)`, a lost one sets 0. EF runs `engage.won` **after** `combat_end`, so the warren's `won` sets 2.
- `run.fights` counts every `engage` through `combat_start` (iteration 2), so the warren's `engage` counts.
- EF facts used: area `vars` may roll dice and are set before `BuildLayout`. A layout `count` is an expression. Room `when` is checked at layout build and can read `memory.`. Each layout pick draws one `Roll` even with a single candidate. An area `layout` replaces the template's (no merge). A shared effect's numeric `params` are read as `arg.NAME`. `if`/`cond` with `scheduled(depth)` is pure. Effect names cannot come from text parameters (placeholders fill values, never keys), which is why each set-piece room spells out its own small cond wrapper rather than one shared "set piece" effect being called with the scene's name.
- Lint warns `memory.X is read but never written by this pack` (EF `PackLoader.Finish`). Hence the one `kit.json` write (C3). The dry run without it gave `0 error(s), 1 warning(s)`.

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/rules.json` | Floor/room effects | `hazard` param; `hot_room`, `forecast_room`, `floor_tail`; `room_table` + `next_mod`; `enter_floor` uses them |
| `ExpeditionFramework/areas.json` | Rooms, Sump area | 4 rooms; Sump `set_at`, `layout`, `set_pieces` pool |
| `ExpeditionFramework/kit.json` | `night` kit `run_end` | `memory.ne_sim_set_piece` reset (only write) |
| `Localization/en.csv`, `zh.csv` | Text | 5 keys each |
| `sim.json` | ef-sim rows | 3 pinned rows appended |
| `README.md` | Design + testing record | Set pieces section; pinned rows; "next eight" |

### Dependencies

- **Requires:** EF `6f6b6b0`, built at `<ef>/tools/EfSim/bin/Release/net8.0/ef-sim.dll`. Iteration-1 `<scratch>/sprint/it1/NER-run.txt` and `NER-digest.txt`; iteration-2 `<scratch>/sprint/it2/NER-run-digest-tally.txt`.
- **Blocks:** the sign-off sheet iteration (it reads this patch doc's table); the later Foundry/Annex set-piece slices (they reuse `forecast_room`/`hot_room`/`floor_tail` and the `hazard` param).

### Constraints

- EfSim only: `dotnet run -c Release --no-build --project tools/EfSim -- …` from `<ef>`. **Never build any csproj.** Sim invocations run strictly one after another.
- Don't touch NER `master` or the main checkout's 5 untracked idea docs.
- The git hook blocks `--amend`, branch deletion and `stash drop`.
- Comments follow SKILL.md § Source Hygiene. JSONC full-line `//` only. `sim.json` and the CSVs take no comments.
- Keep CRLF and UTF-8 without BOM.

### Assumptions

- A1: EF HEAD `6f6b6b0`, clean (V8 first).
- A2: Seeded sims are deterministic, so the executor's output equals the dry run byte-for-byte (V6). The planner ran the identical final files.
- A3: `run.next_hot` never fires in the Sump (the `door` event is only in the Annex pool), so the honored-`next_hot` branch is unexercised by any row. The rule still holds by construction: it reuses `hot_room`, the same body `room_table` runs, and the Annex digest identity (V4) proves that body unchanged.

### Impact Analysis

- **Direct:** the 7 files.
- **Adjacent:** `room_table`/`enter_floor`/`hazard` are shared by all areas. They are refactored with no RNG or log change, proven by the 27 identical Annex/Foundry digest lines. `memory.ne_sim_set_piece` is written as 0 at every run end; 0 counts as unset in the digest and in saves.
- **Downstream:** Sump play changes (by design, within band). The game save gains no non-zero key. The HUD "room x of 5" is unchanged (layout length stays floors + 1).

---

## Implementation

### Overview

Apply the edits with the pinned script (it asserts every anchor occurs once and keeps CRLF), confirm the files equal `planned/`, run the gates, the band report and the probe, then commit and write the patch doc. The full diff is pinned at `<scratch>/sprint/it3/plan-dryrun/planned.diff`, the full planned files at `plan-dryrun/planned/`. Exact text for each step is below. Wherever this document and `planned/` disagree, `planned/` wins.

### Step 1: Apply the edits

**Objective:** C1–C6.
**Confidence:** High (dry run).
**Depends on:** None.
**Do-Projex:** Encouraged

**Files:** `ExpeditionFramework/rules.json`, `areas.json`, `kit.json`, `Localization/en.csv`, `zh.csv`, `sim.json`, `README.md`

Git Bash (Windows Python needs Windows paths):

```bash
P="<scratch>/sprint/it3/plan-dryrun"; W="<work-root>"
python "$(cygpath -w "$P/apply.py")" "$(cygpath -w "$W")" "$(cygpath -w "$W")" --readme
```

The script prints `applied plain_weight=6 ledge_alarm=2 ledge_searches=1 ledge_mod=2 flood_harder=1 warren_searches=2 warren_act=0`. Pass no knobs. Run it **once**: a second run fails its anchors, so restore first (see below).

**Changes:** abridged. The full text is in `planned.diff`.

`rules.json`:

```jsonc
// hazard: before
    "hazard": [ …  "dc": "run.hazard_dc", …  "run.natural >= run.hazard_dc + 5 ? 1 : 0" … ],
// after
    // A stretch to get through. harder raises the DC for a worse one (the Sump's flooding tunnel).
    "hazard": { "params": { "harder": 0 }, "do": [ … "dc": "run.hazard_dc + arg.harder", … "run.natural >= run.hazard_dc + arg.harder + 5 ? 1 : 0" … ] },

// room_table: before
      { "roll": { "die": 20, "mod": "run.alarm / 2", "do": [ { "cond": [
        { "when": "run.next_hot", "do": [ <4 effects> ] },
// after (hot_room = those same 4 effects, defined just above room_table)
      { "roll": { "die": 20, "mod": "run.alarm / 2 + run.next_mod", "do": [
        { "set": { "var": "run.next_mod", "value": 0 } },
        { "cond": [
        { "when": "run.next_hot", "do": [ { "hot_room": {} } ] },

// enter_floor: after (forecast_room = the old scheduled branch body; floor_tail = the old free-search if)
    "enter_floor": [
      { "enter_room": {} },
      { "cond": [
        { "when": "scheduled(run.depth)", "do": [ { "forecast_room": {} } ] },
        { "do": [ { "room_table": {} } ] }
      ] },
      { "uncast": "late" },
      { "floor_tail": {} }
    ],
```

`areas.json`. Each set piece has the same wrapper, with its own scene in the last `do`:

```jsonc
    "sump_plain": { "weight": 6, "when": "memory.ne_sim_set_piece == 0", "enter": [ { "enter_floor": {} } ] },
    "sump_ledge": { "when": "memory.ne_sim_set_piece == 0 || memory.ne_sim_set_piece == 1", "enter": [
      { "enter_room": {} },
      { "cond": [
        { "when": "scheduled(run.depth)", "do": [ { "forecast_room": {} }, { "uncast": "late" } ] },
        { "when": "run.next_hot", "do": [ { "hot_room": {} }, { "uncast": "late" } ] },
        { "do": [
          { "say": { "text": "ne_sump_ledge", "tone": "good" } },
          { "set": { "var": "run.alarm", "value": "max(0, run.alarm - 2)" } },
          { "set": { "var": "run.searches", "value": 1 } },
          { "set": { "var": "run.next_mod", "value": 2 } },
          { "say": { "text": "ne_sump_ledge_echo", "tone": "bad" } }
        ] }
      ] },
      { "floor_tail": {} }
    ] },
    // sump_flood scene:  say ne_sump_flood (bad); { "hazard": { "harder": 1 } }
    // sump_warren scene: say ne_sump_warren (bad); muster { from: [rats, rats_scav] }; set run.close 1;
    //                    engage { won: [ say ne_sump_warren_hoard (good), set run.searches 2 ] }; describe_foes

    // ne_sump
      "vars": { …, "turf_lower": 1, "set_at": "1 + dice(1, 3)" },
      "layout": [
        { "room": "floor", "count": "run.set_at - 1", "unique": false },
        { "pool": "set_pieces" },
        { "room": "floor", "count": "run.floors - run.set_at", "unique": false },
        { "room": "final" }
      ],
      "pools": { …, "set_pieces": ["sump_plain", "sump_ledge", "sump_flood", "sump_warren"] }
```

`kit.json` `run_end`, last entry: `{ "set": { "var": "memory.ne_sim_set_piece", "value": 0 } }` with a 2-line rationale comment.

Text (en / zh), inserted after `ne_sump_room_fight_4`:

```
ne_sump_ledge,A dry ledge runs above the waterline, out of the current. You sit a while and get your breath back.
ne_sump_ledge_echo,The water carries every sound from up here. Whatever waits in the next stretch heard you coming.
ne_sump_flood,Water roars in behind you and the tunnel starts to fill. Wade through before it reaches your chest.
ne_sump_warren,Nests in every pipe mouth. They pour out at you all at once.
ne_sump_warren_hoard,Behind the nests is their hoard, everything the water ever carried down here.
ne_sump_ledge,水位线上方有一道干燥的石台，避开了水流。你坐下歇了一会儿，缓过气来。
ne_sump_ledge_echo,水面把这里的每一点声响都传了出去。前面那一段里等着的东西已经听到你来了。
ne_sump_flood,身后的水轰然涌入，隧道开始被淹没。趁水还没漫到胸口，赶紧蹚过去。
ne_sump_warren,每个管道口里都筑着窝。它们一下子全朝你涌了过来。
ne_sump_warren_hoard,那些窝后面是它们的囤货——这些年积水冲下来的东西全堆在这里。
```

**Rationale:**
- `set_at` + one pool slot gives at most one set piece a night, never on floor 1. The room count stays 5, and the only extra draw is the `set_at` roll. A per-floor pool was rejected because it allows several set pieces a night.
- Weight 6 : 1 : 1 : 1 gives 1/3 of nights (the human's ~1/3).
- `sump_plain` and not `floor` sits in the pool, because pinning needs a plain option that a `when` can switch off. A `when` on `floor` would also empty the template's floor slots.
- The shared effects keep the forecast promise and the free search in one place.
- `hazard` gains a param rather than the flood getting a copied check.
- The warren `engage`s directly with `won` (no standoff) for "they come at you all at once" and the 2-search hoard. `fight_now` has no `won`.

**Verification:** V1, V1b; J1, J2, J3.

**If this fails:** an anchor assertion means the worktree is not at `c1739d5` for these files. Restore with `git -C <work-root> checkout -- ExpeditionFramework/rules.json ExpeditionFramework/areas.json ExpeditionFramework/kit.json Localization/en.csv Localization/zh.csv sim.json README.md`, then STOP and report. Do not hand-edit anchors.

---

### Step 2: Gates, bands, probe

**Objective:** C7–C11.
**Confidence:** High (all commands dry-run; about 3 min per default run, about 6 min for 4000).
**Depends on:** Step 1.
**Verify-Projex:** Encouraged

Git Bash, sequential, V8 first:

```bash
cd "<ef>"
SIM="dotnet run -c Release --no-build --project tools/EfSim --"
W="<work-root>"; O="<scratch>/sprint/it3"; P="$O/plan-dryrun"; R1="<scratch>/sprint/it1"; R2="<scratch>/sprint/it2"
win() { cygpath -w "$1"; }
git log -1 --format=%h; git status --porcelain                                                        # V8
$SIM lint "$W" --strict > "$O/NER-lint.txt" 2>&1; echo "lint exit $?" | tee "$O/gates.exit"              # V2
$SIM run "$W" --digest --tally > "$O/NER-run-digest-tally.txt" 2>&1; echo "run exit $?" | tee -a "$O/gates.exit"   # V3
X="$O/NER-run-digest-tally.txt"
sed '/^tally: mean of run.NAME at run end$/,$d' "$X" | grep -av '^digest ' > "$O/NER-run.txt"
grep -a '^digest ' "$X" > "$O/NER-digest.txt"
sed -n '/^tally: mean of run.NAME at run end$/,$p' "$X" > "$O/NER-tally.txt"
python "$(win "$P/bands.py")" "$(win "$R1/NER-run.txt")" "$(win "$R1/NER-digest.txt")" "$(win "$R2/NER-run-digest-tally.txt")" "$(win "$X")" > "$O/NER-bands.txt"; echo "bands exit $?" | tee -a "$O/gates.exit"   # V4, V5
# Probe (V7): scratch copy of the worktree pack + counters (sp_any, sp_kind, sp_lost, nm_used, sp_pin) in tally
rm -rf "$O/probe-pack"; mkdir -p "$O/probe-pack"
cp -r "$W/ExpeditionFramework" "$W/Localization" "$W/Textures" "$W/manifest.xml" "$W/sim.json" "$O/probe-pack/"
python "$(win "$P/probe.py")" "$(win "$O/probe-pack")"
$SIM run "$O/probe-pack" --tally > "$O/probe.txt" 2>&1; echo "probe exit $?" | tee -a "$O/gates.exit"
# 4000-run table, for the patch doc's explanation of any 3-5 pp row (reference: it1/NER-run4000.txt)
$SIM run "$W" --runs 4000 > "$O/NER-run4000.txt" 2>&1; echo "run4000 exit $?" | tee -a "$O/gates.exit"
rm -rf "$O/probe-pack"
```

`bands.py`, `probe.py` and `apply.py` are pinned in `plan-dryrun/`. `bands.py` checks C8 and C9 and prints `RESULT: PASS|FAIL`. `probe.py` edits only the scratch copy.

**Verification:** V2–V8.

**If this fails:**
- Lint warning or error → compare with `planned/` (V1).
- V4 fails (an Annex or Foundry byte differs) → STOP and report. The refactor leaked; do not adjust data.
- V6 differs from the dry run while V1 passes → STOP and report the EF state. Do not tune.
- A Sump row >5 pp → cannot happen if V6 passes. If it does, STOP for human sign-off.

---

### Step 3: Commit + patch document

**Objective:** C12, C13.
**Confidence:** High.
**Depends on:** Step 2 green.

```bash
{projex-scripts}/stage-n-commit.sh <work-root> "feat(sump): add set pieces on about one night in three" "--trailer Projex: {patch-doc-stem}" ExpeditionFramework/rules.json ExpeditionFramework/areas.json ExpeditionFramework/kit.json Localization/en.csv Localization/zh.csv sim.json README.md
```

The patch doc goes in `.projex/`, stamped `> **Sprint:** 2611142200-night-set-pieces-sprint.md — iteration 3`, with Parent this plan. It must contain:

1. **Sign-off table** in the proposal's format (§ Balance Target, "Sign-off format"). That means the 12 Sump rows today→new with deltas (from `NER-bands.txt`), the area mean, the tally per night (fights, found_items, credits found; kills as info) with Δ%, the 3 pinned rows (cleared, KO, fights, finds, credits), and the "Annex/Foundry digest lines identical ✓" line, leaving the human's tick boxes unticked.
2. **3–5 pp explanation**: `runs[13]` Sump handmade greedy, from the dry run: cleared 64.9→61.1 (−3.8), KO 19.9→22.4 (+2.5). At `--runs 4000` (`NER-run4000.txt` vs `it1/NER-run4000.txt`) it is 63.6→61.9 (−1.7), 20.1→22.8 (+2.7), so ~half the 2000-run drop is noise (2σ ≈ 3.0 pp). The rest is real and expected: the weakest gun with the boss-pushing bot takes the warren's sure fight (no standoff to slip) before the boss. It stays within ±3 at 4000. Not a sign-off item.
3. Gate lines (lint, `all checks passed`, V4 result), probe summary (V7 values), the carry-over rule (copy § Carry-over rule), and the evidence paths under `<scratch>/sprint/it3/`.
4. The full new 42-row table and 42 digest lines in fenced blocks (the reference for the next iteration).

Commit the patch doc on the sprint branch (`projex(patch): …`). Mark this plan `[PATCHED]`, Status `Complete`, and move it to `closed/` per patch-projex. Do not edit the sprint nav.

**Verification:** V9, V10, V11; J4.

**If this fails:** `stage-n-commit` rolls back its own index. Fix the lint note and rerun.

---

## Verification Plan

### Deterministic Suite

Git Bash. `O=<scratch>/sprint/it3`, `P=$O/plan-dryrun`, `R1=<scratch>/sprint/it1`, `W=<work-root>`, `win() { cygpath -w "$1"; }`.

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C1–C6 | `for f in ExpeditionFramework/rules.json ExpeditionFramework/areas.json ExpeditionFramework/kit.json Localization/en.csv Localization/zh.csv sim.json README.md; do cmp "$W/$f" "$P/planned/$f" && echo "$f ok"; done` | seven `ok` lines (byte-identical, CRLF included) | Drift from the planned text |
| V1b | C3, C5 | `grep -rn 'memory.ne_sim_set_piece", "value"' "$W/ExpeditionFramework" \| wc -l`; `grep -c '"seed": 201[789]' "$W/sim.json"`; `git -C "$W" diff c1739d5 -- sim.json \| grep -c '^-'` | `1`; `3`; `2` (the `---` header and the old last row only) | A second pin write; missing rows; an existing row edited |
| V2 | C7 | `cat "$O/NER-lint.txt"`; `gates.exit` line 1 | exactly `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`; `lint exit 0` | Parse error, missing key, never-written memory warning |
| V3 | C7 | `grep -c '^ef-sim night_expeditions_reborn: all checks passed$' "$O/NER-run-digest-tally.txt"`; `gates.exit` line 2 | `1`; `run exit 0` | A failing row/check, missing text at play time |
| V4 | C8 | `grep -E '^annex/foundry (table rows\|digest lines) identical' "$O/NER-bands.txt"` | `…table rows identical: True` and `…digest lines identical: True (27 lines)` | The shared-effect refactor changing Annex/Foundry |
| V5 | C9 | `tail -1 "$O/NER-bands.txt"`; `gates.exit` line 3 | `RESULT: PASS`; `bands exit 0` | Any band miss |
| V6 | C10 | `cmp "$O/NER-run.txt" "$P/dryrun-run.txt"; cmp "$O/NER-digest.txt" "$P/dryrun-digest.txt"; cmp "$O/NER-tally.txt" "$P/dryrun-tally.txt"; cmp "$O/NER-bands.txt" "$P/dryrun-bands.txt"` | four exit 0 | Executor ≠ plan |
| V7 | C11 | `cmp <(sed -n '/^tally:/,$p' "$O/probe.txt") <(sed -n '/^tally:/,$p' "$P/dryrun-probe.txt")`; `gates.exit` line 4 | exit 0; `probe exit 0`. Pinned values in § Expected Results | Wrong frequency, pin leak, forecast not winning, next_mod unused |
| V8 | A1 | `git -C "<ef>" log -1 --format=%h; git -C "<ef>" status --porcelain` | `6f6b6b0`, empty | Wrong/stale EF |
| V9 | C12 | `git -C "$W" diff --name-only c1739d5..HEAD -- . ':!.projex'` | exactly the 7 files of Step 3 | Scope creep |
| V10 | Constraints | `git -C "<repo-root>" log -1 --format=%h master; git -C "<repo-root>" status --porcelain` | `fc05603`; only the 5 `?? .projex/26111202…` idea docs | Touching base or idea docs |
| V11 | Cleanup | `git -C "$W" status --porcelain` | empty | Uncommitted or stray files |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1: rules/areas/kit comments meet Source Hygiene (present tense; rejected alternatives named: per-floor pool, copied wrapper, missing write → lint warning; no projex refs) | C1–C3 | Wording judgment; V1 pins the planned text, written to the rules |
| J2: en lines match the Sump room lines' voice; zh matches existing zh (full-width punctuation, `——`, the 积水/石台 vocabulary already used) | C4 | Prose quality |
| J3: README section accurate (1 in 3, floors 2–4, carry-over rule, no hint) and in voice | C6 | Prose |
| J4: patch doc sign-off page complete and readable by the human | C13 | Document content; numbers pinned by V5/V6 |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1–C3 | V1, V1b, J1 | planned text, one pin write |
| C4 | V1, J2 | 5 + 5 keys |
| C5 | V1, V1b | 3 appended rows, old rows intact |
| C6 | V1, J3 | section + paragraph + "next eight" |
| C7 | V2, V3 | 0/0, all checks passed |
| C8 | V4 | 27 + 27 identical |
| C9 | V5 | RESULT: PASS |
| C10 | V6 | byte-equal to dry run |
| C11 | V7 | probe equal to dry run |
| C12 | V9, V10, V11 | 7 files, base untouched, clean |
| C13 | J4 | sign-off page present |

---

## Expected Results (planner dry run; executor must reproduce exactly, V6)

Gates: lint `0 error(s), 0 warning(s)`; `run --digest --tally` exit 0, `all checks passed`; 42 table rows, 42 digest lines; Annex + Foundry 27 table rows and 27 digest lines identical to iteration 1.

```
Sump rows (cleared, KO): iteration 1 -> new (delta)
  runs[ 0] random                 20.9-> 20.2 ( -0.7)   64.7-> 64.6 ( -0.1)  ok
  runs[ 3] handmade careful       42.4-> 41.7 ( -0.7)    5.8->  6.7 ( +0.9)  ok
  runs[ 4] smg careful            92.0-> 92.6 ( +0.6)    1.7->  1.6 ( -0.1)  ok
  runs[10] knife careful          11.2-> 12.4 ( +1.2)   11.4-> 11.7 ( +0.3)  ok
  runs[12] smg-nomed careful      90.8-> 89.9 ( -0.9)    2.0->  2.2 ( +0.2)  ok
  runs[13] handmade greedy        64.9-> 61.1 ( -3.8)   19.9-> 22.4 ( +2.5)  FLAG 3-5 (explained, Step 3)
  runs[14] smg greedy             97.2-> 97.6 ( +0.4)    2.1->  1.8 ( -0.3)  ok
  runs[20] knife greedy           24.4-> 24.7 ( +0.3)   44.9-> 44.9 ( +0.0)  ok
  runs[22] smg-nomed greedy       94.7-> 94.4 ( -0.3)    2.9->  2.9 ( +0.0)  ok
  runs[23] random (memory carry)  21.1-> 22.1 ( +1.0)   64.5-> 63.9 ( -0.6)  ok
  runs[33] random (intel)         23.0-> 22.0 ( -1.0)   63.9-> 64.2 ( +0.3)  ok
  runs[34] handmade careful intel 47.5-> 46.9 ( -0.6)    7.9->  7.6 ( -0.3)  ok
Sump area mean: cleared 52.51->52.13 (-0.38)  KO 24.31->24.54 (+0.23)  ok (±1.5)

Sump tally per night (12 existing rows): base -> new
  fights            2.468 ->   2.458 (-0.4%)  ok (±5)
  kills             1.979 ->   1.976 (-0.2%)  info
  found_items       6.760 ->   6.712 (-0.7%)  ok (≤+5)
  credits_found   109.958 -> 108.058 (-1.7%)  ok (≤+5)

Pinned rows vs runs[3] (42.4 / 5.8, finds 8.01)
  dry ledge     cleared 53.4  KO 7.2 (+1.4, cap +3)  fights 2.14  finds 7.88 (-0.13)  credits 116.3  ok
  rising water  cleared 54.8  KO 7.8 (+2.0, cap +3)  fights 2.15  finds 7.16 (-0.85)  credits 116.4  ok
  rat warren    cleared 25.2  KO 5.0 (-0.8, cap +5)  fights 2.95  finds 8.64 (+0.63, cap +1.5)  credits 73.5  ok
RESULT: PASS
```

`--runs 4000`, `runs[13]` handmade greedy: cleared 63.6→61.9 (−1.7), KO 20.1→22.8 (+2.7). All other Sump rows at 4000 runs are within ±1.5 pp (`dryrun-run4000.txt` vs `it1/NER-run4000.txt`).

Probe (`dryrun-probe.txt`, tally means per row): on the unpinned Sump rows, `sp_any` is 0.30–0.34 (a set piece reached on ~1/3 of nights; runs that end early never reach it) and `sp_lost` is 0.00. On the intel rows `runs[33]`/`[34]`, `sp_any` is 0.22/0.25 and `sp_lost` is 0.08/0.05: forecasts take the set-piece room. On the pinned rows `runs[39]`/`[40]`/`[41]`, `sp_pin` is 1/2/3 and `sp_kind` = `sp_pin` × `sp_any` (0.97/1.95/2.89), so the pinned piece and only it plays. `nm_used` is 0.67 on the ledge row (its +2 is spent on the next plain floor when one follows, i.e. set_at 2 or 3) and 0.00 on flood/warren.

---

## Rollback Plan

1. Before commit: `git -C <work-root> checkout -- ExpeditionFramework/rules.json ExpeditionFramework/areas.json ExpeditionFramework/kit.json Localization/en.csv Localization/zh.csv sim.json README.md`.
2. After commit: `git -C <work-root> revert --no-edit <code-commit>` (no amend; the hook blocks it). Report to the orchestrator; the iteration fails and goes back to derive.

---

## Notes

### Risks

- The 3–5 pp flag on `runs[13]` (handmade greedy): explained above. It is within ±3 at 4000 runs. A future derive may trim the warren (searches 2→1, or a standoff) if the human wants it flatter.
- `memory.ne_sim_set_piece` ships in game data. It is 0 in play, reset to 0 every night end, and documented in the README as ef-sim only.
- The `next_hot` branch is unexercised in the Sump (A3). The Annex slice will exercise it.

### Split Decision

No split: single scope (NER pack), one coherent slice, 3 steps. The plan exceeds no size heuristic that matters, since the step count is ≤ 5.

### Open Questions

- (none)
