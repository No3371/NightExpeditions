# Patch: night-reputation-audit-fixes

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (patch step, orchestrated)
> **Parent:** 2611130211-night-reputation-audit.md
> **Related Projex:** 2611130211-night-reputation-audit.md | 2611130143-night-reputation-plan.md
> **Directive:** Fix audit findings S1, S2, M1, M2, M3
> **Source Plan:** Direct (audit findings)
> **Result:** Success

---

## Summary

Code commit `41b79be`. S1: fading interest now applies to gains only. S2: README wording. M1: regular no longer arms the tip-off branch. M2: line reworded. M3: rationale comments. C11 left for close.

## Changes

- **S1** `ExpeditionFramework/rules.json` `rep_settle`: chance term `- (arg.n > 0 ? min(30, arg.spent / 5) : 0)`; draw count unchanged. Header comment: fading gains-only, loss still has to be heard; "compared within a point" → "compared against a reseeded control".
- **S2** `README.md` § The city hears: "(gains only)" on fading; "a bad night that is heard always costs".
- **M1** `ExpeditionFramework/events.json` `peddler` enter: removed `run.peddler_friendly` set from the `black_market >= 50` branch (it armed the 30% friend branch → two greetings); comment names the hazard. The cold branch and robbed `cond` unchanged.
- **M2** `Localization/en.csv`/`zh.csv` `ne_event_peddler_regular`: "They open the cart wide." → "They nod you over to the cart." (zh equivalent). No cart-budget change was added (a mechanic = scope beyond patch).
- **M3** `kit.json` `run_end`: comment on upper (gain-only) / revolution (loss-only, `spent: 0`) blocks; `events.json` `surrender.finish`: why `run.rep_robbed` is separate from `run.ledger_greed`.

## Verification

- Lint `--strict`: `0 error(s), 0 warning(s)`.
- Sim `--runs 4000` (`patch-after.txt` in scratchpad): `all checks passed`. Output differs from prior `after.txt` as expected: losses' hear chance changed, so run_end draws resequence later runs. Vs `baseline.txt` (23 parsed `ne_` rows): max |Δ| 1.9 pts, mean 0.83, 8 rows > 1 — same as the earlier after (max 1.9) and within the reseed control's noise floor (max 2.6).

**Status:** PASS

## Impact on Related Projex

| Document | Relationship | Update |
|---|---|---|
| 2611130211-night-reputation-audit.md | Parent | Conditions S1, S2 met; C11 for close |

## Notes

M1 chosen over the audit's reorder option: reordering would let the cold `if` override the robbed `cond`. Reputation reads stay inert in sim, so the M1/M2 changes are unobservable there.
