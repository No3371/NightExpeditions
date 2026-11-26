"""Checks that what the self-test reaches in Zoh Framework by reflection is still there, in the shape it is called with.

src/ZohStory.cs has no reference to Zoh Framework: it names each type, field, property and method by a string and calls
the methods through MethodInfo.Invoke, so no compiler sees a rename or a changed parameter list. In the game such a
change shows only when the self-test runs, as a failed check (TargetParameterCountException, a lookup that gives null,
AmbiguousMatchException). This reads ZohStory.cs and Zoh Framework's C# source as text and checks every lookup:

- the type exists, in its namespace and, for an Outer+Inner name, nested in its outer type;
- GetField names a field, GetProperty a property, and GetMethod exactly one method (an overload makes it ambiguous);
- every Invoke of the method passes as many arguments as the method has parameters, optional ones included, since
  MethodInfo.Invoke fills none in;
- every DynamicInvoke of the delegate the method returns passes as many arguments as its Func<...> or Action<...> takes.

The lookups under #if SELFTEST are checked with the rest. A method lookup that ZohStory.cs tests for null and answers
with NotSupportedException is one the self-test skips on an older Zoh Framework, so its absence is listed, not counted
as a problem. Argument types are not compared, only counts.

Exit 1 and list what is wrong; exit 2 when the Zoh Framework folder has no src/.

    python tools/zoh_members.py [<Zoh Framework folder>]    (from the pack folder; default ../ZohFramework)
"""
import re, sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
STORY = ROOT / "src" / "ZohStory.cs"
ASSEMBLY = "ZohFramework"
LOOKUP = re.compile(r'Type\.GetType\("([^"]+)"(?:\s*,\s*true)?\)(?:\.Get(Method|Field|Property)\("(\w+)"[^)]*\))?')
TYPE_DECL = re.compile(r"\b(class|struct|interface|enum|record)\s+(\w+)")
NAMESPACE = re.compile(r"\bnamespace\s+([\w.]+)\s*([;{])")
OPENERS = {"(": ")", "<": ">", "[": "]", "{": "}"}


def skip_string(text, i):
    """Index just past the string or char literal starting at i ('"', '@"', '$"', '$@"', '"""' or "'")."""
    if text.startswith('"""', i):
        return text.index('"""', i + 3) + 3
    j = i
    verbatim = interpolated = False
    while text[j] in "@$":
        verbatim |= text[j] == "@"
        interpolated |= text[j] == "$"
        j += 1
    quote = text[j]
    j += 1
    while j < len(text):
        c = text[j]
        if c == "\\" and not verbatim:
            j += 2
            continue
        if c == quote:
            if verbatim and text.startswith(quote * 2, j):
                j += 2
                continue
            return j + 1
        if interpolated and c == "{":
            if text.startswith("{{", j):
                j += 2
                continue
            j = skip_code(text, j + 1, "}")
        j += 1
    return j


def skip_code(text, i, closer):
    """Index of the closer that ends the code starting at i, stepping over nested braces and literals."""
    depth = 0
    while i < len(text):
        c = text[i]
        if c in "\"'" or (c in "@$" and i + 1 < len(text) and text[i + 1] in "\"@$"):
            i = skip_string(text, i)
            continue
        if c == "{":
            depth += 1
        elif c == "}":
            if depth == 0 and closer == "}":
                return i
            depth -= 1
        i += 1
    return i


def clean(text, keep_strings):
    """The source without comments or preprocessor lines, its literals emptied to "" unless keep_strings."""
    out = []
    i = 0
    while i < len(text):
        c = text[i]
        if text.startswith("//", i):
            i = text.find("\n", i)
            i = len(text) if i < 0 else i
        elif text.startswith("/*", i):
            i = text.index("*/", i) + 2
            out.append(" ")
        elif c in "\"'" or (c in "@$" and i + 1 < len(text) and text[i + 1] in "\"@$"):
            end = skip_string(text, i)
            out.append(text[i:end] if keep_strings else ('""' if c != "'" else "''"))
            i = end
        else:
            out.append(c)
            i += 1
    return re.sub(r"^[ \t]*#.*$", "", "".join(out), flags=re.M)


def braces(text):
    """Each "{" index mapped to the index of its "}"."""
    pairs, stack = {}, []
    for i, c in enumerate(text):
        if c == "{":
            stack.append(i)
        elif c == "}" and stack:
            pairs[stack.pop()] = i
    return pairs


