# Review: area lockdown content plan

> **Status:** Complete
> **Reviewer:** Claude Opus 5.5 (review-projex subagent)
> **Parent:** 2611300344-area-lockdown-content-plan.md
> **Targets:** 1 | **Related Projex:** 2611300344-area-lockdown-content-plan.md | 2611300313-area-lockdowns-plan.md (ExpeditionFramework, upstream, Ready, not executed) | 2611300321-area-lockdowns-plan-review.md (ExpeditionFramework) | 2611300245-area-lockdown-ground-truth-explore.md (ExpeditionFramework) | 2611300248-night-desk-news-links-imagine.md | 2611300305-trade-tools-keys-plan.md (executing) | 2611300304-trade-eye-first-three-plan.md | 2611300304-trade-eye-other-six-plan.md | 2611300304-trade-deal-plan.md

---

## Summary

Deep pre-execution review of the NE plan that makes NE the first consumer of EF area lockdowns. The mechanics hold. Every anchor resolves on NE `master` `d0e10af`, and none of them is touched by the four trade plans or by the trade-tools-keys branch so far (`d43ed03`). The counter follows NE's three kill sites, and the hook order, rep timing, intel `when` skip, `rumour_keys.py` key rule and ef-sim row shapes all match source and the EF plan. Two cheap must-fixes are in the verification, not the design: one wrong expected count (V8), and no re-baseline when `master` moves under the branch. The real issue is the **weight**. The plan measures an inquiry on about half of armed Annex nights, so the Annex is open about one day in two. Wrecking machines also triggers it for the non-lethal style, and one Annex boss in three triggers it on every clear. That is a rotation cooldown on NE's only tier-1 area, not a rare consequence. The machines-count rule it rests on was never the human's call. The user should choose before execution. Asking costs no time, because the EF lockdowns plan must execute first.

