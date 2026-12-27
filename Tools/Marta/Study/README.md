# Choosing a shared human model

The owner rejected the stock faces. The study compares three original heads on one dressed rig. From left to right they are warm and grounded, more weathered, and soft and expressive. Use the same outfit, pose and lighting when judging a change. Compare the close view with the isometric view. See [measurements and limitations](../../../openspec/changes/test-worker-animation-rigging/tasks.md).

## Reproduce the wardrobe comparison

Download the free Standard ZIPs from Quaternius for [Universal Base Characters](https://quaternius.com/packs/universalbasecharacters.html) and [Modular Character Outfits – Fantasy](https://quaternius.com/packs/modularcharacteroutfitsfantasy.html). Both include License_Standard.txt under [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). The extractor checks the reviewed ZIP hashes. Supply the original files in that order. Extract only into a new private study folder. The ZIPs and extracted assets stay outside the game.

From the repository root with Node, npm, Python 3 and Chrome installed, set BASE and CLOTHES to the ZIP paths. Run

```sh
study=$(mktemp -d)
npm install --prefix "$study" --ignore-scripts three@0.174.0 playwright-core@1.56.1
python3 Tools/Marta/Study/wardrobe.py "$BASE" "$CLOTHES" "$study/view"
cp Tools/Marta/Study/{index.html,heads.mjs} Tools/Marta/sculpt.mjs "$study/view/"
cp Tools/Marta/Study/render.cjs "$study/"
(cd "$study" && node render.cjs && node render.cjs outfits)
```

Open directions.png, full.png, scale.png and outfits.png in that directory. These are Three.js look studies. They do not measure Unity gameplay performance. The browser loads local inputs through request interception. No server is needed.

The base supplies the skeleton. Its meshes are hidden. The older garment export in the Standard kit has the closest joint layout to these bodies. The adapter remaps the skinned outfit by joint name, substitutes a plain material for missing forearm textures and attaches the original head to Head. The mantle follows spine_03. The viewer reports visible triangles and maximum joint offset. Resolve the male bind differences before retargeting. Author identity and hair separately from wardrobe. Check eyelids, braid, scarf, collar, wrists, shoulders and boots under motion before adopting a mesh.

## Reproduce the Unity control

Use an isolated development worktree with a clean manifest and no open Editor. This comparison temporarily needs Unity Animation Rigging 1.4.1 in the project manifest. Keep the resulting package changes and study component private to that worktree. From its root, with the Editor closed, run

```sh
study=$(mktemp -d)
npm install --prefix "$study" @resvg/resvg-js@2.6.2 pngjs@7.0.0
NODE_PATH="$study/node_modules" node Tools/Marta/Study/maps.cjs Builds/Study
cp Tools/Marta/Study/WorkerStudy.cs Assets/Play/Proof/
```

Build [Mac Proof](../../../README.md#packaged-players) with ValleyBuild.ProofMac. Run

```sh
HILLS_STUDY="$PWD/Builds/Study" HILLS_FRAMES=1 Tools/unity-batch.sh \
  "Builds/ProofMac/Beyond the Hills.app/Contents/MacOS/Beyond the Hills" \
  -screen-fullscreen 0 -screen-width 844 -screen-height 390 -logFile "$PWD/Builds/Study/run.log"
grep STUDY Builds/Study/run.log
```

Expect STUDY DONE. Left to right the controls show current Marta, constrained Marta, current Runa and Runa with a face material. The last two use the old head to isolate what colour and surface relief can change. Edit RunaColour.svg for pigment and RunaHeight.svg for relief. The map generator converts height gradients into tangent normals and packages the first tile for the existing resident shader.

Omit HILLS_FRAMES for timing repeats. Compare the medians of seven alternating 300-pose batches after warmup. Path 0 is the normal worker. Path 1 adds a manually evaluated constraint graph and submits the corrected pose. Exclude capture, rendering, late skinning and setup. Archive results outside the worktree and remove the study copy and its generated metadata. Restore only the trial package edits before returning to ordinary builds.
