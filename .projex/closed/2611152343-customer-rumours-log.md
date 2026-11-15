# Execution Log: Customer Rumours

> **Status:** Complete
> **Started:** 20261116 06:16
> **Repo Root:** NightExpeditionsReborn (the repo that owns this `.projex/`)
> **Plan File:** .projex/2611152343-customer-rumours-plan.md
> **Parent:** 2611152343-customer-rumours-plan.md
> **Base Branch:** master

## Pre-Check Results
```
PASS  Plan is committed (fc41efc projex(plan): add customer-rumours plan and proposal)
WARN  Working tree has 5 uncommitted change(s)

PRE-CHECK PASSED
```
WARN resolved: the 5 are untracked `.projex/` docs (`2611120214-*-imagine.md` ×4, `2611120240-content-expansion-synthesis-eval.md`), human-owned, named in the plan's Worktree line. Never staged here (explicit-path staging only).

Manual validation: repo ✓ | base `master` ✓ | open questions: none | deps: ZF master f40f653 (registry, optional consumers + providers, small talk), EF main 674f5ed (told slots, verb provider) ✓ | python + dotnet present ✓.

Context refresh (shipped contract re-read before any edit): ZF `README.md` § Small talk from regular customers, § Verb providers, § Story syntax notes; EF `docs/zoh.md`; EF `IntelRoller.CardKey`.
- A1 ✓ `CardKey`: `Bare(id) => id.Substring(id.IndexOf(':') + 1)` on area and pick; slot id as written.
- A6 ✓ `ef-sim.dll` 2026-11-16 05:54, after EF told-slots commit 26f1195 (05:20); V0 lint `--strict` exit 0.
- Drift from plan text (→ Deviations): ZF README says small-talk map keys are quoted and each entry ends with `/exit;`.
- Task tool: none in this environment; steps tracked in this log.

## Steps

### [20261116 06:25] - V0: baseline
**Action:** from EF checkout, EfSim `--no-build`: `git log --oneline -20 | grep -c -i -E 'told|rumour|zoh'`; `lint ../NightExpeditionsReborn --strict` → scratch `before-lint.txt`; `run ../NightExpeditionsReborn --digest` → scratch `before-run.txt`.
**Result:** `5` (≥ 2) | lint exit 0, last line `lint night_expeditions_reborn: 0 error(s), 0 warning(s)` | run exit 0, 138 lines.
**Status:** Success

### [20261116 06:30] - Step 1: `told: true` on the five template slots
**Action:** `ExpeditionFramework/areas.json`: `"told": true` added to `word_security`, `word_black`, `word_lower`, `boss`, `rooms` in `templates.night_area.intel`; slot-order comment extended with the plan's sentence (wrapped to the block's width). CRLF kept.
**Result:** V1 `5`, `5`, only `areas.json:5` ✓ | V2 lint exit 0, `cmp` 0 ✓ | V3 run exit 0, `cmp` 0 ✓. Diff: 9 insertions, 6 deletions, one file.
**Status:** Success

### [20261116 06:36] - Step 2: `Stories/main.zoh` + csproj install copy
**Action:** new `Stories/main.zoh` (LF): header, `/ps.entry` preamble, `@schedule` → `/exit;`, three `@smalltalk_*` entries (`/ef.rumour key: "rumour_{area}_{slot}_{pick}"; -> *rumour;` → `/if *rumour, is: ?, /exit;;` → lead-in → `/converse *rumour;` → `/exit;`). `NightExpeditionsReborn.csproj` `InstallMod`: `<Stories Include="Stories\*.zoh" />` + `<Copy SourceFiles="@(Stories)" DestinationFolder="$(InstallDir)Stories\" />`. Written against the shipped ZF README / EF `docs/zoh.md`, then played offline: a scratch test assembly (outside every repo) compiling ZF's `api`, `vendor`, `src/Core`, `src/Scene`, `tests/Harness/StoryHarness.cs` plus a stand-in `ef.rumour` provider, run on ZF's built `MonoHost core` (no game, no Unity).
**Result:** four differences from the plan's literal story, all logged under Deviations: quoted map keys | closing `/exit;` per entry | `scenes: [];` (A3 false) | `required_verbs: ["ps.entry"]` (listing `ef.rumour` fails the load without the provider).
Offline play, final story: header reads `uses` = expedition_framework, small talk 60 at arrive/done/dismiss, 0 warnings | schedule pass: nothing queued, 0 warnings, `/ef.rumour` not called | each moment with a key returned: talked, lines = lead-in then the rumour line (then the vanilla page for arrive/done; customer leaves for dismiss), `/ef.rumour` called exactly once with the literal template `rumour_{area}_{slot}_{pick}` (A2 ✓ braces are plain text), `call.Scene` = entry name, 0 warnings | each moment with nothing returned: no line, 0 warnings (A5 ✓ `is: ?`) | provider absent: story loads, no line, one `unknown_verb … the call is skipped` warning. Only failures at this point: the text keys, not written until Step 3.
V4 (greps adjusted to the shipped forms, see Deviations): `1 1 1 1 3 3 3 3 1 4 0 0` ✓ (uses | smalltalk | required_verbs | scenes | entries | rumour calls | declines | lead-ins | schedule | `/exit;` lines | `"*"` in required_verbs | `ef.tell`). V5: `1`, `1`, `0` ✓.
**Status:** Success

