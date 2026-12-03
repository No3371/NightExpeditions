# Usage: python tools/loot_worth.py <ExpeditionFramework dir> [--run <run --digest --tally output> --sim <sim.json>] [--check]
# What a find is worth, exactly (no sampling): each tier table is expanded into leaf probabilities and priced at the
# game's base unit values. ef-sim knows no item value (found items go to the ground pile, never to a bot), so loot
# changes are measured here and the matched gate measures fights.
#   worth <table> area=<n> <x.x>           mean base value of one draw at that run.area_no
#   share <table> area=<n> supplies=...     mass through ne_supplies, ne_arms, accessCardTable, the Sump's water and
#                                           food, and the nested core of the tier below
#   night <area> deeper_avg= items= jackpot_mean=
#                                           a cleared night: 6 room finds (each rolling deeper at the floor average of
#                                           val.deeper) and 3 boss finds a table up, plus the mean jackpot (75%)
#   careful <area> row= credits= clear= other= night=
#                                           with --run/--sim: the careful SMG row's credits beside the jackpot, so the
#                                           night total adds the credits a cleared night finds outside the boss room
#   --check                                 no area's slice (an entry gated on run.area_no) reaches another area
# The tool prices an ordinary night: news entries (val.news_*) read false, mods read absent. Exit 0 ok | 1 check
# failed | 2 a table, condition or item the tool cannot price.
import json
import re
import sys
from pathlib import Path

# Base unit value of each item a tier table reaches: the game's item factories (the method each Add("<id>", ...) names
# in Assembly-CSharp sets unitValue or calls SetValue). A liquid fill is not priced: a bottle is worth its bottle.
VALUES = {
    "small_pistol_ammo": 20, "heavy_pistol_ammo": 30, "small_pistol_ammo_p": 26, "heavy_pistol_ammo_p": 36,
    "bandage_item": 8, "topical_bandage_item": 16, "hemostatic_bandage_item": 16,
    "printed_gun": 40, "handmade_pistol": 120, "heavy_handmade_pistol": 160, "combat_knife": 75,
    "glock_receiver": 200, "smg": 280, "shotgun": 310,
    "small_bottled_water": 4, "bottled_water": 5, "water_tablet": 6, "water_filter": 25, "hydroreed_filter": 20,
    "uv_filter": 150, "cup_noodle": 20, "cat_bar": 15, "li_eat_snackbar": 17, "processed_cheese": 20,
    "scrap_metal": 10, "metal_ingot": 50, "system_module_overclock": 100, "common_electronic": 33,
    "furnace_module_blast": 150,
    "skincare_cream": 500, "pheromone_perfume": 200, "neuroactive_perfume": 150, "bottled_water_premium": 325,
    "box_tampon": 100, "blue_blood_bag": 250, "nudka": 85, "water_filter_adv": 350, "portable_water_purifier": 325,
    "revolver": 240, "stun_gun": 250, "stun_baton": 165, "combat_machete": 185, "silencer2": 90, "laser2": 100,
    "match_barrel": 75, "mag_10mm_smg_box": 85, "armor_lining": 60, "large_purple_injector": 160, "black_injector": 350,
}
# Mean base value of one draw from each of the game's own loot tables (its LootTable assets, weights times the same
# unit values).
TABLE_MEANS = {
    "junkTable": 5, "materialTable": 21, "householdTable": 25, "toolTable": 59, "medicalTable": 35,
    "makeshiftWeaponTable": 24, "t1moduleTable": 70, "t2moduleTable": 90, "allModuleTable": 80,
    "accessCardTable": 75, "packedFoodTable": 20,
}
WORTH = [("ne_tier0", 1), ("ne_tier1", 1), ("ne_tier1", 2), ("ne_tier2", 2), ("ne_tier2", 3), ("ne_arms", 0)]
SHARES = WORTH[:5]
EXTRA = [("ne_core0", 0), ("ne_core1", 0), ("ne_core2", 0), ("ne_core3", 0), ("ne_tier3", 6)]
AREAS = ["ne_sump", "ne_annex", "ne_foundry"]
CAREFUL_KIT = {"ne_sump": "smg", "ne_annex": "smg-5med", "ne_foundry": "smg-5med"}
FLAGS = ("memory", "days", "intel", "game", "traits", "lockdowns")


