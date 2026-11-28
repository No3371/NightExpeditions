"""Checks that every told intel card has its rumour line, and that the lead-ins are all there.

Reads ExpeditionFramework/areas.json (comments stripped), takes every intel slot with "told": true from the
template each area extends (or the area's own intel), and for every pick in that slot's pool of that area builds
rumour_<area>_<slot>_<pick>, the key template ZohFramework/main.zoh passes to /ef.rumour. Those keys and the lead-ins,
rumour_lead_<moment>_1 to _N, must exist in Localization/en.csv, zh.csv and ja.csv. Lint cannot do this: the keys are built
at run time, like the ne_forecast_{run.$pick}_* keys.

A slot's "told_args" are the arguments Expedition Framework fills the customer's line with, {0} first, so each of its
lines must hold exactly {0} to {n-1} in every language (a missing one drops the code, a stray one shows as written);
the lines of any other slot, and the lead-ins, must hold none.

The number of lead-ins per moment is written in three places that nothing else ties together: here, the /rand roll
of each small-talk entry in ZohFramework/main.zoh, and LeadIns in src/SelfTest.cs. A roll wider than the CSV shows a bare
key in the game; a narrower one leaves a line nobody says. So the story and the self-test are read as text and must
name the same number, and a CSV line numbered past it is reported.

The moments come from the "at" map of the story header's smalltalk line, read here as text: each name with its own
percent. A name ending in _after_deal (done_after_deal, dismiss_after_deal) runs the plain moment's entry, only after
a deal with the customer, so it is checked as that moment. Every moment has to keep its entry and its lead-ins whether
the header names it or not, so that letting rumours come at any time is an edit of the map and nothing else; the
second result line says what the header has, in the order Zoh Framework's log uses.

The header's "customers" says who Zoh Framework may roll for this story: the names in "include" (default regular)
minus the names in "except". As in Zoh Framework, an entry is regular, another mod's list (mod:name), a list of
ZohFramework/customer_lists.txt (bare or as night_expeditions:name), or else a customer id; a bare word that is a list
of the file means the list. The pack relies on it to keep tourists from passing rumours on, so it must be there, a
night_expeditions:name in "include" must be a list of the file, and each tourist id must be left out by every
included entry (following base: inside the file) or by some "except" entry. A list of another mod cannot be read
from here, so in "include" it counts as holding the tourists and in "except" as removing none. The third result line
says what the header names.

Exit 1 and list what is wrong.

    python tools/rumour_keys.py            (from the pack folder)
"""
import json, re, sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
TEMPLATE = "rumour_{area}_{slot}_{pick}"
MOMENTS = ["arrive", "done", "dismiss"]
AFTER_DEAL = "_after_deal"
# What the "at" map may name, in the order Zoh Framework lists them: arrive has no conditional name, no deal can have happened then.
NAMES = MOMENTS + [moment + AFTER_DEAL for moment in MOMENTS if moment != "arrive"]
LEAD_INS_PER_MOMENT = 5
LEAD_INS = [f"rumour_lead_{moment}_{n}" for moment in MOMENTS for n in range(1, LEAD_INS_PER_MOMENT + 1)]
MOD_ID = "night_expeditions"
# The passing visitors among Zoh Framework's regular customers; they have no word of the night routes.
TOURISTS = ["cluelessTouristBuyer", "touristJunkSouvenirBuyer", "touristWeaponSouvenirBuyer"]


def load_json(path):
    text = re.sub(r"^\s*//.*$", "", path.read_text(encoding="utf-8"), flags=re.M)
    return json.loads(text)


def csv_lines(path):
    return dict(line.split(",", 1) if "," in line else (line, "") for line in path.read_text(encoding="utf-8").splitlines()
                if line and not line.startswith("#"))


def expected(areas):
    """Every key the story may say, with how many told_args its line takes."""
    keys = dict.fromkeys(LEAD_INS, 0)
    for area_id, area in areas["areas"].items():
        intel = area.get("intel") or areas["templates"][area["extends"]]["intel"]
        for slot in intel:
            if not slot.get("told"):
                continue
            for pick in area["pools"].get(slot["pool"], []):
                keys[TEMPLATE.format(area=area_id, slot=slot["id"], pick=pick)] = len(slot.get("told_args", []))
    return keys


def placeholder_mismatches(lang, lines, want):
    wrong = []
    for key, count in sorted(want.items()):
        if key not in lines:
            continue
        found = sorted({int(n) for n in re.findall(r"\{(\d+)\}", lines[key])})
        if found != list(range(count)):
            wrong.append(f"{lang}: {key} has placeholders {found or 'none'}, its slot's told_args give {list(range(count)) or 'none'}")
    return wrong


