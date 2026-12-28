# Hillside editor comparison

Run this outside the game project to compare the same settlement heights with Unity Terrain, a writable mesh, Splines and Terrain Tools. The brush requires graphics. Close the disposable project after the run. It needs no game assets or saves.

From the checkout on macOS, with Unity Hub signed in and the repository editor installed, run

```sh
lab=$(mktemp -d)
mkdir -p "$lab/Assets/Editor" "$lab/Assets/Simulation" "$lab/Packages" "$lab/ProjectSettings"
cp Assets/Simulation/*.cs "$lab/Assets/Simulation/"
cp Tools/Hillside/RidgeLab.cs "$lab/Assets/Editor/"
cp ProjectSettings/ProjectVersion.txt "$lab/ProjectSettings/"
cat >"$lab/Packages/manifest.json" <<'JSON'
{
  "dependencies": {
    "com.unity.modules.terrain": "1.0.0",
    "com.unity.modules.terrainphysics": "1.0.0",
    "com.unity.terrain-tools": "5.3.4",
    "com.unity.splines": "2.9.2",
    "com.unity.modules.imageconversion": "1.0.0",
    "com.unity.modules.physics": "1.0.0",
    "com.unity.modules.uielements": "1.0.0"
  }
}
JSON
editor="$HOME/Applications/Unity/Hub/Editor/6000.3.31f1/Unity.app/Contents/MacOS/Unity"
Tools/unity-batch.sh "$editor" -batchmode -quit -projectPath "$lab" -executeMethod RidgeLab.Run -logFile "$lab/test.log"
grep RIDGE "$lab/test.log"
```

Check the crest, a masked entrance and its solid neighbor, the mesh index count, the gap under the sampled spline and whether the terrace pass changes the actual heightmap. See [the trial](../../openspec/changes/trial-hillside-village/tasks.md) for results. The experiment exercises surfaces and data. A terrain hole still needs a rock lining, and it alone cannot establish access to a room.
