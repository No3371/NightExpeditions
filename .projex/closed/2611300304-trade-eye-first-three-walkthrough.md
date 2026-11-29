# Walkthrough: The trade eye, phase 1: `val.trade_X` for nine trades; water merchant, chemist, rancher read the room

> **Execution Date:** 2026-11-30
> **Completed By:** Claude Opus 5.5 (execute-projex subagent; closed by close-projex subagent)
> **Source Plan:** 2611300304-trade-eye-first-three-plan.md
> **Parent:** 2611300304-trade-eye-first-three-plan.md
> **Log:** 2611300304-trade-eye-first-three-log.md
> **Review:** 2611300320-trade-eye-review.md (pre-execution, Revise; folded into the plan before execution; stays open for phase 2)
> **Duration:** ~90 min execution (04:21–05:50); close afterwards (ja/zh pass, checks re-run on the final tree)
> **Result:** Success (deterministic checks all pass; in-game check not run: no game launch)

---

## Summary

NE now names a trade: nine `val.trade_<scenario id>` values in `rules.json`, each built from `game.start.ID`, the
trade's network upgrade (`game.save.networkUpgrade.KEY`) and, where the game has one, the trade's guide book carried.
Three trades read the room: the water merchant (tainted, sunken, vent, the Sump flood), the chemist (cooler, cooler2,
tainted, and a `dose` standoff choice for an ordinary human group where one is in withdrawal), the rancher (never
struck first by an all-animal group met in a room; sneak and decoy +3 against ordinary animals). 16 text keys in
en/ja/zh. 13 sim rows (`99–111`) measure the trades as twins of T1's base rows. Rows `0–98` are byte-identical to base
(table, digest, tally); lint stays 0 errors / 30 warnings; the matched gate holds at +3.27 pp. NE pack data, text, sim,
one gate tool and docs; no EF change, no C#.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| C1 nine `trade_*` values; `game.start.`/`networkUpgrade` read only there | Complete | V2: 9 hits, all `rules.json:145–153` |
| C2 water merchant edges + lines | Complete | tainted, sunken, vent, `sump_flood` |
| C3 chemist edges, withdrawal, `dose` | Complete | `dose` offered; `doses_given` only in rows 108–110 |
| C4 rancher edges + lines | Complete | `meet_fight` first branch; sneak/decoy `+ val.eye_sneak` |
| C5 16 keys × en/ja/zh, same lines, placeholders equal | Complete | lines 1274–1289; ja/zh reworded at close (10 ja, 9 zh lines) |
| C6 identity | Complete | close re-run: 99/99 table, 99/99 digest, gate +3.27 PASS; BH, EF samples identical |
| C7 twin rows fire, inputs wired | Complete | `eye_reads` > 0 only in 99–111; guide = start twin, upgrade = start twin |
| C8 numbers + band verdict | Complete | `docs/balance.md` § The trade eye; Keep (ceiling holds, floor gap reported) |
| C9 docs | Complete | rules, balance, testing, extending, reputation, ledger, README |
| C10 builds, ScanCheck, tools | Complete | NE ×2, EF ×3 0 errors; ScanCheck 0/0/none ×5; tools exit 0 |

---

## Execution Detail

> Derived from `git diff master..projex/2611300304-trade-eye-first-three` (branch on `master` 292e697) and the
> execution log. Line numbers are on the branch tip.

### Step 0: Bind and reference run

**Planned:** worktree from latest `master`; ef-sim from EF `main` with E1; base lint/run/matched; E3 check; T1 rows; A2/A3.
**Actual:** worktree on `master` 292e697 (T1 squash). ef-sim from EF `main` 5102997 (code = f144b15, the `game.start`
squash). W0 = 30 warnings; base 99 rows; G0 = +3.27 pp PASS. E3 = yes. T1 rows 82–98 recorded; A2, A3 hold.
**Deviation:** start commit (plan `Ready` → `In Progress`, 3351b3f) on the ephemeral branch, not on `master` (the
orchestrator kept the main checkout untouched); scratch in the orchestrator's folder, not the plan's `ne-trade-eye/`.
The squash folds the start commit into the one landing commit, so `master` never carries an `In Progress` plan.