**Verdict counts:** Valid: 0 | Revise: 1 | Expand: 0 | Archive: 0 | Abandon: 0
**Ripple:** contained. No referrer outside the review itself (EF's plan names the NE plan only as "NE area-lockdown content plan", without a filename).

---

## Targets

| # | Document | Type | Age | Tier | Verdict | Note |
|---|----------|------|-----|------|---------|------|
| 1 | 2611300344-area-lockdown-content-plan.md | Plan (Ready) | 0 days | Deep | Revise | Mechanics and anchors sound. Two cheap verification must-fixes. The design weight is a user question to settle before execute |

---

## 2611300344-area-lockdown-content-plan.md

> **Verdict:** Revise

**Recon (independent, before reading the plan):**
- **NE `master` `d0e10af`:**
  - `areas.json`: Annex (`ne_annex`, `unlocked_by: ne_sump`, `loot_tier` 1, no `on`) gates the Foundry (`unlocked_by: ne_annex`). The template `night_area` declares no `on`; the only area `on` is the Commissary's (`areas.json:323-336`).
  - Annex fights: `enforcer_annex` (depth ≥ 3), `enforcer_looter` (≥ 5), `riot_frame` (weight 10, Annex only), plus `drone`, `looter`, `looter_drone` (`areas.json:105-110`). Bosses: `ne_enemy_lockdown`, `ne_enemy_riot_captain`, `ne_enemy_drone_swarm`. Branch elite: `ne_enemy_sergeant`.
  - No `security` tag and no `#security` read anywhere in NE, ButcherHunt (BH) or EF samples.
- **Kill sites:** `combat.json:443-457` (soft human non-boss non-rival → `subdued`; else `run.kills`, `run.kills_human`, drop); `events.json:317-321` (`surrender.finish`) and `:361-365` (`subdued.finish_off`). Each loop has the same two-line `kills`/`kills_human` pair before `bind`.
- **Security rep today:** `kit.json:370` `rep_book` security on `turf_security` (Annex): **+50 for a clear** ("Precinct brass heard somebody swept their old mess out of Annex Nine", `en.csv:934`), +25 for subdued with no human kills, −75 for a loud night (`ledger_noise >= 12`, "got a match on your boot-treads", `en.csv:935`). `rep_book` applies `reputation` at once (`rules.json:503-512`).
- **EF `main` `f144b15`:** game-start reads closed. The area-lockdowns plan is still `Ready`, and its review's M1/L1–L8 are not yet folded in. `ExpeditionRun.Emit` runs kits' hooks, then the area's (`ExpeditionRun.cs:1058-1062`). So an area `run_end` reads standing after the kit's settle.
- **EF plan surfaces NE relies on:** area `lockdowns {title, description, when?}`; effect `lockdown {reason, days, area?}`; read `lockdown(AREA[, REASON])` with `PACK:AREA`; DevTools "lock down … 2 days" writes `until = today + 2`; sim row `lockdowns` presets and `expect.locked`; `needLock` only when the area has lockdowns and the row expects `locked`, has an insert, or rolls intel; the reason `when` is shown "today only" every day it holds (EF review L5).
- **Tools:**
  - `rumour_keys.py` strips whole-line `//` comments and builds `rumour_<area>_<slot id>_<pick from slot.pool>`.
  - `matched.py` with 3 args compares the first `len(ref)` table rows. Every Annex row must be in `PAIRS` or `EXCLUDED`.
- **Text:** ja/zh terms in use: 保安局, 旧保安局, 第9別館, 集水層, 旧鋳造所, 闇商人, 荷台; 安保, 九号附楼, 集水坑, 铸造厂, 夜市小贩/夜市商贩/黑市小贩. **荷車引き and 推车小贩 appear nowhere.**
- **Sibling NE work:**
  - trade-tools-keys branch: `events.json` hunks at 38/276/523 and above 1000, not in 300–370; `kit.json` `head_home` info only; CSVs appended at end of file.
  - deal plan: `round_stop` on the three `pools.events` lines; `kit.json` `run_end`.
  - eye-first-three: `sump_flood`.
  - eye-other-six: snapper tag.
  - None touches the lockdown plan's anchor lines; the Annex `vars` insert and the deal's Annex `events` line are 3 unchanged lines apart.
  - Five old worktree branches (sump-bottled-water, combat-consumables, foundry-modules, two merges) are 0 ahead of `master`: no risk.

**Drift:**

| Assumption/Ref | Then | Now | Impact |
|----------------|------|-----|--------|
| All anchors (kill-site pairs, template `},`/`"areas": {`, Annex `vars` line, Commissary `pools` line and `run_end` tail, `word_lower` slot, `kit.json:291`, `# Customer rumours:`, three rumour lines) | as authored | resolve verbatim on `d0e10af`; untouched by the four trade plans and by the tools-keys branch | None |
| N1 source "Orchestrator (human's list)" | human named the enemies | the human's verbatim request says "security killed" only. The list is the brief's candidate list under "ground truth to find". The EF review (L1) asked that it be carried to this plan as an open lore/design question | Minor in text; it is why the weight question below belongs to the user |
| V8 `run.kills_security` in `areas.json` = 2 | 2 | 3: the Annex `lockdowns` comment of Step 2 (b) says "(run.kills_security, combat.json)" besides the two `when` lines | Minor; a deterministic check fails falsely |
| Base outputs after a rebase | Step 0 base reused | the Risks section re-runs V1–V4 after a rebase on the old base. Trade rows that landed in between are then never digest-compared, and `K` / sorted WARN lines may differ (the trade plans quote edge-space values) | Major for gate reliability (the orchestrator's "trade plans landing first" case); small fix |
| J1 "terms match existing (… 荷車引き … 推车小贩)" | existing | absent; NE renders "cart-runner/night-peddler" as 闇商人 (ja) and 夜市小贩/夜市商贩 (zh) | Minor |
| J2 DevTools "lock down Annex Nine (blackout)" → "(today only)" | today only | the EF DevTools button stores `until = today + 2`, so the card reads "(3 days left)". "Today only" appears only from the live `news(stationWideBlackout)` | Minor |
| EF hook order, rep timing (A3), `RollDay` `when`-before-dice, template `on` merge, `night_log` `color`, `values` in any file, sim `game` `news:ID` | as stated | hold (`ExpeditionRun.cs:1058-1062`; `rules.json:503-512`; `areas.json:184-186`; `kit.json:340`; EF `docs/packs.md` § values; EF `docs/testing.md` row `game`) | None |
| ButcherHunt isolation | BH extends `night_base`, uses NE `fighting` | holds (`hunt.json:44,56,60,69`): only the run var add reaches BH | None |

**Checks:** Validity ✓: the problem is real and the approach rides EF's design. | Accuracy ✗, minor: the V8 count, the N1 attribution, the J1 terms, the J2 blackout expectation. | Completeness ✗, minor: no re-baseline after a rebase. | Value ✓, if the user accepts the weight; see the challenge below.

**Design weight (the orchestrator's question): sane for the request?**
- **What the plan measures:**
  - An inquiry on 33–58% of armed Annex nights (handmade to smg-5med).
  - 14% for the non-lethal `pack_baton`, from machines alone.
  - At 2 days a lock, an Annex-first player gets the Annex about 1 day in 2.
  - People-only would be 9% / 27% / 27% / 0%.
- **Why that is heavy as a default:**
  1. **It fires on the area's normal content.** Enforcers fill 2 of the 6 Annex fight groups at depth, and the riot frame a third. The Lockdown Unit is 1 of 3 bosses and counts on any defeat, so a third of Annex clears always shut it, whatever the style. The trigger lands on the deep and cleared nights: the Annex's best nights.
  2. **It speaks against the existing ledger on the same night.** A clear books +50 security ("brass heard somebody swept their old mess out"), and non-lethal play books +25. Under the plan, the Precinct thanks you and opens an inquiry in the same night log. Machines mean the most Precinct-friendly style (subdue, no kills) still gets inquiries. `docs/non-lethal.md` will have to explain that.
  3. **Progression.** The Annex is the only tier-1 area and the Foundry's unlock. A pre-Foundry save that kills an enforcer on a failed attempt is Sump-only for 2–3 days (the plan's Risks names this).
  4. **Story value.** The imagine doc's "Twice is noise" applies. A lock every other day reads as a cooldown, not as "closed because of what happened". The cordon card and the night log line lose their weight.
- **What is sound:**
  - The lore frame (paperwork on Precinct ground) reads well beside the rep lines.
  - The standing scaling (1/2/3) is coherent.
  - The cordon card is a good "where the people went" sweetener.
  - The Commissary and blackout choices fit.
- **Recommendation:** put the weight to the user now. Recommended default if the user has no view: **people only** (enforcer, sergeant, Commissary guard; drop `riot_frame` and `ne_enemy_lockdown` from `security`), 2 days, any lethal death.
  - It matches the human's word "killed".
  - It makes non-lethal play inquiry-free.
  - It removes the boss that triggers on every clear.
  - It roughly halves the rate for armed play.
  - It is one tag removal on two enemies plus comments and docs. The counter expression and rows stay valid; the V10 thresholds need a re-probe.
  - Other knobs (the plan's): base 1 day; 2+ deaths. A third, lore-native one: a security death **and** a loud night (`run.ledger_noise >= 12`, the existing "brass heard the alarms" rule).
- **Override:** none. The orchestrator's D1 (EF plan: machines count) is the upstream source, so changing it is the orchestrator's or user's call, not this plan's.

**Challenges:**
- **What single change most threatens it?**
  - The user or orchestrator revising "who counts" (D1/N1) after seeing the measured weight. → **landed.** The plan ships a weight nobody chose. It flags this as "non-blocking"; it should be asked first.
  - The change is local (tags, comments, docs, V10 thresholds), so the infra and the rest of the plan stand.
- **Trade plans landing first?** → **held for anchors, landed for the gate.**
  - Every edit anchors on lines no trade plan touches. CSV inserts are mid-file before `# Customer rumours:`, and the trades append at the end.
  - `sim.json` rows/`tally`, `matched.py` `EXCLUDED` and the docs tables merge textually, as the plan says, and `N` is recounted.
  - The gap is that the base is not retaken after a rebase (must-fix 2).
- **Authored fresh today, what would differ?**
  - The EF review's L1 would have been taken (the attribution and the weight asked up front).
  - V8 would be counted from the final text.
  - Otherwise nothing: the EF surfaces are unchanged since 85d49d5, and NE `master` moved only by projex docs.

**Must-fix:**
- [ ] **M1 V8 count.** Expect `areas 3` for `run.kills_security` in `areas.json`, or drop the symbol from the Step 2 (b) comment ("its people killed or its machines wrecked here (combat.json) open…").
- [ ] **M2 Re-baseline on a moved `master`.**
  - At close, if `master` moved past Step 0's SHA, take Step 0.4's three outputs again from a detached worktree at the new `master` SHA, with the same `$sim`, and record new `N`/`B` and `K`.
  - Then rebase and run V1–V11 against the new base.
  - Log both SHAs.
  - Without this, Annex rows a trade plan added in between (deal: 3) are never digest-checked (V3/V4 compare `i < B` only), and V6 can fail on warnings the trade plans added.
- [ ] **Q (user, before execute):** the design weight above. If unanswered, take the recommended default. **Must-fix 3, conditional:** if the user picks people-only, edit N1/N2, the Rules table, Step 1 (two tags, the guard/frame comments; the counter expression may stay), Step 5 docs (`non-lethal.md`: machines no longer count) and V8's tag count (5 → 3). Re-probe V10's thresholds and the Frequency paragraph.

**Lesser:**
- [ ] L1 N1 source: "Orchestrator brief's candidate list (not the human's); lore conflict per explore finding 4; user to confirm". Same as EF review L1.
- [ ] L2 J1/ja-zh terms: use the existing 闇商人 (ja) and 夜市小贩 (zh) for "cart-runner", or keep the new words and drop "match existing" from J1. Step 3's rationale says the help line "is the black-market card's": ja/zh are verbatim, en drops "friendly". Say so, or keep "friendly".
- [ ] L3 J2: the DevTools blackout button shows "(3 days left)" (stored lock). "Blast doors down (today only)" needs the live news. Reword the expectation.
- [ ] L4 `ne_lockdown_investigation_desc` (en/ja/zh) says deserters **and** hardware. Under the shipped rule a night may have only one. Use "or" (ja 〜か, zh 或). Moot if machines are dropped.
- [ ] L5 Step 5 `docs/testing.md` "line 20–27 paragraph": anchor by heading, since the trade plans edit testing.md first.
- [ ] L6 (informational) The EF area-lockdowns plan still carries its review's M1/L1–L8 unapplied. The NE plan's A1 (verify names at Step 0) covers any rename. When EF revises, the EF plan's Related Projex can name this plan by filename.

**Verified, no finding:**
- Counter expression (`self.#security && (!hit.soft || !self.#human)`):
  - A soft-downed sergeant does not count.
  - A stun-baton Lockdown Unit kill counts.
  - A soft enforcer or guard goes to `subdued`; finishing them counts, stripping or leaving them doesn't.
  - Bleed deaths count.
- Commissary `run_end` bracket rewrite balances.
- The cordon slot can't show in the Annex (shut → no intel) or in the Commissary (`intel_max` 0, empty `word_black`). In the Sump it is at most two city cards with `word_lower`. Rumour keys needed: the three listed.
- Sim rows N..N+8 hold at own counts and at `--runs 4000` (min-only, live `when`, preset semantics per EF Step 3).
- `matched.py` 3-arg V2 is table-only, so it holds.
- Day arithmetic in the docs line ("night 10, 2 left on day 11, open day 13") matches EF D5.

**Not re-run:** the Frequency probe numbers (no ef-sim build with lockdowns exists yet; read as a planning probe on a scratch copy).

**Actions:**
- [ ] Orchestrator: ask the user the weight question (the recommended default above) while the EF plan executes.
- [ ] `/revise-projex` the plan: M1, M2, L1–L5; plus must-fix 3 if the user picks people-only.
- [ ] Execute after EF `2611300313-area-lockdowns-plan.md` closes on EF `main`.

---

## Ripple

> Referrers of non-Valid targets, found by filename search. Depth 1.

| Referrer | References | Its verdict | Disposition |
|----------|------------|-------------|-------------|
| — | 2611300344-area-lockdown-content-plan.md | Revise | No referrer in any `.md` under Modding besides this review. Contained |

---

## Open Questions

- [ ] **User:** what weight should the Precinct's inquiry have? Today's default is about half of armed Annex nights, with machines counting (a third of clears always trigger it, and non-lethal play triggers it too). Recommended: people only (enforcer, sergeant, Commissary guard), 2 days. Alternatives: a 1-day base; two or more deaths; a death on a loud night.
- [ ] User (carried from the plan): the sergeant counted as an Annex enforcer; Commissary guards shutting the stores. Both fine as defaults.
