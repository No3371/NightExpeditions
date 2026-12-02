# Usage: python tools/matched.py <sim.json> <run --digest --tally output> [<ref table output> [<ref digest lines>]]
# Matched-set comparison of the Foundry against the Annex: every Annex row is paired with one Foundry row of the same
# config (kit, bot, runs, memory start/carry, days, intel, game; only area, seed and expect blocks may differ), or
# listed in EXCLUDED with a reason. Prints per-pair cleared/KO and gaps (Foundry - Annex), the matched-set means, the
# plain-config subset (information), the trade eye twins beside their base rows (information), the steadier gap
# (information) and the appended rows' tally (information).
# With ref files: checks the first len(ref) table rows (and digest lines) are byte-identical to the reference.
# Exit 0: gate met and refs identical | 1: KO gap < 3.0 pp or a ref line differs | 2: structural error.
import json
import sys

PAIRS = [  # (Annex row, Foundry row)
    (1, 2), (5, 42), (6, 8), (7, 9), (11, 43), (15, 44), (16, 18), (17, 19), (21, 45),
    (24, 46), (25, 47), (27, 48), (28, 49), (29, 50), (30, 51), (31, 52), (32, 53), (35, 54), (37, 55), (38, 56),
]
EXCLUDED = {  # Annex row -> reason
    59: "pinned side passage night (memory.ne_sim_branch): a coverage row, not a balance row",
    112: "lockdown row: inquiry length or blackout, own checks, not a gate row",
    113: "lockdown row: inquiry length or blackout, own checks, not a gate row",
    114: "lockdown row: inquiry length or blackout, own checks, not a gate row",
    115: "lockdown row: inquiry length or blackout, own checks, not a gate row",
    136: "trade row (dealing): own information block, not a gate row",
    137: "trade row (dealing): own information block, not a gate row",
    138: "trade row (dealing): own information block, not a gate row",
    143: "trade row (dealing): fence reference, own information block",
    145: "trade row (black lamp): own information block, not a gate row",
    157: "steadier row (Nerve): steadier gap information block, not a gate row",
    159: "steadier row (Nerve): steadier gap information block, not a gate row",
    179: "news pin: medical shortage in the Annex, own information block, not a gate row",
    180: "news pin: evidence locker break-in (Annex on alert), own information block, not a gate row",
    185: "news pin: the Annex's paper card (intel), own checks, not a gate row",
}
# (base row, twin row): a trade kit's row with no trade, and the same kit, area, bot, seed and runs with the trade's
# start (or its guide book, or its network upgrade) making val.trade_X read 1. Information only: a trade's numbers are a
# balance reading, not a gate, so they never change the exit code.
EYE_TWINS = [
    (82, 99), (83, 100), (84, 101), (87, 102), (88, 103), (89, 104), (92, 105), (93, 106), (94, 107),
    (97, 108), (98, 109), (97, 110), (83, 111),
    (10, 121), (10, 122), (10, 123), (86, 124), (96, 125), (85, 126), (95, 127), (3, 128), (8, 129), (10, 130),
]
# (Annex row, Foundry row) of the steadier bots, which press Steel yourself: careful's rules (steadier) and greedy's
# (steadier_p). Information only: the gate is defined on the rows whose players never steady, so the Foundry-over-Annex
# gap with Nerve in use is printed beside it and never changes the exit code. A gate pair was rejected: it would let a
# change to Nerve move the gate that the named rows hold steady.
INFO_PAIRS = [(157, 158), (159, 160)]
GATE_PP = 3.0
FIRST_NEW = 42  # rows from here on are the appended Foundry rows
SAME_EXCEPT = ("area", "seed", "expect")


def die(msg):
    print("ERROR " + msg)
    sys.exit(2)


def config(row):
    c = {k: v for k, v in row.items() if k not in SAME_EXCEPT}
    if "memory" in c:
        c["memory"] = {k: v for k, v in c["memory"].items() if k != "expect"}
        if not c["memory"]:
            del c["memory"]
    return c


def plain(row):
    return not any(k in row for k in ("memory", "days", "intel", "game"))


def label(row):
    kit = row["kit"] if isinstance(row["kit"], str) else "+".join(row["kit"])
    flags = [k for k in ("memory", "days", "intel", "game") if k in row]
    return f"{kit} {row['bot']}" + (" [" + ",".join(flags) + "]" if flags else "")


args = sys.argv[1:]
if len(args) not in (2, 3, 4):
    die("usage: matched.py <sim.json> <output> [<ref table> [<ref digest>]]")
sim = json.load(open(args[0], encoding="utf-8"))["runs"]
out = open(args[1], encoding="utf-8").read().splitlines()

tally_head = "tally: mean of run.NAME at run end"
if tally_head not in out:
    die("no tally block (run with --digest --tally)")
cut = out.index(tally_head)
table = [l for l in out[:cut] if l.startswith("ne_")]
digest = [l for l in out[:cut] if l.startswith("digest runs[")]
if len(table) != len(sim) or len(digest) != len(sim):
    die(f"rows: sim.json {len(sim)}, table {len(table)}, digest {len(digest)}")
names = out[cut + 1].split()[5:]
tally = {}
for l in out[cut + 2:]:
    # --checks prints its block after the tally, also one "runs[i]" line per row and check: the tally ends there.
    if l.startswith("checks:"):
        break
    if l.startswith("runs["):
        f = l.split()
        tally[int(f[0][5:-1])] = dict(zip(names, f[-len(names):]))

rows = []
for i, (l, r) in enumerate(zip(table, sim)):
    f = l.split()
    if f[0] != r["area"] or not digest[i].startswith(f"digest runs[{i}] {r['area']} "):
        die(f"runs[{i}] area mismatch")
    rows.append({"n": int(f[-4]), "clr": float(f[-3].rstrip("%")), "ko": float(f[-2].rstrip("%"))})

