# Patch: Commissary invite skips a maimed player

> **Status:** Complete
> **Author:** Claude Opus 5.5 (agent)
> **Parent:** User
> **Directive:** "Don't invite maimed players" — in `@commissary_invite`, read `/ps.perk "maimed"` early and `/exit false` before anything is said or remembered; update gate comment + `docs/commissary.md`; check `tools/zoh_members.py`, `tools/rumour_keys.py`, `required_verbs` behaviour on an older Zoh Framework.
> **Source Plan:** Direct
> **Result:** Success
> **Related Projex:** 2611291749-ps-perk-verb-patch.md (Zoh Framework, adds the verb)

---

## Summary

`ne_commissary` extends `night_area` ← `night_base` (`hidden_when: game.maimed`), so a Maimed start could accept the food thief's job and never see it on the map. The invite now declines a Maimed player right after the food-thief check, before `/ps.today`, the reads, the roll, `/ef.remember` or any line. The calling entry then plays its rumour, as for the 1-in-6 roll.

---

## Changes

### Story

**File:** `ZohFramework/main.zoh` — Modified
- `@commissary_invite`: after `/if *thief, is: false, /exit false;;` adds `/set *maimed, false;` | `/ps.perk "maimed"; -> *maimed;` | `/if *maimed, is: true, /exit false;;`.
- Gate comment above it: Maimed listed second in the "Not asked, in this order" list with its reason (`night_base` hides every night area), and why `ps.perk` is not in `required_verbs`.
- `required_verbs: ["ps.entry", "ef.rumour"]` unchanged on purpose: listing `ps.perk` would make an older Zoh Framework refuse the whole story (no rumours at all) instead of skipping one check.

### Docs

**File:** `docs/commissary.md` — Modified
- "The offer": Maimed bullet first in "They do not ask"; paragraph on an older Zoh Framework (skips the check, logs `unknown_verb: No driver registered for /ps.perk; the call is skipped`, asks as before).
- "Testing it": by-hand step on a Maimed run; points at Zoh Framework self-test check 25.

### Not changed (checked)

- `tools/zoh_members.py`: reads `src/ZohStory.cs` reflection lookups only; the verb adds none. Passes against the new and the old Zoh Framework.
- `tools/rumour_keys.py`: reads the header, lead-in rolls and keys; the gate adds no key. Passes.
- `src/SelfTest.cs` / `docs/self-tests.md`: simulated talks have no customer (`ZohStory.Talk` passes null on purpose) and stop at the food-thief gate; the Commissary offer is by-hand testing already, so no self-test or `sim.json` row covers the invite gates. None added.

---

## Verification

**Method:** NE tools; EF `ef-sim` lint and 4000-run digest on NE `master` vs this branch (same `ef-sim` binary); NE Release + `-p:SelfTests=true` builds (absolute `-p:GameManaged`, `-p:ZohApi`/`-p:ZohApi2`, scratch `-p:InstallDir`); scratch probe playing this `main.zoh` `@smalltalk_dismiss` as `foodThief` (60 runs, fake `ef.*` provider) on Zoh Framework `482b54b` (no verb) and on the new one.

**Result:**
```
rumour keys: 43 cards + 15 lead-ins (5 per moment), missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0 (3 lines take told_args)
zoh members: 15 lookups in src/ZohStory.cs against <new ZF>, 70 types read, problems: 0
zoh members: 15 lookups in src/ZohStory.cs against <ZF master before>, 69 types read, problems: 0
lint night_expeditions: 0 error(s), 31 warning(s)   (identical to master: no new warnings)
ef-sim run --runs 4000 --digest: 224 lines, 82 digest lines, byte-identical to master (diff exit 0)
Release, SelfTests=false: 0 warnings, 0 errors; SelfTests=true: 0 warnings, 0 errors
probe old ZF: maimed=False invites=49/60, maimed=True invites=47/60, warning "unknown_verb: No driver registered for /ps.perk; the call is skipped"
probe new ZF: maimed=False invites=45/60, maimed=True invites=0/60, warnings: none
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611291749-ps-perk-verb-patch.md | Zoh Framework dependency | none (already closed; ships first) |

---

## Notes

- Release order Zoh → EF → NE; Zoh Framework `master` with `/ps.perk` ships with this NE. With an older Zoh Framework the line is skipped with the `unknown_verb` warning each time the thief passes the first gate, and a Maimed player is asked as before.
- In game by hand: start a run with Maimed, send the food thief (self-test build button), trade, leave or dismiss: a rumour or nothing, never the offer.
