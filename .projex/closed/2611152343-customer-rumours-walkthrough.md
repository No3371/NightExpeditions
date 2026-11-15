# Walkthrough: Customer Rumours

> **Execution Date:** 2026-11-16
> **Completed By:** Claude Fable 5.2 (executor agent; close agent wrote this record)
> **Source Plan:** 2611152343-customer-rumours-plan.md
> **Parent:** 2611152343-customer-rumours-plan.md
> **Log:** 2611152343-customer-rumours-log.md
> **Duration:** ~35 min (06:16 → 06:48, log timestamps)
> **Result:** Success — offline criteria met; in-game criteria (C7, J1-J9) not run, the user's

---

## Summary

NER's five intel slots are `told`, a new `Stories/main.zoh` hands one card to a regular customer's small talk through EF's `/ef.rumour`, and 43 rumour lines exist in en and zh. Data only: no C#, no manifest change, no ZF prerequisite. Four story forms differ from the plan's literal text because shipped ZF behaves differently from what the plan assumed (Deviations 1-4). Nothing was run in the game.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| `told: true` on all five `night_area` intel slots | Complete | lint and sim digest identical before/after |
| `Stories/main.zoh` with three small-talk entries | Complete | shipped forms differ from plan text (Dev 1-4) |
| Story installed by the build | Complete | csproj `InstallMod` copies `Stories\*.zoh`; scratch build confirms |
| Rumour lines en + zh, key check tool | Complete | 40 cards + 3 lead-ins per language, `missing: 0` |
| README section | Complete | one sentence corrected (Dev 6) |
| Told in game with ZF, rolled without | Not verified | C7: needs the running game |

---

## Execution Detail

> Derived from `git diff master..projex/2611152343-customer-rumours` and the execution log. Differences from plan called out.

### V0: baseline

**Actual:** from the EF checkout, EfSim `--no-build`: lint `--strict` exit 0 (`0 error(s), 0 warning(s)`), `run --digest` exit 0 (138 lines), both saved to scratch. EF log shows 5 told/rumour/zoh commits (≥ 2). Deps at ZF master f40f653, EF main 674f5ed.

**Deviation:** None.

### Step 1: `told: true` on the five slots

**Planned:** `"told": true` on `word_security`, `word_black`, `word_lower`, `boss`, `rooms`; comment sentence.

**Actual:** as planned. Commit 0eb55cf.

**Deviation:** None.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/areas.json` | Modified | Yes | :145-148 comment extended (+3 lines); :151, :155, :159, :163, :168 one slot line each gains `"told": true`. +9 −6 |

**Verification:** V1 `5`, `5`, only `areas.json` | V2 lint exit 0, `cmp` 0 | V3 digest exit 0, `cmp` 0.

### Step 2: story + install copy

**Planned:** header `uses` / `smalltalk: { chance: 60, at: [...] }` / `required_verbs: ["ps.entry", "ef.rumour"]`; `@schedule` that exits; three entries: `/ef.rumour` → decline on `?` → lead-in → rumour line. csproj copy of `Stories\*.zoh`.

**Actual:** commit aa1290d. Story written against shipped ZF `README.md` and EF `docs/zoh.md`, then played offline on a scratch test assembly (ZF `api`, `vendor`, `src/Core`, `src/Scene`, `StoryHarness.cs`, stand-in `ef.rumour` provider) on ZF's `MonoHost core`. Header as shipped:

```zoh
scenes: [];
uses: ["expedition_framework"];
smalltalk: { "chance": 60, "at": ["arrive", "done", "dismiss"] };
required_verbs: ["ps.entry"];
```

Each entry: `/ef.rumour key: "rumour_{area}_{slot}_{pick}"; -> *rumour;` → `/if *rumour, is: ?, /exit;;` → `/converse "rumour_lead_<moment>";` → `/converse *rumour;` → `/exit;`.

**Deviation:** four, all forced by shipped ZF behaviour: Dev 1 (quoted map keys), 2 (`/exit;` per entry), 3 (`scenes: [];`), 4 (`ef.rumour` not in `required_verbs`). V4 greps adjusted to the shipped forms (Dev 5).

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `Stories/main.zoh` | Created | Yes | 48 lines, LF |
| `NightExpeditionsReborn.csproj` | Modified | Yes | :24 `<Stories Include="Stories\*.zoh" />`; :27 `<Copy SourceFiles="@(Stories)" DestinationFolder="$(InstallDir)Stories\" />` |