def split_top(text, sep=","):
    """text split at each sep outside (), <>, [] and {}; empty text gives no parts."""
    parts, depth, start = [], 0, 0
    for i, c in enumerate(text):
        if c in "(<[{":
            depth += 1
        elif c in ")>]}":
            depth -= 1
        elif c == sep and depth == 0:
            parts.append(text[start:i])
            start = i + 1
    parts.append(text[start:])
    return [p.strip() for p in parts] if text.strip() else []


def collapse(body):
    """The body with every nested { ... } block emptied to {}, so only its own declarations are left."""
    out, depth = [], 0
    for c in body:
        if c == "{":
            if depth == 0:
                out.append("{}")
            depth += 1
        elif c == "}":
            depth -= 1
        elif depth == 0:
            out.append(c)
    return "".join(out)


def matching(text, i):
    """Index of the bracket closing the one at i."""
    depth = 0
    for j in range(i, len(text)):
        if text[j] == text[i]:
            depth += 1
        elif text[j] == OPENERS[text[i]]:
            depth -= 1
            if depth == 0:
                return j
    return len(text)


def members(body):
    """A type body's own fields, properties and methods: name -> list of (kind, declaration text, parameter list)."""
    found = {}
    for statement in re.split(r"(?<=;)|(?<=\{\})", collapse(body)):
        statement = re.sub(r"^\s*(\[[^\[\]]*\]\s*)*", "", statement).strip()
        if not statement or statement.startswith("=") or TYPE_DECL.search(statement):
            continue
        depth = 0
        for i, c in enumerate(statement):
            if c in "<[":
                depth += 1
            elif c in ">]" and not statement.startswith("=>", i - 1):
                depth -= 1
            elif depth == 0 and c in "(=;" or (depth == 0 and statement.startswith("{}", i)):
                break
        else:
            continue
        head = statement[:i].rstrip()
        name = re.search(r"(\w+)\s*(<[^<>]*>)?$", head)
        if not name:
            continue
        if c == "(":
            close = matching(statement, i)
            entry = ("method", statement[:close + 1], split_top(statement[i + 1:close]))
        elif c == "=" and statement.startswith("=>", i) or c == "{":
            entry = ("property", head, None)
        else:
            entry = ("field", head, None)
        found.setdefault(name.group(1), []).append(entry)
    return found


def framework_types(folder):
    """Every type declared in the folder's .cs files: full name (Outer+Inner for nested) -> merged members."""
    types = {}
    for path in sorted(folder.rglob("*.cs")):
        text = clean(path.read_text(encoding="utf-8-sig"), keep_strings=False)
        pairs = braces(text)
        spans = []  # (open, close, name, is_namespace)
        for m in NAMESPACE.finditer(text):
            if m.group(2) == ";":
                spans.append((m.start(), len(text), m.group(1), True))
            else:
                spans.append((m.end() - 1, pairs.get(m.end() - 1, len(text)), m.group(1), True))
        for m in TYPE_DECL.finditer(text):
            rest = re.match(r"[^;{]*\{", text[m.end():])
            if rest:
                open_at = m.end() + rest.end() - 1
                spans.append((open_at, pairs.get(open_at, len(text)), m.group(2), False))
        for open_at, close, name, is_namespace in spans:
            if is_namespace:
                continue
            outer = sorted((s for s in spans if s[0] < open_at and close <= s[1]), key=lambda s: s[0])
            space = ".".join(s[2] for s in outer if s[3])
            nesting = "+".join([s[2] for s in outer if not s[3]] + [name])
            full = f"{space}.{nesting}" if space else nesting
            merged = types.setdefault(full, {})
            for member, entries in members(text[open_at + 1:close]).items():
                merged.setdefault(member, []).extend(entries)
    return types


def delegate_arity(declaration, name):
    """How many arguments the Func<...> or Action<...> a method declaration returns takes, or None."""
    head = declaration[:declaration.index(name + "(") if name + "(" in declaration else len(declaration)]
    found = re.search(r"\b(Func|Action)\s*(?:<(.*)>)?\s*$", head.strip())
    if not found:
        return None
    count = len(split_top(found.group(2) or ""))
    return count - 1 if found.group(1) == "Func" else count