### Step 1: Trade values

**Actual:** as planned, upgrade terms in (E3 = yes).

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/rules.json` | Modified | Yes | `:138-160` comments, 9 `trade_*`, 3 `eye_*` |

**Verification:** V1 0 errors / 30 warnings, WARN lines = base; V2 9 hits only in `rules.json`.

### Step 2: Water merchant

**Actual:** as planned. `sunken.enter` reflowed from one line; the vent `cond` carries a one-line comment.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/events.json` | Modified | Yes | `tainted` enter (`:1182-1190`) + wade `cond` (`:1204`); `sunken` (`:892-898`, `:920`); `vent` (`:1069-1075`, `:1084-1101`) |
| `ExpeditionFramework/areas.json` | Modified | Yes | `:60-65` `sump_flood` comment, eye line, `harder` expression |

**Verification:** lint clean of shape errors; `missing text` for own keys until Step 5 (plan order).

### Step 3: Chemist

**Actual:** as planned: `take_stim` `knows` param, cooler/cooler2 `knows`, info lines switched for a chemist,
`run.withdrawal` reset, `trade_eye_standoff` effect, `dose` choice after `smokes`.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/events.json` | Modified | Yes | `take_stim` (`:38-47`); `dose` in `standoff.choices` (`:250-263`); `cooler` (`:1138-1160`), `cooler2` (`:1169-1175`) |
| `ExpeditionFramework/rules.json` | Modified | Yes | `standoff` (`:342-348`), `trade_eye_standoff` (`:353-373`) |

**Verification:** lint: only `missing text` for Step 5 keys; WARN lines = base.

### Step 4: Rancher

**Actual:** as planned: `meet_fight` first branch on `val.eye_unjumped`, `trade_eye_unjumped` effect, sneak and decoy
mods `+ val.eye_sneak`.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/rules.json` | Modified | Yes | `meet_fight` (`:380-383`), `trade_eye_unjumped` (`:392-399`) |
| `ExpeditionFramework/events.json` | Modified | Yes | `sneak` mod (`:213`), `decoy` mod (`:308`) |

**Issue:** `sed -i` wrote LF; converted back to CRLF.

### Step 5: Text

**Planned:** header + 16 keys appended to each CSV, verbatim from the plan table (ja/zh marked drafts).
**Actual (execution):** appended verbatim, lines 1273–1289 in all three. **Actual (close):** ja/zh reviewed against
the pack's existing lines and reworded where they read unnaturally or broke the pack's terms (commit 19cfc42,
`fix(text): trade eye lines read natively in ja and zh`). en unchanged. Changes:

