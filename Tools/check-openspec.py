"""Check cumulative implementation coverage. Human review checks semantic scope."""
from pathlib import Path
import re
import subprocess
import sys


def covered(paths):
    if all(p.endswith(".md") or p.startswith(("openspec/", "captures/")) for p in paths):
        return True
    for path in paths:
        if not re.fullmatch(r"openspec/changes/(?:archive/)?[^/]+/tasks\.md", path):
            continue
        change = Path(path).parent
        if not all((change / name).is_file() and (change / name).read_text().strip()
                   for name in ("proposal.md", "design.md", "tasks.md")):
            continue
        if not re.search(r"^- \[[ xX]\] .+", Path(path).read_text(), re.M):
            continue
        if any("#### Scenario:" in spec.read_text() for spec in change.glob("specs/*/spec.md")):
            return True
    return False


if __name__ == "__main__":
    paths = subprocess.check_output(
        ["git", "diff", "--no-renames", "--name-only", "-z", sys.argv[1], "--"], text=True
    ).strip("\0").split("\0")
    if paths != [""] and not covered(paths):
        sys.exit("Implementation requires updated OpenSpec tasks with proposal, design and scenarios. See AGENTS.md.")