def invoke_counts(story, at):
    """The argument counts of the MethodInfo.Invoke call whose "(" is at index at: [n], or [] when it cannot tell."""
    close = matching(story, at)
    args = split_top(story[at + 1:close])
    if len(args) != 2:
        return [None]
    given = args[1]
    if given == "null":
        return [0]
    listed = re.fullmatch(r"new\s+object\s*\[\s*\]\s*\{(.*)\}", given, flags=re.S)
    if listed:
        return [len(split_top(listed.group(1)))]
    sized = re.fullmatch(r"new\s+object\s*\[\s*(\d+)\s*\]", given)
    return [int(sized.group(1))] if sized else [None]


def plural(n, word):
    return f"{n} {word}" + ("" if n == 1 else "s")


def check(story, types):
    """Problems and notes for every Zoh Framework lookup in the story source; also how many lookups there are."""
    problems, notes, count = [], [], 0
    for m in LOOKUP.finditer(story):
        type_name, assembly = (part.strip() for part in (m.group(1).split(",") + [""])[:2])
        if assembly != ASSEMBLY:
            continue
        count += 1
        if type_name not in types:
            problems.append(f"{type_name}: no such type in Zoh Framework")
            continue
        kind, member = m.group(2), m.group(3)
        if not kind:
            continue
        where = f"{type_name}.{member}"
        entries = types[type_name].get(member, [])
        target = re.search(r"(\w+)\s*=\s*(?:\([\w.]+\)\s*)?$", story[:m.start()])
        variable = target.group(1) if target and story[target.end():m.start()].strip() == "" else None
        optional = kind == "Method" and variable and re.search(
            rf"if\s*\(\s*{variable}\s*==\s*null\s*\)\s*\{{?\s*throw\s+new\s+NotSupportedException", story)
        if not entries:
            (notes if optional else problems).append(
                f"{where}: no such member" + (" (the self-test skips it)" if optional else ""))
            continue
        kinds = sorted({entry[0] for entry in entries})
        if kinds != [kind.lower()]:
            problems.append(f"{where}: Get{kind} finds no {kind.lower()} of that name (it is a {' and a '.join(kinds)})")
            continue
        if kind != "Method":
            continue
        if len(entries) > 1:
            problems.append(f"{where}: {len(entries)} overloads make GetMethod ambiguous")
            continue
        _, declaration, parameters = entries[0]
        signature = re.sub(r"\s+", " ", declaration[declaration.index(member + "("):])
        calls = []
        if story.startswith(".Invoke(", m.end()):
            calls += invoke_counts(story, m.end() + len(".Invoke"))
        elif variable:
            for call in re.finditer(rf"\b{variable}\.Invoke(?=\()", story):
                calls += invoke_counts(story, call.end())
            for made in re.finditer(rf"(\w+)\s*=\s*\(Delegate\)\s*{variable}\.Invoke\(", story):
                arity = delegate_arity(declaration, member)
                for call in re.finditer(rf"\b{made.group(1)}\.DynamicInvoke(?=\()", story):
                    given = len(split_top(story[call.end() + 1:matching(story, call.end())]))
                    if arity is None:
                        problems.append(f"{where}: DynamicInvoke of what it returns, which is no Func or Action")
                    elif given != arity:
                        problems.append(f"{where}: DynamicInvoke passes {plural(given, 'argument')}, "
                                        f"the delegate it returns takes {arity}")
        for given in calls:
            if given is None:
                problems.append(f"{where}: an Invoke whose argument count cannot be read; {signature}")
            elif given != len(parameters):
                problems.append(f"{where}: Invoke passes {plural(given, 'argument')}, "
                                f"{signature} takes {len(parameters)}")
    return problems, notes, count


def main():
    folder = Path(sys.argv[1]) if len(sys.argv) > 1 else ROOT.parent / "ZohFramework"
    if not (folder / "src").is_dir():
        print(f"ERROR {folder} has no src/ folder; pass the Zoh Framework folder")
        return 2
    types = framework_types(folder / "src")
    story = clean(STORY.read_text(encoding="utf-8-sig"), keep_strings=True)
    problems, notes, count = check(story, types)
    print(f"zoh members: {plural(count, 'lookup')} in src/ZohStory.cs against {folder}, "
          f"{len(types)} types read, problems: {len(problems)}")
    for line in notes:
        print(f"  note: {line}")
    for line in problems:
        print(f"  {line}")
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