def die(msg):
    print("ERROR " + msg)
    sys.exit(2)


def load_json(path):
    return json.loads(re.sub(r"^\s*//.*$", "", path.read_text(encoding="utf-8"), flags=re.M))


def gate(entry):
    """The run.area_no an entry is gated on, as (op, n), or None."""
    m = re.fullmatch(r"run\.area_no (==|!=) (\d+)", entry.get("when", ""))
    return (m.group(1), int(m.group(2))) if m else None


def holds(when, area):
    if when is None:
        return True
    m = re.fullmatch(r"run\.area_no (==|!=) (\d+)", when)
    if m:
        return (area == int(m.group(2))) == (m.group(1) == "==")
    if when == "mod(gunsmith_expansion)":
        return False
    m = re.fullmatch(r"(!?)val\.news_\w+", when)
    if m:
        return m.group(1) == "!"
    die(f"cannot read when: {when}")


def entries(loot, name, area):
    if name not in loot:
        die(f"no table {name}")
    out = []
    for i, e in enumerate(loot[name]["items"]):
        if not holds(e.get("when"), area):
            continue
        if "item" in e:
            key = "item:" + e["item"]
        elif "table" in e:
            key = "table:" + e["table"]
        elif "loot" in e:
            key = "loot:" + e["loot"]
        else:
            die(f"{name}: entry with no item, table or loot")
        out.append((key, e.get("weight", 1), i))
    if not out:
        die(f"{name} at area {area} rolls nothing")
    return out


def expand(loot, name, area, p=1.0, acc=None):
    """Probability mass through every node (loot:, table:, item:) reached from one draw of the table."""
    acc = {} if acc is None else acc
    es = entries(loot, name, area)
    total = sum(w for _, w, _ in es)
    for key, w, i in es:
        q = p * w / total
        acc[key] = acc.get(key, 0.0) + q
        acc[(name, i)] = acc.get((name, i), 0.0) + q
        if key.startswith("loot:"):
            expand(loot, key[5:], area, q, acc)
    return acc


def worth(loot, name, area):
    v = 0.0
    for key, q in expand(loot, name, area).items():
        if not isinstance(key, str):
            continue
        if key.startswith("item:"):
            if key[5:] not in VALUES:
                die(f"no value for {key[5:]}")
            v += q * VALUES[key[5:]]
        elif key.startswith("table:"):
            if key[6:] not in TABLE_MEANS:
                die(f"no mean for {key[6:]}")
            v += q * TABLE_MEANS[key[6:]]
    return v


def share_line(loot, name, area):
    m = expand(loot, name, area)
    n = int(name[-1]) if name[-1].isdigit() else 0
    below = m.get(f"loot:ne_core{n - 1}", 0.0) if n > 0 else 0.0
    parts = [("supplies", m.get("loot:ne_supplies", 0.0)), ("arms", m.get("loot:ne_arms", 0.0)),
             ("cards", m.get("table:accessCardTable", 0.0)), ("sump_water", m.get("loot:ne_sump_water", 0.0)),
             ("sump_food", m.get("loot:ne_sump_food", 0.0)), ("core_below", below)]
    return f"share {name} area={area} " + " ".join(f"{k}={v:.3f}" for k, v in parts)


