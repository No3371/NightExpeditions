# Patch: locals-rumours audit minor fixes (m1, m2)

> **Status:** Complete
> **Author:** Claude Opus 5.5 (patch-projex subagent)
> **Parent:** 2611262100-locals-only-rumours-execution-audit.md
> **Related Projex:** 2611262100-locals-only-rumours-execution-audit.md | 2611261916-locals-only-rumours-plan.md | 2611261916-customer-lists-and-smalltalk-filter-plan.md (ZohFramework)
> **Directive:** Fix audit minor findings m1 (rumours doc change advice contradicts self-test check 28) and m2 (`tools/rumour_keys.py` stricter than ZF on bare ids in `include` and list names in `except`); keep tourist-exclusion check intact. m3 (self-test code in release) out of scope.
> **Source Plan:** Direct (audit findings)
> **Result:** Success

---

## Summary

m1: smallest honest fix is doc-side — check 28's equality (live regular − `SelfTest.Tourists`) is the point of the check, so the doc now says who is left out lives in three places that change together. m2: `rumour_keys.py` now resolves names as ZF branch `docs/small-talk.md` § "A story's customers" describes: bare word = own list if `customer_lists.txt` has it, else a customer id; `except` entries resolved through own lists / `regular` / ids. Tourist-exclusion check unchanged in intent; all prior negatives still fail.

---

## Changes

### Rumour key check

