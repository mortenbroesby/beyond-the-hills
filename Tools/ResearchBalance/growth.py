"""Instrument a disposable simulation build. The Unity sources stay untouched."""
from pathlib import Path
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
SIM = HERE.parents[1] / "Assets/Simulation"


def insert(path, original, replacement):
    text = path.read_text()
    if text.count(original) != 1:
        raise ValueError(f"Review {path.name} before applying the research experiment")
    path.write_text(text.replace(original, replacement))


with tempfile.TemporaryDirectory() as directory:
    root = Path(directory)
    for source in SIM.glob("*.cs"):
        shutil.copyfile(source, root / source.name)
    shutil.copyfile(HERE / "Growth.cs", root / "Growth.cs")
    (root / "Experiment.csproj").write_text(
        '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType>'
        '<TargetFramework>net8.0</TargetFramework></PropertyGroup></Project>')
    insert(root / "Town.cs", "if(FoodSite(s)) SendFood(s,w);",
           "TrialBatch(s); if(FoodSite(s)) SendFood(s,w);")
    duration = "VillageWork(w,ConstructionWork.Duration(s,w))"
    insert(root / "Town.cs", duration, f"TrialDuration({duration})")
    insert(root / "BreadRoutes.cs", "if(s.ReadyCount<0 || s.ReadyCount>capacity",
           "if(ExtraLoaf(s)) capacity++; if(s.ReadyCount<0 || s.ReadyCount>capacity")
    subprocess.run(["dotnet", "run", "--project", "Experiment.csproj", "-c", "Release"],
                   cwd=root, check=True)