def nights(loot, areas):
    out = {}
    for name in AREAS:
        v = areas[name]["vars"]
        f, tier, no = v["floors"], v["loot_tier"], v["area_no"]
        r = f + 1
        deeper = sum(50 * d * d // (r * r) for d in range(1, f + 1)) / f
        home = worth(loot, f"ne_tier{tier}", no)
        up = worth(loot, f"ne_tier{min(2, tier + 1)}", no)
        items = 6 * (home + deeper / 100 * (up - home)) + 3 * up
        out[name] = (deeper, items, v["jackpot"] * 75 // 100)
    return out


def reachable(loot, name, seen=None):
    seen = set() if seen is None else seen
    if name in seen:
        return seen
    seen.add(name)
    for e in loot[name]["items"]:
        if "loot" in e:
            reachable(loot, e["loot"], seen)
    return seen


def check(loot):
    bad = []
    for core in (f"ne_core{n}" for n in range(4)):
        if core not in loot:
            continue
        for t in reachable(loot, core):
            if t.startswith("ne_sump_"):
                bad.append(f"{core} reaches {t}")
            for e in loot[t]["items"]:
                if gate(e):
                    bad.append(f"{core} reaches {t}, whose entry {e.get('item') or e.get('table') or e.get('loot')} is gated on run.area_no")
    for tier in (f"ne_tier{n}" for n in range(1, 4)):
        if tier not in loot:
            continue
        for area in (2, 3, 6):
            m = expand(loot, tier, area)
            for t in ("loot:ne_sump_water", "loot:ne_sump_food"):
                if m.get(t, 0.0) > 0:
                    bad.append(f"{tier} at area {area} reaches {t[5:]}")
        for area in (1, 2, 6):
            m = expand(loot, tier, area)
            for key, q in m.items():
                if isinstance(key, str):
                    continue
                t, e = key[0], loot[key[0]]["items"][key[1]]
                if gate(e) == ("==", 3) and q > 0:
                    bad.append(f"{tier} at area {area} reaches the Foundry's {e.get('item') or e.get('table') or e.get('loot')} in {t}")
    for b in bad:
        print("check slices: " + b)
    if not bad:
        print("check slices: ok")
    return not bad


def careful(path_run, path_sim, night):
    sim = json.load(open(path_sim, encoding="utf-8"))["runs"]
    out = open(path_run, encoding="utf-8").read().splitlines()
    head = "tally: mean of run.NAME at run end"
    if head not in out:
        die("no tally block (run with --digest --tally)")
    cut = out.index(head)
    table = [l for l in out[:cut] if l.startswith("ne_")]
    if len(table) != len(sim):
        die(f"rows: sim.json {len(sim)}, table {len(table)}")
    names = out[cut + 1].split()[5:]
    tally = {}
    for l in out[cut + 2:]:
        if l.startswith("checks:"):
            break
        if l.startswith("runs["):
            f = l.split()
            tally[int(f[0][5:-1])] = dict(zip(names, f[-len(names):]))
    for name in AREAS:
        row = next((i for i, r in enumerate(sim) if r["area"] == name and r["bot"] == "careful"
                    and r["kit"] == CAREFUL_KIT[name] and not any(k in r for k in FLAGS)), None)
        if row is None:
            die(f"no careful {CAREFUL_KIT[name]} row in {name}")
        clear = float(table[row].split()[-3].rstrip("%"))
        credits = float(tally[row]["credits_found"])
        _, items, jackpot = night[name]
        other = credits - clear / 100 * jackpot
        print(f"careful {name} row={row} credits={credits:.1f} clear={clear:.1f} other={other:.1f} "
              f"night={items + jackpot + other:.0f}")


def main():
    args = sys.argv[1:]
    if not args:
        die("usage: loot_worth.py <ExpeditionFramework dir> [--run <output> --sim <sim.json>] [--check]")
    root = Path(args[0])
    loot = load_json(root / "loot.json")["loot"]
    areas = load_json(root / "areas.json")["areas"]
    if "--check" in args:
        sys.exit(0 if check(loot) else 1)
    for name, area in WORTH + [x for x in EXTRA if x[0] in loot]:
        print(f"worth {name} area={area} {worth(loot, name, area):.1f}")
    for name, area in SHARES:
        print(share_line(loot, name, area))
    night = nights(loot, areas)
    for name in AREAS:
        deeper, items, jackpot = night[name]
        print(f"night {name} deeper_avg={deeper:.1f} items={items:.0f} jackpot_mean={jackpot}")
    if "--run" in args or "--sim" in args:
        if "--run" not in args or "--sim" not in args:
            die("--run and --sim go together")
        careful(args[args.index("--run") + 1], args[args.index("--sim") + 1], night)


main()