def small_talk(story):
    """The header's smalltalk setting (the whole map: "at", "customers"), or None when it cannot be read."""
    header = story.split("===", 1)[0]
    line = re.search(r"^smalltalk:\s*(\{.*\});\s*$", header, flags=re.M)
    if not line:
        return None
    try:
        setting = json.loads(line.group(1))
    except ValueError:
        return None
    return setting if isinstance(setting, dict) else None


def list_sections(text):
    """The lists of a customer_lists.txt: name to {"base", "add", "remove"}. "#" starts a comment."""
    sections, current = {}, None
    for line in text.splitlines():
        line = line.split("#", 1)[0].strip()
        if not line:
            continue
        if line.startswith("[") and line.endswith("]"):
            current = sections.setdefault(line[1:-1].strip(), {"base": None, "add": [], "remove": []})
        elif current is None:
            continue
        elif line.startswith("base:"):
            current["base"] = line[len("base:"):].strip()
        elif line.startswith("-"):
            current["remove"].append(line[1:].strip())
        else:
            current["add"].append(line)
    return sections


def own_list(name, sections):
    """The section a list name means in this mod's header or file, or None for regular, ids and other mods' lists."""
    if name.startswith(MOD_ID + ":"):
        name = name[len(MOD_ID) + 1:]
    return sections.get(name) if ":" not in name else None


def holds(name, customer, sections, seen=()):
    """Whether an include name can reach the customer. regular holds every tourist; another mod's list is unknown
    here and counts as holding it; an unknown own list and a base cycle hold nothing, as in Zoh Framework."""
    if name == "regular" or ":" in name and not name.startswith(MOD_ID + ":"):
        return True
    section = own_list(name, sections)
    if section is None:
        return name == customer
    if id(section) in seen or customer in section["remove"]:
        return False
    if customer in section["add"]:
        return True
    return section["base"] is not None and holds(section["base"], customer, sections, seen + (id(section),))


def leaves_out(name, customer, sections):
    """Whether an except name removes the customer. Another mod's list is unknown here and removes nobody."""
    if ":" in name and not name.startswith(MOD_ID + ":"):
        return False
    return holds(name, customer, sections)


def customers_mismatches(customers, sections):
    """What is wrong with the header's "customers": its shape, unknown own lists, tourists it lets through."""
    where = "ZohFramework/main.zoh: smalltalk customers"
    if customers is None:
        return ['ZohFramework/main.zoh: smalltalk has no "customers"; tourists would pass rumours on']
    if not isinstance(customers, dict) or set(customers) - {"include", "except"}:
        return [f'{where} must be a map with only "include" and "except"']
    include = customers.get("include", ["regular"])
    excluded = customers.get("except", [])
    for key, names in (("include", include), ("except", excluded)):
        if not isinstance(names, list) or not all(isinstance(n, str) for n in names):
            return [f'{where} "{key}" must be a list of names']
    # A bare word that is no list is a customer id to Zoh Framework, so only a namespaced name of this mod can miss.
    wrong = [f'{where} names "{name}", which is no list in ZohFramework/customer_lists.txt'
             for name in include if name.startswith(MOD_ID + ":") and own_list(name, sections) is None]
    for tourist in TOURISTS:
        if not any(leaves_out(name, tourist, sections) for name in excluded) \
                and any(holds(name, tourist, sections) for name in include):
            wrong.append(f"{where}: a tourist can pass rumours on: {tourist}")
    return wrong


def describe_customers(customers, sections):
    """The header's customers for the result line: each included list with its base and changes, then "except"."""
    parts = []
    for name in customers.get("include", ["regular"]):
        section = own_list(name, sections)
        if section is None:
            parts.append(name if name == "regular" or ":" in name else f"{name} (customer id)")
            continue
        said = [f"base {section['base']}"] if section["base"] else []
        said += [f"adds {', '.join(section['add'])}"] if section["add"] else []
        said += [f"removes {', '.join(section['remove'])}"] if section["remove"] else []
        parts.append(f"{name} ({', '.join(said) or 'empty'})")
    text = "; ".join(parts) or "nobody"
    return text + (f"; except {', '.join(customers['except'])}" if customers.get("except") else "")


