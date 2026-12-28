"""Stage the probe only in a clean disposable checkout after measuring the baseline."""
from pathlib import Path
import json
import shutil
import subprocess

root = Path(__file__).resolve().parents[2]
subprocess.run(["git", "diff", "--quiet", "HEAD", "--", "Assets", "Packages"], cwd=root, check=True)
profile = root / "Assets/Play/ValleyProfile.cs"
manifest = root / "Packages/manifest.json"
target = profile.with_name("VisibilityTrial.cs")
text = profile.read_text()
anchor = '            Debug.Log($"PROFILE scene BuildingRush'
line = next(line for line in text.splitlines() if line.startswith(anchor))
if target.exists():
    raise SystemExit("Probe already staged")
packages = json.loads(manifest.read_text())
if "com.unity.burst" in packages["dependencies"]:
    raise SystemExit("Recheck baseline dependencies")
packages["dependencies"]["com.unity.burst"] = "1.8.31"
shutil.copyfile(Path(__file__).with_name(target.name), target)
manifest.write_text(json.dumps(packages, indent=2) + "\n")
profile.write_text(text.replace(line, line + '''
            if(town.Villagers==32)
            {
                VisibilityTrial.Run(town);
                Debug.Log("PROFILE done");
#if !UNITY_WEBGL
                Application.Quit();
#endif
                yield break;
            }'''))