annex = [i for i, r in enumerate(sim) if r["area"] == "ne_annex"]
paired = [a for a, _ in PAIRS]
if sorted(paired + list(EXCLUDED)) != annex:
    die(f"Annex rows not covered exactly once: annex {annex}, paired {sorted(paired)}, excluded {sorted(EXCLUDED)}")
if len({f for _, f in PAIRS}) != len(PAIRS):
    die("a Foundry row is paired twice")
for a, f in PAIRS:
    if sim[f]["area"] != "ne_foundry":
        die(f"runs[{f}] is not a Foundry row")
    if config(sim[a]) != config(sim[f]):
        die(f"runs[{a}] and runs[{f}] differ beyond area/seed/expect")

ret = 0
if len(args) >= 3:
    ref_t = [l for l in open(args[2], encoding="utf-8").read().splitlines() if l.startswith("ne_")]
    ref_d = [] if len(args) == 3 else [l for l in open(args[3], encoding="utf-8").read().splitlines() if l.startswith("digest runs[")]
    same_t = sum(a == b for a, b in zip(ref_t, table))
    print(f"existing table rows identical: {same_t}/{len(ref_t)}")
    if ref_d:
        same_d = sum(a == b for a, b in zip(ref_d, digest))
        print(f"existing digest lines identical: {same_d}/{len(ref_d)}")
    else:
        same_d = 0
    if same_t != len(ref_t) or same_d != len(ref_d):
        ret = 1
    print()

runs = sorted({rows[i]["n"] for p in PAIRS for i in p})
print(f"matched pairs: {len(PAIRS)}, excluded Annex rows: {len(EXCLUDED)}, runs per row: {','.join(map(str, runs))}")
print(f"{'annex':9}{'foundry':9}{'config':52}{'A clr':>7}{'A KO':>7}{'F clr':>7}{'F KO':>7}{'d clr':>8}{'d KO':>7}")
for a, f in PAIRS:
    A, F = rows[a], rows[f]
    print(f"{'runs[' + str(a) + ']':9}{'runs[' + str(f) + ']':9}{label(sim[a]):52}"
          f"{A['clr']:7.1f}{A['ko']:7.1f}{F['clr']:7.1f}{F['ko']:7.1f}{F['clr'] - A['clr']:+8.1f}{F['ko'] - A['ko']:+7.1f}")
for a, why in sorted(EXCLUDED.items()):
    print(f"excluded runs[{a}] {label(sim[a])}: {why}")


def means(pairs, name):
    n = len(pairs)
    ac = sum(rows[a]["clr"] for a, _ in pairs) / n
    ak = sum(rows[a]["ko"] for a, _ in pairs) / n
    fc = sum(rows[f]["clr"] for _, f in pairs) / n
    fk = sum(rows[f]["ko"] for _, f in pairs) / n
    print(f"{name} ({n} pairs): Annex cleared {ac:.2f} KO {ak:.2f} | Foundry cleared {fc:.2f} KO {fk:.2f}"
          f" | gap cleared {fc - ac:+.2f} KO {fk - ak:+.2f}")
    return fk - ak


print()
gap = means(PAIRS, "matched set")
means([p for p in PAIRS if plain(sim[p[0]])], "plain configs (information)")
ok = round(gap, 2) >= GATE_PP
print(f"gate: matched Foundry KO - Annex KO = {gap:+.2f} pp, bar +{GATE_PP:.1f}: {'PASS' if ok else 'FAIL'}")
if not ok:
    ret = max(ret, 1)

if all(b < len(sim) and w < len(sim) for b, w in EYE_TWINS):
    print()
    print("trade eye twins (information)")
    print(f"{'base':10}{'twin':10}{'twin':68}{'B clr':>7}{'B KO':>7}{'T clr':>7}{'T KO':>7}{'d clr':>8}{'d KO':>7}")
    for b, w in EYE_TWINS:
        B, T = rows[b], rows[w]
        why = ",".join(sim[w].get("game", {})) or "kit " + sim[w]["kit"]
        print(f"{'runs[' + str(b) + ']':10}{'runs[' + str(w) + ']':10}{sim[w]['area'] + ' ' + label(sim[w]) + ' ' + why:68}"
              f"{B['clr']:7.1f}{B['ko']:7.1f}{T['clr']:7.1f}{T['ko']:7.1f}{T['clr'] - B['clr']:+8.1f}{T['ko'] - B['ko']:+7.1f}")

if all(a < len(sim) and f < len(sim) for a, f in INFO_PAIRS):
    print()
    print("steadier gap (information)")
    print(f"{'annex':10}{'foundry':10}{'config':52}{'A clr':>7}{'A KO':>7}{'F clr':>7}{'F KO':>7}{'d clr':>8}{'d KO':>7}")
    for a, f in INFO_PAIRS:
        A, F = rows[a], rows[f]
        print(f"{'runs[' + str(a) + ']':10}{'runs[' + str(f) + ']':10}{label(sim[a]):52}"
              f"{A['clr']:7.1f}{A['ko']:7.1f}{F['clr']:7.1f}{F['ko']:7.1f}{F['clr'] - A['clr']:+8.1f}{F['ko'] - A['ko']:+7.1f}")
    means(INFO_PAIRS, "steadier set (information)")

new = [f for _, f in PAIRS if f >= FIRST_NEW]
if new and all(f in tally for f in new):
    print()
    print("tally of appended Foundry rows (information): " + " ".join(names))
    for f in new:
        print(f"runs[{f}] {label(sim[f]):52}" + " ".join(f"{tally[f][k]:>{max(len(k), 8)}}" for k in names))
sys.exit(ret)
