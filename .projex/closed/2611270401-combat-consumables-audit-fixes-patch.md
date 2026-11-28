# Patch: Combat consumables audit fixes

> **Status:** Complete
> **Author:** Claude Opus 5.5 (patch subagent, depth 1)
> **Parent:** 2611270345-combat-consumables-execution-audit.md
> **Related Projex:** 2611270345-combat-consumables-execution-audit.md | 2611270222-combat-consumables-plan.md | 2611270222-combat-consumables-log.md
> **Directive:** Fix the execution audit's Significant finding (`ne_numb_soak` wording) and its player-text, rationale-comment and cosmetic-doc Minor findings.
> **Source Plan:** Direct (revision feedback from 2611270345-combat-consumables-execution-audit.md § Findings)
> **Result:** Success

---

## Summary

After Step 6 tuning cut the painkiller to 1 point a blow, and with the white stim and black injector clearing a fixed set of
statuses, four player lines said more than the code does. This patch rewords them in en/jp/zh, aligns the two doc rows
that repeated the claims, adds the three missing rationale comments the audit named, and fixes two doc typesetting nits.
Text and comments only. No behaviour changed, so the tuned balance band from the plan still holds.

Behaviour change considered and rejected: making the white stim also clear Wired. The eval (§ A3 table) designed the
antidote to clear exactly Numb, High and Bad trip. Changing it would move doser rows 57–59 and send the 4000-run band
back for retuning, while the text fix costs nothing. The exemption now has its reason in a comment.

---

## Changes

### Player text (localization)

**Files:** `Localization/en.csv`, `Localization/jp.csv`, `Localization/zh.csv`
**Change Type:** Modified (same 4 lines in each, 984 / 997 / 999 / 1003; all three files still 1024 lines, line-aligned)
**What Changed:**
- `ne_numb_soak` (984): en "The pills swallow most of it." → "The pills take the edge off."; jp 「痛みの大半を飲み込んだ」 → 「痛みを少し和らげた」; zh 「吞掉了大半痛楚」 → 「压下了一点痛楚」. "Only {0} gets through" kept.
- `ne_action_inject_adrenal_info` (997): "Washes out other drugs" → "Washes out painkillers and dust" (jp 「鎮痛剤と粉の効き目を洗い流す」, zh 「会冲掉止痛药和粉末的药效」).
- `ne_action_crack_salts_info` (999): "the next blow that would drop you leaves you standing" → "until you move on, the next thing that would drop you leaves you standing" (jp 「この部屋を出るまで、次に倒れるはずの痛手を…」, zh 「离开这个房间前，下一次本该放倒你的伤害…」). This covers bleeding ticks and traps and says when it lapses.
- `ne_action_inject_cleanser_info` (1003): "clears sickness and drugs" → "clears sickness, shakes, a crash, a bad trip and painkillers" (jp/zh list the same five, using each locale's existing status names).

**Why:** the user constraint says player text states current behaviour only. Numb removes 1 point. The white stim leaves Wired. The cleanser leaves Wired, High and Surge. The Alert save covers any hurt and ends on leaving the room.

### Doc rows that repeated the claims

**Files:** `docs/extending.md` (line 93), `docs/consumables.md` (line 31)
**Change Type:** Modified
**What Changed:**
- `extending.md` `cleanser` row: "Clears bleeding, sickness and drugs" → "Stops bleeding; clears sickness, shakes, a crash, numb and a bad trip".
- `consumables.md` salts row: "the next hit that would knock you out" → "the next hit, bleeding tick or trap that would knock you out", matching the page's own "knockout save" rule.

**Why:** these rows made the same overstatement as the player lines.

### Rationale comments (audit Rule 6 gaps)

**File:** `ExpeditionFramework/consumables.json` (JSONC `//` comments above each action, NE's existing form)
**Change Type:** Modified
**What Changed:**
- `inject_adrenal` (lines 91–93): names what it washes out (painkiller, dust) and why caffeine's Wired stays: in the game it is Naloxgone, an antidote, and an antidote has nothing to undo in a plain stimulant.
- `crack_salts` (lines 111–112): fights only, because the game's salts answer someone already going down. It can't be cracked at the door to cover a whole room in advance.
- `throw_nightmare` (lines 128–129): the boss DC 11 is the same roll a boss makes against a flashbang (`combat.json`).

**Why:** the audit found these choices non-obvious and without a reason. The comments wrap at 120 columns like their neighbours.

### Cosmetic docs

**Files:** `docs/testing.md` (lines 45–46), `docs/balance.md` (line 47)
**Change Type:** Modified
**What Changed:** rewrapped the 154-character tally line. Removed the double blank line before `## Combat consumables`.

---

## Verification

**Method:** the executor's pinned ef-sim (`<scratch>/cc/ef-pin`, built from EF `d3b87048`), against the Step 1 baseline captures in `<scratch>/cc/`. Commands are the plan's V2/V3/V4/V9/V17.

**Result:**
```
lint: exit 0; diff base-lint.txt p-lint2.txt → exit 0 (lint night_expeditions: 0 error(s), 31 warning(s))   [re-run after final comment wrap]
rumour_keys: diff base-rk.txt → exit 0          zoh_members: diff base-zm.txt → exit 0
run --digest --tally (2000/row, 131 s): exit 0; "ef-sim night_expeditions: all checks passed" count 1
matched.py vs base-2000: existing table rows identical: 57/57; existing digest lines identical: 57/57;
  gate: matched Foundry KO - Annex KO = +4.02 pp, bar +3.0: PASS (exit 0)
vs executor's final.txt: only the 3 'digest runs[57..59]' lines differ; every table and tally line is identical
CSV alignment: 1024 lines each; ne_numb_soak / _inject_adrenal_info / _crack_salts_info / _inject_cleanser_info on 984/997/999/1003 in all three
```
Rows 57–59 change their digests as expected: ef-sim's digest hashes the night-log text (`KitBridge`: "Every night-log line … the run digest hashes them"), and those rows print the reworded `ne_numb_soak` line. Their KO/clear numbers and tallies did not change, so the `docs/balance.md` table still holds. No repo file records the old 57–59 digests.

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611270345-combat-consumables-execution-audit.md | Parent (findings source) | Committed alongside this doc, unchanged. Findings addressed: Significant `ne_numb_soak`; Minor white-stim, cleanser and salts wording; Rule 6 gaps; testing.md and balance.md cosmetics. Condition 1 met. Condition 2 (landing commit trailer order) is left to close |
| 2611270222-combat-consumables-plan.md | Executed plan | None. The stale Related Projex line (EF gap plan) is out of scope and left to close |

---

## Notes

- Not addressed, out of scope by directive: no sim row exercises the once-a-night salts guard. The cosmetic case where
  `ne_numb_soak` prints the pre-save number when Numb and Alert fire on the same blow is also left. It is a code-order
  change in `rules.json` `hurt`, not a doc item.
- Close should use the new digests for rows 57–59 (from `<scratch>/cc/p-2000.txt`) if it compares against the executor's `final.txt`.
- Files were edited with byte-exact Python replacers (`<scratch>/cc/patch_edits.py`, `patch_edits2.py`). Each fails on 0 or more than 1 matches and keeps CRLF, because context-mode hooks the REPL file reader on large files.
