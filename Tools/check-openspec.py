"""Check cumulative implementation coverage. Human review checks semantic scope."""
from pathlib import Path
import re
import subprocess
import sys


def exempt(path):
    return (path.endswith(".md") or
            re.fullmatch(r"captures/.+\.(png|jpe?g|gif|webp|mp4)", path) or
            re.fullmatch(r"openspec/changes/[^/]+/\.openspec\.yaml", path))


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
    paths = subprocess.check_output(
        ["git", "diff", "--no-renames", "--name-only", "-z", sys.argv[1], "--"], text=True
    ).strip("\0").split("\0")
    if paths != [""] and not covered(paths, sys.argv[1]):
        sys.exit("Implementation requires updated OpenSpec tasks with proposal, design and scenarios. See AGENTS.md.")