**File:** `tools/rumour_keys.py`
**Change Type:** Modified
**What Changed:**
- Docstring "customers" paragraph: ZF entry grammar (regular | `mod:name` | own list bare or `night_expeditions:name` | customer id; own list wins over id spelling); other mods' lists: include → holds tourists, except → removes none.
- New `leaves_out(name, customer, sections)`: except-side resolution (`holds` for regular / own list / id; another mod's list → False).
- `customers_mismatches`: "no list" error only for `night_expeditions:<name>` in `include` that the file lacks (bare non-list words are ids); tourist check uses `leaves_out` over `except` instead of literal id membership.
- `describe_customers`: bare non-list include names print as `<id> (customer id)`, so a misspelt list name is visible in the third result line.

**Why:** ZF accepts bare regular ids in `include` and list names in `except`; the tool rejected the first and ignored the second.

### Docs

**File:** `docs/rumours.md` § "Who passes rumors on" — change bullet names the three places (`[locals]` `-<id>` lines | `TOURISTS` in `tools/rumour_keys.py` | `Tourists` in `src/SelfTest.cs`) and that check 28 expects exactly regular − those; `include`/`except` may name `regular`, `<mod_id>:<name>`, or a customer id.
**File:** `docs/testing.md` § rumour key check — states the new name resolution and the `(customer id)` label.

---

## Verification

**Method:** `python tools/rumour_keys.py` on worktree → exit 0. Case runner on scratch copies of the pack (`tools/`, `ExpeditionFramework/areas.json`, `src/SelfTest.cs`, `ZohFramework/`, `Localization/`), header / list file mutated per case; nothing written in the worktree.

**Result:**
```
0 as-shipped: small talk customers: locals (base regular, removes cluelessTouristBuyer, touristJunkSouvenirBuyer, touristWeaponSouvenirBuyer)
0 namespaced-own: small talk customers: night_expeditions:locals (base regular, removes cluelessTouristBuyer, touristJunkSouvenirBuyer, touristWeaponSouvenirBuyer)
0 bare-id-include: small talk customers: citizenHousehold (customer id); foreman (customer id)
0 regular-except-ids: small talk customers: regular; except cluelessTouristBuyer, touristJunkSouvenirBuyer, touristWeaponSouvenirBuyer
0 except-own-list: small talk customers: regular; except tourists
0 except-own-list-ns: small talk customers: regular; except night_expeditions:tourists
0 except-regular: small talk customers: regular; except regular
-- negatives
1 dropped-tourist-line:   ZohFramework/main.zoh: smalltalk customers: a tourist can pass rumours on: touristJunkSouvenirBuyer
1 tourist-as-add-line:   ZohFramework/main.zoh: smalltalk customers: a tourist can pass rumours on: touristJunkSouvenirBuyer
1 except-two-tourists:   ZohFramework/main.zoh: smalltalk customers: a tourist can pass rumours on: touristWeaponSouvenirBuyer
1 bare-tourist-include:   ZohFramework/main.zoh: smalltalk customers: a tourist can pass rumours on: touristWeaponSouvenirBuyer
1 except-list-missing-one:   ZohFramework/main.zoh: smalltalk customers: a tourist can pass rumours on: touristWeaponSouvenirBuyer
1 except-other-mod-list:   ZohFramework/main.zoh: smalltalk customers: a tourist can pass rumours on: cluelessTouristBuyer |   ZohFramework/main.zoh: smalltalk customers: a tourist can pass rumours on: touristJunkSouvenirBuyer |   ZohFramework/main.zoh: smalltalk customers: a tourist can pass rumours on: touristWeaponSouvenirBuyer
1 include-other-mod-list:   ZohFramework/main.zoh: smalltalk customers: a tourist can pass rumours on: cluelessTouristBuyer |   ZohFramework/main.zoh: smalltalk customers: a tourist can pass rumours on: touristJunkSouvenirBuyer |   ZohFramework/main.zoh: smalltalk customers: a tourist can pass rumours on: touristWeaponSouvenirBuyer
1 except-locals:   ZohFramework/main.zoh: smalltalk customers: a tourist can pass rumours on: cluelessTouristBuyer |   ZohFramework/main.zoh: smalltalk customers: a tourist can pass rumours on: touristJunkSouvenirBuyer |   ZohFramework/main.zoh: smalltalk customers: a tourist can pass rumours on: touristWeaponSouvenirBuyer
1 ns-typo-include:   ZohFramework/main.zoh: smalltalk customers names "night_expeditions:locales", which is no list in ZohFramework/customer_lists.txt
0 ns-typo-except: small talk customers: locals (base regular, removes cluelessTouristBuyer, touristJunkSouvenirBuyer, touristWeaponSouvenirBuyer); except night_expeditions:nobody
1 no-customers:   ZohFramework/main.zoh: smalltalk has no "customers"; tourists would pass rumours on
0 bare-typo-include (now id): small talk customers: locales (customer id)
0 missing-list-file (now id): small talk customers: locals (customer id)
```

**Status:** PASS — positives exit 0 (incl. new m2 cases: bare ids in include, own list / namespaced own list in except, regular in except); every tourist-leak negative exits 1 (dropped tourist line, tourist as add line, except naming two tourists, bare tourist id in include, except list missing one tourist, other mod's list in except or include, except `locals`), plus missing `customers` and `night_expeditions:locales` typo.

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|---|---|---|
| 2611262100-locals-only-rumours-execution-audit.md | Parent (findings m1, m2) | m1, m2 marked FIXED in Top Issues, Findings, Gap Analysis, Recommendations; patch linked in Related Projex |

---

## Notes

- Behaviour change, deliberate: a bare include word that is no list (`locales` typo, or `locals` with `customer_lists.txt` missing) now exits 0 like ZF accepts it, shown as `locales (customer id)`. The tool cannot know ZF's regular ids (34 of 117 are lowercase, so shape cannot tell a list name from an id). Tourists stay excluded in that case (ZF ignores the unknown word; story reaches nobody). Backstops: ZF's load-time warning, `workshop/publish.ps1` requires `ZohFramework/customer_lists.txt`, and self-test check 28 fails on an empty customer set.
- A missing `night_expeditions:<name>` in `except` is not reported (ZF treats it as empty with a warning); tourist leaks it causes are still caught.
- m3 (self-test code in release on master) untouched, per directive.
