"""Checks that every told intel card has its rumour line.

Reads ExpeditionFramework/areas.json (comments stripped), takes every intel slot with "told": true from the
template each area extends (or the area's own intel), and for every pick in that slot's pool of that area builds
rumour_<area>_<slot>_<pick>, the key template Stories/main.zoh passes to /ef.rumour. Those keys and the three
lead-ins must exist in Localization/en.csv and zh.csv. Lint cannot do this: the key is built from a template at
run time, like the ne_forecast_{run.$pick}_* keys. Exit 1 and list what is missing.

    python tools/rumour_keys.py            (from the pack folder)
"""
import json, re, sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
TEMPLATE = "rumour_{area}_{slot}_{pick}"
LEAD_INS = ["rumour_lead_arrive", "rumour_lead_done", "rumour_lead_dismiss"]


def load_json(path):
    text = re.sub(r"^\s*//.*$", "", path.read_text(encoding="utf-8"), flags=re.M)
    return json.loads(text)


def csv_keys(path):
    return {line.split(",", 1)[0] for line in path.read_text(encoding="utf-8").splitlines()
            if line and not line.startswith("#")}


def expected(areas):
    keys = set(LEAD_INS)
    for area_id, area in areas["areas"].items():
        intel = area.get("intel") or areas["templates"][area["extends"]]["intel"]
        for slot in intel:
            if not slot.get("told"):
                continue
            for pick in area["pools"].get(slot["pool"], []):
                keys.add(TEMPLATE.format(area=area_id, slot=slot["id"], pick=pick))
    return keys


def main():
    want = expected(load_json(ROOT / "ExpeditionFramework" / "areas.json"))
    missing = {}
    for lang in ("en", "zh"):
        have = csv_keys(ROOT / "Localization" / f"{lang}.csv")
        gone = sorted(want - have)
        if gone:
            missing[lang] = gone
    print(f"rumour keys: {len(want) - len(LEAD_INS)} cards + {len(LEAD_INS)} lead-ins, "
          f"missing: {sum(len(v) for v in missing.values())}")
    for lang, gone in missing.items():
        for key in gone:
            print(f"  {lang}: {key}")
    return 1 if missing else 0


if __name__ == "__main__":
    sys.exit(main())