def story_mismatches(story):
    """Where the story or the self-test names another number of lead-ins than this script."""
    wrong = []
    for moment in MOMENTS:
        # /rand leaves its max out, so the entry rolls 1 to N with "/rand 1, N + 1".
        entry = re.search(rf"^@smalltalk_{moment}\b(.*?)(?=^@|\Z)", story, flags=re.M | re.S)
        roll = entry and re.search(r"^/rand 1, (\d+); -> \*lead;", entry.group(1), flags=re.M)
        says = entry and f'/converse "rumour_lead_{moment}_${{*lead}}";' in entry.group(1)
        if not roll or not says:
            wrong.append(f"ZohFramework/main.zoh: @smalltalk_{moment} does not roll and say rumour_lead_{moment}_<n>")
        elif int(roll.group(1)) - 1 != LEAD_INS_PER_MOMENT:
            wrong.append(f"ZohFramework/main.zoh: @smalltalk_{moment} rolls 1 to {int(roll.group(1)) - 1}, "
                         f"expected 1 to {LEAD_INS_PER_MOMENT}")
    self_test = ROOT / "src" / "SelfTest.cs"
    found = re.search(r"const int LeadIns = (\d+);", self_test.read_text(encoding="utf-8"))
    if not found or int(found.group(1)) != LEAD_INS_PER_MOMENT:
        wrong.append(f"src/SelfTest.cs: LeadIns is {found.group(1) if found else 'missing'}, "
                     f"expected {LEAD_INS_PER_MOMENT}")
    return wrong


def main():
    want = expected(load_json(ROOT / "ExpeditionFramework" / "areas.json"))
    missing = {}
    unsaid = {}
    placeholders = []
    for lang in ("en", "zh", "ja"):
        lines = csv_lines(ROOT / "Localization" / f"{lang}.csv")
        have = set(lines)
        placeholders += placeholder_mismatches(lang, lines, want)
        gone = sorted(set(want) - have)
        if gone:
            missing[lang] = gone
        extra = sorted(key for key in have if key.startswith("rumour_lead_") and key not in want)
        if extra:
            unsaid[lang] = extra
    story = (ROOT / "ZohFramework" / "main.zoh").read_text(encoding="utf-8")
    wrong = story_mismatches(story)
    setting = small_talk(story)
    talk = setting.get("at") if setting is not None else None
    if not isinstance(talk, dict):
        wrong.append('ZohFramework/main.zoh: the header has no readable smalltalk line with an "at" map')
        described = "unreadable"
    else:
        for name, percent in talk.items():
            if name not in NAMES:
                wrong.append(f"ZohFramework/main.zoh: smalltalk at names {name!r}, which is none of {', '.join(NAMES)}")
            elif type(percent) is not int or not 0 <= percent <= 100:
                wrong.append(f"ZohFramework/main.zoh: smalltalk at gives {name} {percent!r}, not a whole number from 0 to 100")
        # 0 is the same as leaving the moment out.
        on = [name for name in NAMES if type(talk.get(name)) is int and 0 < talk[name] <= 100]
        if not on:
            wrong.append("ZohFramework/main.zoh: smalltalk at turns no moment on")
        described = ", ".join(f"{name} {talk[name]}%" for name in on) or "off"
    who = None
    if setting is not None:
        lists_file = ROOT / "ZohFramework" / "customer_lists.txt"
        sections = list_sections(lists_file.read_text(encoding="utf-8")) if lists_file.exists() else {}
        customers = setting.get("customers")
        found = customers_mismatches(customers, sections)
        wrong += found
        if not found:
            who = describe_customers(customers, sections)
    print(f"rumour keys: {len(want) - len(LEAD_INS)} cards + {len(LEAD_INS)} lead-ins "
          f"({LEAD_INS_PER_MOMENT} per moment), missing: {sum(len(v) for v in missing.values())}, "
          f"never said: {sum(len(v) for v in unsaid.values())}, story mismatches: {len(wrong)}, "
          f"placeholder mismatches: {len(placeholders)} ({sum(1 for n in want.values() if n)} lines take told_args)")
    print(f"small talk in the story header: {described}")
    if who:
        print(f"small talk customers: {who}")
    for lang, gone in missing.items():
        for key in gone:
            print(f"  {lang}: missing {key}")
    for lang, extra in unsaid.items():
        for key in extra:
            print(f"  {lang}: {key} is a lead-in the story never says")
    for line in wrong + placeholders:
        print(f"  {line}")
    return 1 if missing or unsaid or wrong or placeholders else 0


if __name__ == "__main__":
    sys.exit(main())