### [20261116 06:42] - Step 3: rumour text (en + zh) and `tools/rumour_keys.py`
**Action:** appended the `# Customer rumours` section (comment line + 3 lead-ins + 40 card lines, the plan's key list and order) to `Localization/en.csv` and `zh.csv` (CRLF kept, no blank line, as the files' other sections); new `tools/rumour_keys.py` as the plan gives it. en wording: the plan's drafts, with three kinds of change (below). zh: written in the file's own voice from its `ne_forecast_*` / `_rumor` lines and its names (集水坑, 九号附楼, 铸造厂, 泵站看守 …), not carried word for word.
en wording changes from the drafts: boss lines say "the last room" (the card's own title: "Holding the last room") instead of "the bottom of the Sump" / "the top of Annex Nine" / "the Foundry floor", which claim a geography the pack does not state | bosses by their display names in the file (`Furnace Foreman`, `Slag Hound pack leader` → "the slag hounds' pack leader") | one opener for the three peddler lines ("Night traders know you pay"), and the arrival lead-in reworded.
**Result:** V6 `rumour keys: 40 cards + 3 lead-ins, missing: 0`, exit 0 ✓ (keys derived by the script from `areas.json`, not from the list; areas `ne_annex ne_foundry ne_sump`). Script reads `told`: with `rooms` untold in memory it expects 17 keys; a pool entry added in memory is reported as `rumour_ne_sump_rooms_newroom`.
V7 `0` (en/zh key sets equal) | `43`, `43` | section comment 1 per file | 0 en lines breaking the rules, 0 zh lines with `"` or `$` | 964 lines each (920 + 44) | no duplicate key. Longest en text 105 characters (≤ 120).
V2 again: lint `--strict` exit 0, `cmp` 0 ✓.
Offline play with the real csv files, en and zh: 66 checks pass, 0 fail (`RESULT: PASS`): every moment plays lead-in + rumour with no missing key, and each of the 40 card keys plays as its csv line with 0 warnings.
**Status:** Success

### [20261116 06:45] - Step 4: README
**Action:** `README.md`: Files row for `Stories/main.zoh`; new `## Customer rumours` section between "The city hears" and "Set pieces" (the plan's text); Testing: the `tools/rumour_keys.py` sentence after the `matched.py` commands. One sentence differs from the plan's text: "Neither framework is a prerequisite for this" → "ZoH Framework is not a prerequisite of this mod" (`manifest.xml` does list `expedition_framework`).
**Result:** V8 `1`, `2`, `2`, `1` ✓. 21 insertions, CRLF kept.
**Status:** Success

### [20261116 06:48] - Completion: full verification, reviews, cleanup
**Action:** re-ran the deterministic suite on the final branch; scratch build for C4; spec and quality review; cleanup.
**Result:**
- V1 `5`, `5`, only `areas.json` ✓ | V2 lint `--strict` exit 0, text identical ✓ | V3 `run --digest` exit 0, output identical (138 lines) ✓ | V4 (shipped forms) ✓ | V5 ✓ | V6 `40 cards + 3 lead-ins, missing: 0` ✓ | V7 ✓ | V8 ✓ | V9 `0`; `Stories/main.zoh` and `tools/rumour_keys.py` 0 hits ✓ | V10 exactly the 7 planned files ✓. V9/V10 diffed against `master`, since each step is committed.
- C4, beyond V5's grep: `dotnet build NightExpeditionsReborn.csproj -c Release --artifacts-path <scratch> -p:InstallDir=<scratch>/install/` (bin, obj and install all in the scratch dir; the plan's "no csproj build" guards the live `Mods/` folder, which this never targets). 0 warnings, 0 errors; `install/Stories/main.zoh` present and byte-identical to the repo's; live `Mods/NightExpeditionsReborn` unchanged (same timestamps, no `Stories/`).
- Criteria: C1 ✓ (V1, V2) | C2 ✓ in the shipped forms (Deviations 1-4; V4 + offline play) | C3 ✓ (V6, V7) | C4 ✓ (V5 + scratch build) | C5 ✓ (V3) | C6 ✓ (V8) | C8 ✓ (V9; story comments name what they reject) | C7 and J1-J9: the user's, in game. Not run here.
- Spec review against shipped ZF README § Small talk / § Verb providers / § Story syntax notes and EF `docs/zoh.md` § The verbs / § The text keys: header keys, entry names, `/exit;` terminators, `is: ?`, `key:` template placeholders, `uses:` — met. Story line endings: LF in the repo, CRLF on a Windows checkout, the same as the Mrs Halloran story that plays in the game.
- Quality review: no edit under `src/`, `manifest.xml`, `sim.json`; no stray files (`python -B` used for the in-memory script check, no `__pycache__`); working tree clean apart from the human's 5 untracked docs.
- Cleanup: nothing started that outlives the run. Scratch dir (baselines, offline story check project, scratch build) left in place outside the repos for the orchestrator.
**Status:** Success

## Deviations

1. **Small-talk header map keys quoted** — plan: `smalltalk: { chance: 60, at: [...] };`. Shipped ZF README § Small talk: map keys are values, bare keys fail the story load (`invalid_syntax`). Written: `smalltalk: { "chance": 60, "at": ["arrive", "done", "dismiss"] };`. V4's second grep follows.
2. **Each `@smalltalk_*` entry ends with `/exit;`** — plan's entries had no terminator. Shipped ZF README: a label does not end the script, the talk runs on into what follows. Without it `@smalltalk_arrive` would run into `@smalltalk_done` and `@smalltalk_dismiss`: three lead-ins and up to three cards told in one talk. Offline play confirms one `/ef.rumour` call per talk. V4 adds a `^/exit;$` count (4).
3. **`scenes: [];` in the header** — plan omitted it (A3: no warning without the key). A3 is false for the schedule pass: ZF `ScenePump.ReadScenes` warns `story header has no scenes: [...] list, so it has no customers` on every day's schedule run. The plan's own A3 fallback applied; offline schedule pass then has 0 warnings. J1's expected log line (`0 scenes`) is unchanged.
4. **`required_verbs: ["ps.entry"]`, not `["ps.entry", "ef.rumour"]`** — plan C2/V4 and EF `docs/zoh.md` list `ef.rumour`, both expecting a missing provider to skip the line only. Shipped ZF: a listed verb is required; without the provider the load fails (`Story load failed (BadStory): missing_required_verb: Required verb not available: /ef.rumour`, seen offline, once per talk attempt). ZF's own optional-provider fixture lists `ps.entry` only. Left out, the story loads and `/ef.rumour` is a skipped line (`unknown_verb`), `*rumour` stays nothing, the entry declines: the degrade the plan's Constraints ask for. Cost: a misspelled `ef.rumour` is a skipped line rather than a load error; the offline play and J1/J2 cover it. C2's header text is met in this form.
5. **V4 `"*"` grep narrowed** to `^required_verbs:.*"\*"` — the story's comment names `"*"` as the rejected alternative (Source Hygiene: rationale names what it rejects), so a whole-file count is no longer 0.

## Issues Encountered

- The session's file hooks cut reads of large files, so `areas.json`, the csv files and `README.md` were edited by exact-anchor substitution from a scratch script (each anchor must match once; CRLF kept) instead of the editor tool. No effect on content.
- EF `docs/zoh.md` (read-only here) shows `smalltalk: { chance: 20, at: ["arrive"] };` with bare keys, entries without `/exit;`, and `required_verbs: ["ps.entry", "ef.rumour"]` with the claim that a missing provider only skips lines. All three differ from shipped ZF behaviour (deviations 1, 2, 4). Reported to the orchestrator; not patched from this plan.

## User Interventions
