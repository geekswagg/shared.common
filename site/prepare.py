#!/usr/bin/env python3
"""Generate the reference pages of the docs site from files in the repository.

Run from anywhere: python3 site/prepare.py
Output goes to site/reference/ and is not committed. Deterministic: same input, same output.
"""
import os
import posixpath
import re

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "site", "reference")
REPO = "https://github.com/geekswagg/shared.common"

# source file (repo relative) -> (output name, title, nav order)
PAGES = {
    "Docs/architecture/FEATURES.md": ("features", "Features", 2),
    "Docs/architecture/RULES.md": ("architecture-rules", "Architecture rules", 3),
    "Docs/STYLE.md": ("style", "Code style", 4),
    "CHANGELOG.md": ("changelog", "Changelog", 5),
    "SECURITY.md": ("security", "Security policy", 6),
}
LINK = re.compile(r"\]\(([^)\s]+)\)")


def read(rel):
    with open(os.path.join(ROOT, rel), encoding="utf-8-sig") as f:
        return f.read().replace("\r\n", "\n")


def write(name, text):
    os.makedirs(OUT, exist_ok=True)
    with open(os.path.join(OUT, name + ".md"), "w", encoding="utf-8", newline="\n") as f:
        f.write(text)


def front(title, order):
    return f"---\ntitle: {title}\nparent: Reference\nnav_order: {order}\n---\n\n"


def rewrite_links(text, source_rel):
    """Point links that are relative to the source file at the site page, or at GitHub."""
    base = posixpath.dirname(source_rel)

    def fix(m):
        target = m.group(1)
        if re.match(r"^(https?:|mailto:|#|\{)", target):
            return m.group(0)
        path, _, frag = target.partition("#")
        resolved = posixpath.normpath(posixpath.join(base, path))
        if resolved in PAGES:
            name = PAGES[resolved][0]
            return "](" + name + ".html" + ("#" + frag if frag else "") + ")"  # siblings in reference/
        kind = "tree" if path.endswith("/") or "." not in posixpath.basename(path) else "blob"
        return f"]({REPO}/{kind}/master/{resolved}" + ("#" + frag if frag else "") + ")"

    return LINK.sub(fix, text)


def api_page():
    types = []  # (header, [members])
    for line in read("contracts/public-api.txt").split("\n"):
        if not line.strip() or line.startswith("#"):
            continue
        if not line.startswith(" "):
            types.append((line, []))
        else:
            types[-1][1].append(line)
    out = [
        front("API reference", 1),
        "# API reference\n\n",
        "The complete public API of the `Common` assembly, generated from the compiled package. ",
        "Use the search box to find a method. Extension methods show `this` on their first parameter.\n\n",
        "{: .note }\nThis page lists signatures. The [usage guide]({% link usage.md %}) has examples.\n\n",
        "{% raw %}\n",
    ]
    for header, members in types:
        name = header.split(":")[0].split()[-1]
        out.append(f"## {name}\n\n```csharp\n{header}\n" + "\n".join(members) + "\n```\n\n")
    out.append("{% endraw %}\n")
    return "".join(out)


def main():
    write("api", api_page())
    for rel, (name, title, order) in PAGES.items():
        body = rewrite_links(read(rel), rel)
        write(name, front(title, order) + "{% raw %}\n" + body + "\n{% endraw %}\n")
    print("generated", 1 + len(PAGES), "pages in", os.path.relpath(OUT, ROOT))


if __name__ == "__main__":
    main()
