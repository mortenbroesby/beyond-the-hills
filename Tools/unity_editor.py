"""Start the worktree's game in a separate Unity CLI Editor on macOS."""
from pathlib import Path
import re
import shlex
import shutil
import subprocess
import sys
import tempfile

ROOT = Path(__file__).resolve().parents[1]


def snapshot(root, project):
    for directory in ("Assets", "Packages", "ProjectSettings"):
        shutil.copytree(root / directory, project / directory)

    # Unity uses the product name for PlayerPrefs, including both checkpoint slots.
    settings = project / "ProjectSettings/ProjectSettings.asset"
    updated, count = re.subn(r"(?m)^  productName: .+$", "  productName: " + project.parent.name,
                             settings.read_text())
    if count != 1:
        raise ValueError("Cannot isolate Editor preferences")
    settings.write_text(updated)


def launch(project, app):
    # Hub authenticates registry downloads. CLI open also tries its separate account.
    process = subprocess.Popen([ROOT / "Tools/unity-batch.sh", app / "Contents/MacOS/Unity",
                                "-projectPath", project], stdout=sys.stderr)
    try:
        subprocess.run(["unity", "status", "--project-path", project, "--until-ready",
                        "--timeout", "300"], stdout=sys.stderr, check=True)
        subprocess.run(["unity", "command", "--project-path", project,
                        "scene", "open", "--", "--path", "Assets/Valley.unity"],
                       stdout=sys.stderr, check=True)
    except (OSError, subprocess.CalledProcessError, KeyboardInterrupt):
        process.terminate()
        try:
            process.wait(timeout=15)
        except subprocess.TimeoutExpired:
            process.kill()
            process.wait()
        raise
    return process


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
    snapshot(ROOT, project)
    process = launch(project, app)
    print(f"export UNITY_PROJECT_PATH={shlex.quote(str(project))}", flush=True)
    # A managed shell may reap Unity as soon as its launching command returns.
    sys.exit(process.wait())


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError, subprocess.CalledProcessError) as error:
        sys.exit(str(error))