**Verification:** offline play: story loads with 0 warnings; schedule pass queues nothing; each moment with a key plays lead-in + rumour line with exactly one `/ef.rumour` call carrying the literal template; each moment with nothing returned says nothing; provider absent → story loads, no line, one `unknown_verb … the call is skipped` warning. V4 (shipped forms) `1 1 1 1 3 3 3 3 1 4 0 0` | V5 `1`, `1`, `0`.

### Step 3: rumour text + `tools/rumour_keys.py`

**Planned:** `# Customer rumours` section with 3 lead-ins + 40 card lines in both csv files; the key-check script.

**Actual:** commit c93740f. Keys and order as planned. en wording: the plan's drafts with three kinds of change (Dev 7). zh written in the file's existing voice and names, not translated word for word.

**Deviation:** en wording only (Dev 7).

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `Localization/en.csv` | Modified | Yes | :921-964 appended, +44 (comment + 43 keys) |
| `Localization/zh.csv` | Modified | Yes | :921-964 appended, +44 |
| `tools/rumour_keys.py` | Created | Yes | 58 lines; derives keys from `areas.json` told slots × pools |

**Verification:** V6 `rumour keys: 40 cards + 3 lead-ins, missing: 0`, exit 0 | V7 en/zh key diff `0`, `43` / `43`, one section comment per file, 0 rule-breaking lines; longest en line 105 chars | offline play against the real csv files, en and zh: 66 checks pass, 0 fail.

### Step 4: README

**Planned:** Files row, `## Customer rumours` section, Testing sentence.

**Actual:** commit 23b9650. As planned except one sentence (Dev 6).

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `README.md` | Modified | Yes | :23 Files row; :214-230 new section; :317-319 Testing sentence. +21 |

**Verification:** V8 `1`, `2`, `2`, `1`.

### Completion

Commit 58e93dd (plan status, log). Full suite re-run on the final branch: V1-V10 pass (V9/V10 diffed against `master`, since each step is committed). Scratch build for C4 (Dev 8).

---

## Complete Change Log

> **Derived from:** `git diff --stat master..projex/2611152343-customer-rumours` (`.projex/` docs excluded below)

### Files Created
| File | Purpose | Lines | In Plan? |
|------|---------|-------|----------|
| `Stories/main.zoh` | small-talk story: three moments, one rumour each | 48 | Yes |
| `tools/rumour_keys.py` | lists told cards with no rumour line in en or zh | 58 | Yes |

### Files Modified
| File | Changes | Lines Affected | In Plan? |
|------|---------|----------------|----------|
| `ExpeditionFramework/areas.json` | `told: true` ×5, comment | :145-168, +9 −6 | Yes |
| `Localization/en.csv` | Customer rumours section | :921-964, +44 | Yes |
| `Localization/zh.csv` | Customer rumours section | :921-964, +44 | Yes |
| `NightExpeditionsReborn.csproj` | install copies `Stories\*.zoh` | :24, :27, +2 | Yes |
| `README.md` | Files row, section, Testing sentence | :23, :214-230, :317-319, +21 | Yes |

### Files Deleted
None.

### Planned But Not Changed
None. `src/`, `manifest.xml`, `sim.json` untouched, as the plan requires.

---

## Success Criteria Verification

Executor results from the log; lines marked "close re-run" were run again at close on the branch tip.

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| C1 five told slots, lint identical | V1, V2 | Pass | `5`, `5`; lint exit 0, `cmp` 0. Close re-run: `grep -c '"told": true'` → `5` |
| C2 story as specified | V4 (shipped forms), offline play | Pass in the shipped forms | header and entries differ from C2's literal text per Dev 1-4; the orchestrator accepted these |
| C3 43 keys en + zh | V6, V7 | Pass | Close re-run: `rumour keys: 40 cards + 3 lead-ins, missing: 0`, exit 0; key diff `0`; `43` / `43` |
| C4 build installs the story | V5 + scratch build | Pass | csproj :24, :27; scratch `install/Stories/main.zoh` byte-identical to the repo's |
| C5 sim digest identical | V3 | Pass | `cmp` 0, 138 lines |
| C6 README | V8 | Pass | `1`, `2`, `2`, `1`; prose match to behaviour (J9) not checked |
| C7 told with ZF, rolled without | J2, J5 | **Not verified** | needs the running game; the user's |
| C8 source hygiene | V9 | Pass | Close re-run: `0` hits in added lines |
| Scope | V10 | Pass | Close re-run: exactly the 7 planned files |