| Key | Locale | Before → after (what changed) |
|---|---|---|
| `ne_eye_water_tainted` | ja | `腹は壊さない` (upset stomach) → `毒には当たらない` (poisoned, as `ne_event_tainted_sick`); `膜が張っている` |
| | zh | `闹肚子` (diarrhoea) → `中毒`; `会烧` → `会灼伤` |
| `ne_eye_chem_tainted` | ja | `溶剤の腐れだ` (unidiomatic) → `溶剤で腐った水だ`; `毒は口から入る。肌からじゃない。` |
| | zh | `它从嘴里进去，不是从皮肤` / `就只是烧一烧` → `毒从嘴里进，不从皮肤进` / `顶多灼伤皮肉` |
| `ne_eye_water_sunken` | ja | clause order tightened: `冷たく淀んだ水だ。流れはない。…やり方は心得ている` |
| `ne_eye_water_vent` | ja | `水滴の筋` (calque of "drip line") → `下に垂れる水`; `煙じゃない、水だ` |
| | zh | `滴水线` (an architectural term) → `底下滴着的水`; `浸湿` → `打湿` |
| `ne_eye_water_vent_dash` | ja | `体力 {0} を失った` → `体力を {0} 失った` (the pack's form, e.g. `ne_event_vent_dash_fail`) |
| | zh | `折损了 {0} 点生命` → `失去 {0} 点生命`; drip-line calque removed |
| `ne_eye_water_flood` | ja | `水門が抜ける` → `水門が破れる直前`; `水路` → `トンネル` (the bore, as `ne_sump_flood`) |
| | zh | `渠道` → `隧道` (as `ne_sump_flood`) |
| `ne_eye_chem_cooler` | ja | `アンプル` → `小瓶` (the cooler's own word in `ne_event_cooler_*`) |
| | zh | `安瓿` → `药瓶` (same) |
| `ne_eye_chem_cooler_sorted` | zh | `泡沫托` → `泡沫内胆` (as `ne_event_cooler_intro`); `药瓶` kept |
| `ne_eye_chem_withdrawal` | ja | `最後に打ってから` (injecting; the doses are dust or pills) → `薬が切れて` |
| | zh | doubled `不停…个不停` removed; `药劲过去好几个钟头了`; `他更想来一剂` |
| `ne_eye_ranch_heard` | ja | `食事` (human meal) → `餌を漁っている` |
| `ne_eye_ranch_animals` | ja | `食事中` → `餌を漁っている` |
| | zh | `你懂牲口` (livestock; the foes are rats and dogs) → `动物的事你懂` |

Unchanged: `ne_eye_tainted_safe`, `ne_eye_chem_stim_info`, `ne_action_dose`, `ne_action_dose_info`, `ne_dose_given`
(both locales), `ne_eye_water_sunken` and `ne_eye_ranch_heard` (zh), `ne_eye_chem_cooler_sorted` (ja).

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `Localization/en.csv` | Modified | Yes | `:1273-1289` +17 |
| `Localization/ja.csv` | Modified | Yes | `:1273-1289` +17 (10 values reworded at close) |
| `Localization/zh.csv` | Modified | Yes | `:1273-1289` +17 (9 values reworded at close) |

**Verification:** V5 at close: 1289 lines each, CRLF, no BOM; the 16 keys on 1274–1289 in all three; `{0}` sets equal
per key; no padded value; no ASCII comma or quote in the reworded values.

### Step 6: Sim rows, bots, tally

**Actual:** as planned: 8 bot rules `["feed", "dose", "smokes"]`; kit `chem-guide`; tally `eye_reads`, `doses_given`;
`expect.offered` + `dose`; 13 rows 99–111 (11 twins, guide row 110, upgrade row 111). `tools/matched.py`
`EYE_TWINS` with the 11 twins plus (97, 110) and (83, 111); information block after the gate line.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `sim.json` | Modified | Yes | `:257-269` kit; 8 bot rules (`:284`–`:497`); `:685-698` 13 rows; `:700` tally; `:711` offered |
| `tools/matched.py` | Modified | Yes | `:5-6` header; `:17-23` `EYE_TWINS`; `:138-147` info block |

### Step 7: Identity and measurement

**Actual:** identity holds (99/99 ×2, gate = G0); twins fire only in new rows; guide/upgrade rows equal their start
twins. Twins with KO above base were probed on more seeds at 8000 runs: seed divergence, not a hurting edge (log
Step 7). Band: Keep; no lever applied.
**Deviation:** `matched.py` columns widened after the first run (a 9-wide `runs[100]`).

### Step 8: Docs, builds, checks

**Actual:** as planned; `docs/rules.md` `## Trades` placed after `## Trade tools` (which now follows the peddler and
patrols) rather than right after `## The peddler`.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `docs/rules.md` | Modified | Yes | `:198-232` `## Trades` |
| `docs/balance.md` | Modified | Yes | `:380-424` `## The trade eye` |
| `docs/testing.md` | Modified | Yes | `:46` rows; `:96-101` twin note; `:109`, `:121-123` tally; `:153-157` `matched.py` |
| `docs/extending.md` | Modified | Yes | `:310-334` `## Trades` |
| `docs/reputation.md` | Modified | Yes | `:15` dose counts as paid |
| `docs/ledger.md` | Modified | Yes | `:17` dose is a debt |
| `README.md` | Modified | Yes | `:57-59` feature line; `:71-72` EF version needed |

---

## Complete Change Log

> **Derived from:** `git diff --stat master..projex/2611300304-trade-eye-first-three` at close (before this
> walkthrough commit).

### Files Modified
| File | Changes | Lines (+/−) | In Plan? |
|------|---------|-------------|----------|
| `ExpeditionFramework/rules.json` | 9 trade + 3 eye values; `standoff`, `meet_fight` hooks; 2 shared effects | +59 / −2 | Yes |
| `ExpeditionFramework/events.json` | tainted, sunken, vent, cooler, cooler2, take_stim edges; sneak/decoy mods; `dose` | +82 / −20 | Yes |
| `ExpeditionFramework/areas.json` | `sump_flood` line + `harder` | +6 / −1 | Yes |
| `Localization/en.csv`, `ja.csv`, `zh.csv` | header + 16 keys each | +17 each | Yes |
| `sim.json` | kit, bot rules, tally, offered, 13 rows | +37 / −11 | Yes |
| `tools/matched.py` | `EYE_TWINS` information block | +19 / −1 | Yes |
| `docs/rules.md`, `balance.md`, `extending.md` | new sections | +35, +45, +25 | Yes |
| `docs/testing.md` | rows, twin note, tally, matched | +16 / −4 | Yes |
| `docs/reputation.md`, `docs/ledger.md` | dose as smokes | +1 / −1 each | Yes |
| `README.md` | feature line, EF version | +5 / −2 | Yes |
| `.projex/2611300304-trade-eye-first-three-plan.md` | status, Log, criteria ticked; Completed, Walkthrough at close | (projex) | — |

### Files Created
| File | Purpose | In Plan? |
|------|---------|----------|
| `.projex/closed/2611300304-trade-eye-first-three-log.md` | execution log | Yes |
| `.projex/closed/2611300304-trade-eye-first-three-walkthrough.md` | this record | Yes |

### Files Deleted / Planned But Not Changed
None.

---

## Success Criteria Verification

Re-run at close on the final tree (branch tip after the ja/zh commit 19cfc42; branch already on `master` 292e697, so no
rebase was needed). ef-sim built from EF `main` 5102997 (code = f144b15, the `game.start` squash; EF `main` has since
moved to 6c7fe76, the area-lockdowns squash: NE reads no lockdowns yet, so the result does not depend on it). Base =
`master` 292e697 archived; final = the branch tip archived; ButcherHunt 10445fe. All in the close's own scratch.

```
EF tests/Sim:      All checks passed   (Outcomes: knocked_out=3872, cleared=942, left=186)
V1  lint:          base  lint night_expeditions: 0 error(s), 30 warning(s)
                   final lint night_expeditions: 0 error(s), 30 warning(s)   (sorted WARN lines identical)
    lint --strict: same output as base; exit 1 on both (strict fails on the 30 existing warnings)
V2  reads:         game.start. / networkUpgrade only rules.json:145-153 (9 lines, 6 with an upgrade term)
V3  edges:         events.json 15, rules.json 9, areas.json 2
V4  run:           ef-sim night_expeditions: all checks passed   (dose offered)
    base:          99 table / 99 digest   d6e90d256550a1fc / be0958a5514c87f3   (= the executor's base run, byte for byte)
    final:         112 / 112              66916fe702ed1527 / 88dcaa1b75d44d7a   (rows 0-98 = base hashes)
    matched.py:    existing table rows identical: 99/99
                   existing digest lines identical: 99/99
                   gate: matched Foundry KO - Annex KO = +3.27 pp, bar +3.0: PASS   (exit 0; = G0)
    tally:         rows 0-98 old columns identical; eye_reads, doses_given 0.00 in rows 0-98
    run WARN:      56 = 56, same set
    vs executor:   final run output byte-identical to the executor's new-run (the ja/zh rewording moves nothing in the sim)
V5  text:          1289 lines each, CRLF, no BOM; 16 keys on 1274-1289 in all three; {0} sets equal; no padded value
V6  eye_reads:     0 in 0-98; 99-111: 0.23 1.07 0.38 0.23 1.08 0.37 0.06 0.50 0.22 0.37 0.24 0.37 1.07
    doses_given:   108 0.26, 109 0.17, 110 0.26; 0.00 in every other row (plain chem twins 101/104/107 included)
V7  wiring:        110 chem-guide = 108 chem-dust+start.chemist: 4000 17.4% 15.5% 84.5%
                   111 RETIRED_RANCHER = 100 start.rancher:       4000 26.9% 15.1% 84.9%
V8  ButcherHunt:   lint butcher_hunt: 0 error(s), 0 warning(s); all checks passed; 25 digest lines;
                   lint and run output byte-identical (this NE vs base NE)
    EF samples:    Showcase, Starter, SampleArea lint --strict 0 error(s) 0 warning(s), run all checks passed;
                   byte-identical to the executor's runs
V9  matched.py:    trade eye twins (information), 13 lines (table in docs/balance.md § The trade eye)
V10 docs:          rules.md:198, extending.md:310 ## Trades; balance.md:381 ## The trade eye; README.md:71 game.start;
                   dose: reputation 1, ledger 1, testing 5
V11 NE build:      Release 0 warnings 0 errors; -p:SelfTests=true 0 warnings 0 errors (scratch InstallDir; distinct DLLs)
    EF build:      Release plain / -p:SelfTests=true / -p:DevTools=true 0 warnings 0 errors (scratch InstallDir)
    ScanCheck:     NE plain, NE SelfTests, EF plain, EF SelfTests, EF DevTools:
                   HARD FLAGS: 0 | PENDING: 0 | CAPABILITIES: none   (all five)
    rumour_keys:   missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0   (exit 0)
    zoh_members:   15 lookups, 70 types read, problems: 0   (exit 0)
Hygiene:           added lines in data, tools, text, docs: no projex id, plan label or step number
```

Nothing installed into the game's `Mods` folder; builds went to scratch from a scratch export, so the worktree stayed clean.

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| C1 | V1, V2 | Pass | close re-run above |
| C2 | V1, V3, V6 | Pass | close re-run above |
| C3 | V1, V3, V6 | Pass | `dose` offered; doses only 108–110 |
| C4 | V1, V3, V6 | Pass | close re-run above |
| C5 | V1, V5, reading | Pass | ja/zh reworded at close (Step 5 table) |
| C6 | V4, V8 | Pass | 99/99 ×2, +3.27 PASS, tally, BH, EF samples |
| C7 | V4, V6, V7 | Pass | close re-run above |
| C8 | V9, reading | Pass | band verdict Keep (ceiling holds; floor gap reported) |
| C9 | V10 | Pass | close re-run above |
| C10 | V11 | Pass | close re-run above |
| J text voice | reading | Pass (closer) | en the plan's; ja/zh checked against the pack's own lines |
| J band verdict | reading | Pass | Step 7 table applied as written |
| J in game | play | Not run | left for the user (Appendix) |

**Overall:** 10/10 deterministic criteria pass; the in-game check is pending.

### Safety target (cumulative, reported at each stage)

Sump careful clear / KO, base → twin: water 15.6/15.7 → 16.1/16.0, ranch 25.7/14.9 → 26.9/15.1, chem 16.3/16.2 →
16.4/16.1, chem-dust 16.3/16.2 → 17.4/15.5, against handmade `[3]` 47.4/9.1 (target ~47.5 / 8), knife `[10]`
17.6/15.5, SMG `[4]` 89.7/2.1 (ceiling). Ceiling holds everywhere (Foundry twins KO ≥ 21.4 against `smg-5med`
careful 21.1); floor still far off after T1 + T2 phase 1. Judged again after phase 2 and T3.

---

## Deviations from Plan

### Deviation 1: start commit on the ephemeral branch
- **Planned:** execute-projex commits the `Ready` → `In Progress` status on base before branching.
- **Actual:** committed as the branch's first commit (3351b3f). **Reason:** orchestrator kept the NE main checkout
  untouched. **Impact:** none on `master`: the squash folds it in; the plan lands as `Complete` in `closed/`.

### Deviation 2: ja/zh reworded at close
- **Planned:** ja/zh verbatim from the plan table ("drafts; the user reviews").
- **Actual:** 10 ja and 9 zh values reworded at close (Step 5 table). **Reason:** the brief requires native ja/zh in
  NE's voice; several drafts used words that mean something else (stomach upset for poisoning, livestock for rats, an
  injecting verb for dust) or broke the pack's own terms. **Impact:** text only; placeholders and line numbers unchanged.

### Deviation 3: `docs/rules.md` placement
- `## Trades` after `## Trade tools`, not right after `## The peddler` (two sections now sit between).

### Deviation 4: `EYE_TWINS` extra pairs
- (97, 110) and (83, 111) added so the guide and upgrade rows print beside their base.

### Deviation 5: twin KO above base
- The Step 7 table calls that a bug; multi-seed probes showed seed divergence, so no data change (log Step 7).

---

## Issues Encountered

- `sed -i` in Git Bash writes LF: three files converted back to CRLF during execution. Low.
- Shell quoting of heredocs and the `python` shim's `|` handling: scripts went to scratch files. Low.
- `ef-sim lint --strict` exits 1 on base and branch alike (the 30 existing warnings); identical output. Not a regression.

---

## Key Insights

**Rationale promoted:** `docs/rules.md` § Trades (what makes a trade, who is never in withdrawal and why, the rancher's
"a group you meet" limit) and `docs/extending.md` § Trades (widening a trade by patching one value) carry the plan's
load-bearing decisions; `docs/balance.md` § The trade eye carries the seed-divergence reading.

### Lessons Learned

1. **Same seed is not same dice** — a twin on its base row's seed shares only the runs before its first edge; after
   that every draw shifts, so a ±1 pp pair difference is noise until more seeds say otherwise.
2. **Draft text carries false friends** — "sick" → 腹を壊す / 闹肚子 and "know animals" → 牲口 read fine in isolation
   and wrong in the room; check new lines against the pack's existing lines for the same thing.

### Gotchas / Pitfalls

1. **An unknown `game.` name reads 0 silently** — an EF without `game.start` would make every trade 0 with no error;
   README states the EF version needed.
2. **Short-circuit is the identity tool** — every new dice term sits after a trade term, so non-trade rows draw nothing new.

---

## Recommendations

### Immediate Follow-ups
- [ ] In game (judgment check): see Appendix.
- [ ] Phase 2: 2611300304-trade-eye-other-six-plan.md (extends `eye_unjumped`, `eye_sneak`, `trade_eye_standoff`,
      `trade_eye_unjumped`), then T3 2611300304-trade-deal-plan.md.

### Future Considerations
- Margin tiers / `adv` / `next.*` plug-in points listed in the plan's Notes.
- The floor (handmade Sump careful 47.4 / 9.1) is far off for every trade; judged again after T3.

---

## Related Projex Updates

| Document | Update |
|----------|--------|
| 2611300304-trade-eye-first-three-plan.md | Complete; Completed, Walkthrough, Log links; moved to `closed/` |
| 2611300304-trade-eye-first-three-log.md | Complete; moved to `closed/` |
| 2611300320-trade-eye-review.md | stays in `.projex/` (also covers phase 2, not executed); links this walkthrough |
| 2611291852-trades-after-dark-imagine.md | stays open (T2 phase 2, T3 pending); T2 phase 1 entry links this walkthrough |
| 2611300304-trade-eye-other-six-plan.md, 2611300304-trade-deal-plan.md | not edited; they close on their own cycle |

---

## Appendix

### In-game checks left for the user
- Chemist start, Sump: the cooler shows the chemist's line and "Hold them to the light and take a clean one" in place
  of "Pick a random ampoule and pray"; a standoff with ordinary people sometimes shows the withdrawal line and
  "Offer a dose" when dream dust or a painkiller is in the bag; it never shows against the Commissary's guards, Kade,
  an enforcer or a boss.
- Gunsmith start, same rooms: none of the trade eye lines and no "Offer a dose".
- Water merchant start: the tainted wade burns but does not sicken; the Sump flood shows the headgate line.
- Rancher start: an animal group met in a room opens a standoff with "You hear them before they hear you", never a
  first strike.
- A save that bought the rancher's network upgrade (any start) plays as a rancher; carrying the chemistry guide plays
  as a chemist (A5: `carried()` counts the book in the bag).
- Read the 16 lines in ja and zh in the game's font and line width.

### References
- Squash commit on `master`: `git log --grep "Projex: 2611300304-trade-eye-first-three"`.
- Branch commits squashed: listed in the squash commit's body.
