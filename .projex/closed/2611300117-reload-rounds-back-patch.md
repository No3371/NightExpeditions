# Patch: Reload Rounds Come Back

> **Status:** Complete
> **Author:** Claude Opus 5.5 (agent)
> **Parent:** Orchestrator
> **Directive:** User accepted the follow-up ("both accept, patch"): NE text saying a kind-change reload wastes the loaded rounds should say they come back as ammo, with 1–3 loose ones lost
> **Source Plan:** Direct
> **Related Projex:** Expedition Framework `d5f96e7` (FIFO magazine; kind change returns rounds as ammo) and `8eb357c` (overflow onto the ground)
> **Result:** Success

---

## Summary

Since Expedition Framework `d5f96e7`, a reload with another kind of ammo takes the gun's rounds out and hands them back as ammo items (one per 4 rounds of one ammo, the odd 1 to 3 lost), and EF logs what came back. NE still said the rounds were dumped or discarded. Two lines reworded in en, ja and zh; keys, args and `kit.json` unchanged.

## Changes (changelog)

NE has no CHANGELOG; this is its entry.

- **Changed:** a reload with another kind of ammo now says the chambered rounds go back as ammo, with the odd 1 to 3 lost, instead of being dumped (`ne_reload_waste`) or discarded (`ne_action_reload_waste_info`).

| Key | en | ja | zh |
|---|---|---|---|
| `ne_reload_waste` | Thumbing {2} chambered rounds out, you slam {1} into {0}. They go back as ammo, all but the odd one to three that roll off into the dark. | 残っていた{2}発を抜き、新しく{1}を{0}に装填した。抜いた弾は弾薬に戻したが、半端な1～3発は闇に転がっていった。 | 你退出膛内剩下的 {2} 发子弹，换上一匣 {1} 装入 {0}。退出的子弹收回成弹药，只有零散的一到三发滚进了黑暗里。 |
| `ne_action_reload_waste_info` | Unloads {0} chambered rounds back as ammo; 1–3 loose ones are lost | 装填中の {0} 発を弾薬に戻す（半端な1～3発は失う） | 退出膛内已装填的 {0} 发子弹，收回成弹药（零散的 1–3 发会丢失） |

No value has leading or trailing spaces, so none needs quoting. Searched en/ja/zh, `ExpeditionFramework/*.json`, README, docs and workshop descriptions for other dump/discard/waste wording about reloading: none.

## Verification

- `ef-sim lint --strict` (EF main): 0 errors, 31 warnings, same lines as before.
- `ef-sim run --digest`: 82 digests; the 3 random-run digests (sump, annex, foundry) change, and only because of the reworded en line: with the old en.csv put back the output is byte-identical to master's. No digest is stored in the repo.
- `tools/rumour_keys.py`: 43 cards + 15 lead-ins, missing 0, never said 0, mismatches 0.
- Release build: 0 warnings, 0 errors; ScanCheck HARD FLAGS 0, PENDING 0, CAPABILITIES none. The built en.csv has the new line.
