"""Start the worktree's game in a separate Unity CLI Editor on macOS."""
import hashlib
import json
from pathlib import Path
import re
import shlex
import shutil
import subprocess
import sys
import tempfile
import time

ROOT = Path(__file__).resolve().parents[1]
PACKAGE = "https://download.packages.unity.com/com.unity.pipeline/-/com.unity.pipeline-1.2.0.tgz"
SHA256 = "93979ad794ab62439177c474c6597191ea52f6f34adb4fbe96cb499944f854a4"


def download(archive):
    # A registry restore of Pipeline can require a Hub login on an otherwise licensed Mac.
    subprocess.run(["curl", "-fsSL", "--proto", "=https", "--max-time", "90",
                    "--output", archive, PACKAGE], check=True)
    if hashlib.sha256(archive.read_bytes()).hexdigest() != SHA256:
        raise ValueError("Pipeline SHA-256 mismatch. Unity was not started.")


def snapshot(root, project):
    for directory in ("Assets", "Packages", "ProjectSettings"):
        shutil.copytree(root / directory, project / directory)
    manifest = project / "Packages/manifest.json"
    packages = json.loads(manifest.read_text())
    packages["dependencies"]["com.unity.pipeline"] = "file:../../pipeline.tgz"
    manifest.write_text(json.dumps(packages, indent=2) + "\n")

    # Unity uses the product name for PlayerPrefs, including both checkpoint slots.
    settings = project / "ProjectSettings/ProjectSettings.asset"
    updated, count = re.subn(r"(?m)^  productName: .+$", "  productName: " + project.parent.name,
                             settings.read_text())
    if count != 1:
        raise ValueError("Cannot isolate Editor preferences")
    settings.write_text(updated)


def launch(project, app):
    subprocess.run([ROOT / "Tools/unity-batch.sh", "unity", "open", project,
                    "--editor-path", app, "--until-ready", "--non-interactive"],
                   stdout=sys.stderr, check=True)
    subprocess.run(["unity", "command", "--project-path", project,
                    "scene", "open", "--", "--path", "Assets/Valley.unity"],
                   stdout=sys.stderr, check=True)


def main():
    if not shutil.which("unity"):
        sys.exit("Install Unity CLI and put unity on PATH.")
    version = (ROOT / "ProjectSettings/ProjectVersion.txt").read_text().splitlines()[0].split()[1]
    bundle = Path("Applications/Unity/Hub/Editor") / version / "Unity.app"
    app = next((base / bundle for base in (Path.home(), Path("/")) if (base / bundle).is_dir()), None)
    if not app:
        sys.exit(f"Install Unity {version} in the Mac Hub Editor directory.")
    builds = ROOT / "Builds"
    builds.mkdir(exist_ok=True)
    session = Path(tempfile.mkdtemp(prefix="HillsCLI-", dir=builds))
    project = session / "Game"
    print(f"Unity CLI snapshot: {project}", file=sys.stderr)
    download(session / "pipeline.tgz")
    snapshot(ROOT, project)
    launch(project, app)
    print(f"export UNITY_PROJECT_PATH={shlex.quote(str(project))}", flush=True)
    # A managed shell may reap Unity as soon as its launching command returns.
    while (project / "Temp/UnityLockfile").exists():
        time.sleep(1)


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError, subprocess.CalledProcessError) as error:
        sys.exit(str(error))
