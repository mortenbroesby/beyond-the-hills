"""Check cumulative implementation coverage. Human review checks semantic scope."""
from datetime import date
from pathlib import Path
import re
import subprocess
import sys


def exempt(path):
    return (path.endswith(".md") or
            re.fullmatch(r"captures/.+\.(png|jpe?g|gif|webp|mp4)", path) or
            re.fullmatch(r"openspec/changes/[^/]+/\.openspec\.yaml", path))


def coverage_paths(base):
    # Compare exact paths rather than Git's rename guesses. Changes created on
    # the same day often have identical metadata, even in unrelated proposals.
    raw = subprocess.check_output(
        ["git", "diff", "--no-renames", "--raw", "--no-abbrev", "-z", base, "--"],
        text=True)
    records = iter(raw.split("\0")[:-1])
    deleted = {}
    added = {}
    paths = set()
    for header in records:
        path = next(records)
        old_mode, new_mode, old_id, new_id, status = header[1:].split()
        paths.add(path)
        if status == "D" and old_mode == "100644":
            deleted[path] = old_id
        if status == "A" and new_mode == "100644":
            added[path] = new_id

    for path, blob in added.items():
        match = re.fullmatch(
            r"openspec/changes/archive/([0-9]{4}-[0-9]{2}-[0-9]{2})-([^/]+)/\.openspec\.yaml",
            path)
        if not match:
            continue
        stamp, change = match.groups()
        try:
            date.fromisoformat(stamp)
        except ValueError:
            continue
        source = f"openspec/changes/{change}/.openspec.yaml"
        if deleted.get(source) == blob:
            del deleted[source]
            paths.remove(path)
    return paths


def covered(paths, base):
    if all(exempt(p) for p in paths):
        return True
    for path in paths:
        if not re.fullmatch(r"openspec/changes/[^/]+/tasks\.md", path):
            continue
        change = Path(path).parent
        if not all((change / name).is_file() and (change / name).read_text().strip()
                   for name in ("proposal.md", "design.md", "tasks.md")):
            continue
        diff = subprocess.check_output(
            ["git", "diff", "-w", "--unified=0", base, "--", path], text=True)
        if not re.search(r"^\+- \[[ xX]\] .+", diff, re.M):
            continue
        if any("#### Scenario:" in spec.read_text() for spec in change.glob("specs/*/spec.md")):
            return True
    return False


if __name__ == "__main__":
    if not covered(coverage_paths(sys.argv[1]), sys.argv[1]):
        sys.exit("Implementation requires updated OpenSpec tasks with proposal, design and scenarios. See AGENTS.md.")
