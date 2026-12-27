"""Open this worktree with Unity CLI on macOS."""
from pathlib import Path
import json
import shlex
import shutil
import subprocess
import sys

ROOT = Path(__file__).resolve().parents[1]


def launch(project, app):
    if (project / "Temp/UnityLockfile").exists():
        raise RuntimeError(f"Unity lock present in {project}. Check the existing Editor first.")
    # Hub authenticates registry downloads. CLI open also tries its separate account.
    process = subprocess.Popen([ROOT / "Tools/unity-batch.sh", app / "Contents/MacOS/Unity",
                                "-projectPath", project], stdout=sys.stderr)
    try:
        status = subprocess.run(["unity", "status", "--project-path", project, "--until-ready",
                                 "--timeout", "300", "--json"], stdout=subprocess.PIPE, check=True)
        instances = json.loads(status.stdout)["data"]["instances"]
        if (len(instances) != 1 or instances[0]["state"] != "ready"
                or instances[0]["pid"] != process.pid or instances[0]["projectPath"] != str(project)
                or process.poll() is not None):
            raise RuntimeError(f"Unity CLI did not identify the launched Editor at {project}")
        subprocess.run(["unity", "command", "--project-path", project,
                        "scene", "open", "--", "--path", "Assets/Valley.unity"],
                       stdout=sys.stderr, check=True)
    except (Exception, KeyboardInterrupt):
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
    process = launch(ROOT, app)
    print(f"export UNITY_PROJECT_PATH={shlex.quote(str(ROOT))}", flush=True)
    # A managed shell may reap Unity as soon as its launching command returns.
    sys.exit(process.wait())


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError, RuntimeError, subprocess.CalledProcessError) as error:
        sys.exit(str(error))
