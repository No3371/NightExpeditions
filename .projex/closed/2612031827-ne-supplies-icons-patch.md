# Patch: Night Expeditions supplies as item icons

> **Status:** Complete
> **Author:** Claude Opus 5.5 (orchestrated subagent)
> **Parent:** 2612031706-ne-button-rows-and-tips-patch.md
> **Directive:** Switch Supplies from "row" to "icons" (Tactics stays "row"). User: "I don't like how supplies buttons are presented. I wonder can a button shows the item sprite directly, with the button text becoming the title of the hover popup".
> **Source Plan:** Direct
> **Result:** Success (offline); in-game look pending
> **Related Projex:** 2612031706-ne-button-rows-and-tips-patch.md; Expedition Framework 2612031825-group-icons-layout-patch.md (the `"icons"` layout)

---

## Summary

`night_base` sets `"group_layout": { "tactics": "row", "supplies": "icons" }`. Every supplies button whose action `uses` an item (the drugs, *Patch up*, *Reload*, the event hand-overs) is now a square of that item's picture, with the stack's count in the corner. Its label is the bold title of its hover tooltip. Supplies buttons with no item (*Sell*, the trade's deal button) are text buttons in the same group. The tooltip lines already open with the item's name, so Expedition Framework doesn't repeat it under the title. The docs that described supplies as rows now say so.

---

## Changes

### Layout

**File:** `ExpeditionFramework/areas.json`
**Change Type:** Modified
**What Changed:**
- `night_base.group_layout.supplies` changed from `"row"` to `"icons"`. The comment above it now explains the squares and the label as the tooltip title.

### Docs

**Files:** `README.md`, `docs/consumables.md`, `docs/extending.md`, `docs/rules.md`, `docs/testing.md`
**Change Type:** Modified
**What Changed:**
- README: the Expedition Framework 1.2.0 line names icon buttons.
- consumables.md: the drug buttons are item squares with the count when more than one; the dust is in the tactics row; what a dose does is in the hover, under the button's name.
- extending.md: the "Rows of buttons" bullet gives the new `group_layout`, and says a supplies button with `uses` becomes its item's picture while one with no item is a text button.
- rules.md: tactics form a row; supplies are item squares with counts; a square's tooltip opens with what the button does.
- testing.md: "The rows and icon buttons (`group_layout` ...) need Expedition Framework 1.2.0".

---

## Verification

**Method:** ef-sim built from Expedition Framework with the icons layout (fd2a91b's tree) and from the base before it (da389bb), both in scratch. `lint` and `run --digest --tally` on the NE working tree with `"icons"`, compared with the plain NE run.

**Result:**
```
lint night_expeditions (icons, EF with icons): 0 error(s), 0 warning(s)
run --digest --tally (icons) == run --digest --tally (row, before): byte-identical (ef-sim draws no UI)
lint with the EF before icons: 4 errors "must be \"list\" or \"row\"" (one per area inheriting night_base)
BH --with NE (HEAD snapshot): lint and digest byte-identical base vs after EF
```

**Status:** PASS (offline). In the game (after the user installs both): supplies show as item squares with "xN" counts, hovering shows the bold label then the lines, the deal and Sell buttons are text buttons in the group, and tactics stay a row.

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2612031706-ne-button-rows-and-tips-patch.md | Parent; set supplies to "row" | None (closed record) |

---

## Notes

- Needs an Expedition Framework with `"icons"`. An EF that knows `group_layout` but not `"icons"` fails to load the pack (a problem, not a warning). Both are unreleased 1.2.0 work, so install them together.
- Two supplies actions on the same item (for example two ways to use one drug) are two squares with the same picture, told apart by their tooltip titles.