**Overall:** 7/8 criteria passed offline; C7 open. J1-J9 not run.

### In-game checks still open (user)

EF and ZF built from their merged plans, NER installed by `dotnet build -c Release` with the game closed.

| Check | Do | Expect |
|---|---|---|
| J1 | Load the game, read the ZF log; `log state` | `Story mod night_expeditions_reborn: 0 scenes, uses: expedition_framework, C# verbs: ef.rumour, ef.tell`; no `invalid_syntax` / `missing_required_verb` / small-talk warning; NER at 60% at arrive/done/dismiss |
| J2 | New day, open the map, then serve regular customers | no NER cards at the roll; a talking customer says the moment's lead-in, then one rumour line (no raw key); the matching card is then on that area's map card; once the day's budget / `intel_max` is spent, further talkers say nothing |
| J3 | Play a few days | all three moments seen: arrive (before the opening line), done (after the deal, before the goodbye), dismiss (on the press, then the customer leaves) |
| J4 | Set reputation by debug | Annex sweep line only at security ≤ -50; peddler line only at black market ≥ 50; Sump stranger line only at lower ≥ 50 |
| J5 | Disable ZF, same save, new day | cards appear at the roll as before; no ZF log line; Mods menu lists only Expedition Framework under NER |
| J6 | Fresh save, only the Sump unlocked | rumours never name Annex Nine or the Foundry (a failure is EF's) |
| J7 | Count cards per day over ~5 days | near the pre-ZF count (Sump ≤ 2, others ≤ 3); far fewer → raise `chance`; every customer talks → lower it |
| J8 | Read the lines in both languages | zh in the file's voice; en hearsay, names the destination, no mechanics |
| J9 | Read the README section against J1-J5 | prose matches behaviour |

---

## Deviations from Plan

### Deviation 1: small-talk map keys quoted
- **Planned:** `smalltalk: { chance: 60, at: [...] };`
- **Actual:** `smalltalk: { "chance": 60, "at": ["arrive", "done", "dismiss"] };`
- **Reason:** shipped ZF: map keys are values; bare keys fail the load (`invalid_syntax`).
- **Impact:** none on behaviour.

### Deviation 2: `/exit;` ends each entry
- **Planned:** entries with no terminator.
- **Actual:** each `@smalltalk_*` ends with `/exit;`.
- **Reason:** a label does not end a ZoH script; without it `@smalltalk_arrive` runs on into the next two entries and tells up to three cards in one talk.
- **Impact:** one `/ef.rumour` call per talk, confirmed offline.

### Deviation 3: `scenes: [];` in the header
- **Planned:** key omitted (assumption A3: no warning).
- **Actual:** `scenes: [];`
- **Reason:** A3 false: ZF `ScenePump.ReadScenes` warns `story header has no scenes: [...] list, so it has no customers` at every schedule run. The plan's own A3 fallback.
- **Impact:** 0 warnings on the schedule pass; J1's expected line unchanged.

### Deviation 4: `ef.rumour` left out of `required_verbs`
- **Planned:** `required_verbs: ["ps.entry", "ef.rumour"];` (C2, V4, EF `docs/zoh.md`), expecting a missing provider to skip the line.
- **Actual:** `required_verbs: ["ps.entry"];`
- **Reason:** in shipped ZF a listed verb is required: without the provider the load fails (`Story load failed (BadStory): missing_required_verb: Required verb not available: /ef.rumour`). Left out, the call is skipped and the entry declines, which is the degrade the plan's Constraints ask for.
- **Impact:** a misspelled `ef.rumour` is a skipped line with an `unknown_verb` warning, not a load error. Offline play and J1/J2 cover it.
- **Recommendation:** the user's call; the orchestrator surfaces it.

### Deviation 5: V4 greps follow the shipped forms
- `"*"` count narrowed to the `required_verbs` line (the story's comment names `"*"` as the rejected option); a `^/exit;$` count (4) added.

### Deviation 6: README sentence corrected
- **Planned:** "Neither framework is a prerequisite for this".
- **Actual:** "ZoH Framework is not a prerequisite of this mod".
- **Reason:** `manifest.xml` lists `expedition_framework` as a prerequisite; the planned sentence was false.

### Deviation 7: English lines reworded
- Boss lines say "the last room" (the card's own title) instead of "the bottom of the Sump" / "the top of Annex Nine" / "the Foundry floor", which claim a geography the pack does not state.
- Bosses by their display names in the file; one opener for the three peddler lines; arrival lead-in reworded.

### Deviation 8: csproj built to a scratch dir
- **Planned:** never build NER's csproj during execution (it installs into the live `Mods/`).
- **Actual:** `dotnet build NightExpeditionsReborn.csproj -c Release --artifacts-path <scratch> -p:InstallDir=<scratch>/install/`; 0 warnings, 0 errors.
- **Reason:** proves C4 beyond a grep. The rule guards the live folder, which this never targets; live `Mods/NightExpeditionsReborn` timestamps unchanged.

---

## Issues Encountered

### Issue 1: EF `docs/zoh.md` disagrees with shipped ZF
- **Description:** it shows bare small-talk map keys, entries without `/exit;`, and `ef.rumour` in `required_verbs` with the claim that a missing provider only skips lines.
- **Severity:** Medium (a pack author copying the example gets a story that fails to load or tells three cards per talk).
- **Resolution:** not patched here (other repo, out of scope). Reported to the orchestrator.

### Issue 2: file hooks cut large reads
- **Description:** the session's hooks truncate reads of large files.
- **Severity:** Low.
- **Resolution:** `areas.json`, csv files and README edited by exact-anchor substitution from a scratch script (anchor must match once; CRLF kept).

---

## Key Insights

**Rationale promoted:** `Stories/main.zoh` comments (why `scenes: []`, why `ef.rumour` is not required, why each entry exits, why the key names area + slot + pick); `README.md` § Customer rumours.

### Lessons Learned

1. **Play the story offline before trusting a planned syntax**
   - Context: four of the plan's story forms were wrong against shipped ZF.
   - Insight: plans written against sibling plans, not shipped code, drift. The offline harness caught all four with no game.
   - Application: for ZoH stories, build the ZF harness check into the plan's deterministic suite.

2. **`required_verbs` is a hard gate**
   - Insight: an optional provider's verb must stay out of the list; listing it turns "degrade" into "fail to load".

### Gotchas / Pitfalls

1. **Labels do not end a ZoH script** — entries fall through into the next label without `/exit;`.
2. **A story with no customers still needs `scenes: [];`** — or ZF warns at every schedule run.
3. **Small-talk map keys are values** — quote them.

### Technical Insights

- `--artifacts-path` + `-p:InstallDir=` gives a full NER build and install with nothing written under the game folder.
- Lint cannot check templated text keys; `tools/rumour_keys.py` does, from `areas.json`.

---

## Recommendations

### Immediate Follow-ups
- [ ] User: run J1-J9 (table above) after the whole set lands.
- [ ] User: confirm or reverse leaving `ef.rumour` out of `required_verbs` (Dev 4).
- [ ] EF: correct `docs/zoh.md` (Issue 1).

### Future Considerations
- `chance: 60` is a first guess; J7 tunes it.
- `/ef.tell` (reserve, then show on a choice) stays out of scope.

### Plan Improvements
- Write the story against shipped framework docs, or state that every form is provisional until the frameworks land.
- Add the offline story play to the deterministic suite.

---

## Related Projex Updates

| Document | Update |
|----------|--------|
| 2611152343-customer-rumours-plan.md | Complete; walkthrough + log linked; moved to closed |
| 2611152343-customer-rumours-log.md | Complete; moved to closed |
| 2611152305-customer-rumours-proposal.md | its only plan; walkthrough linked; moved to closed |

### New Projex Suggested
| Type | Description |
|------|-------------|
| Patch (EF) | fix the three wrong forms in `docs/zoh.md` |

---

## Appendix

### References
- Execution commits (squashed at close): 0eb55cf step 1 | aa1290d step 2 | c93740f step 3 | 23b9650 step 4 | 58e93dd complete
- Deps: ZF master f40f653 | EF main 674f5ed
