# Runa, Marta and Erik

This is a motion and appearance study outside Unity. Runa supplies the walk. The clothing supplies the bind poses. Faces use the [MakeHuman core mesh and targets](https://static.makehumancommunity.org/mpfb/faq/use_in_closed_source.html) at the pinned revision below, under CC0. The clothed rigs come from the free CC0 Standard edition of [Quaternius Modular Character Outfits – Fantasy](https://quaternius.com/packs/modularcharacteroutfitsfantasy.html). Use the original downloaded outfit ZIP as CLOTHES. No other character kit or PR is required.

## Reproduce from the repository root

Use Chrome, Node, Python 3 and curl. Work in a new scratch directory. The extractor checks the ZIP digest and included license before reading the three Legacy outfits. It supplies plain forearm colour for missing Regular materials.

```sh
set -e
study=$(mktemp -d)
mkdir "$study/view"
npm install --prefix "$study" --ignore-scripts three@0.174.0 playwright-core@1.56.1
source_url=https://raw.githubusercontent.com/makehumancommunity/mpfb2/30c159e4632ce72a6c0c6ec9650987cf432608cc/src/mpfb/data
curl -fsSL "$source_url/3dobjs/base.obj" -o "$study/base.obj"
for shape in caucasian-female-young caucasian-female-old caucasian-male-young; do
  curl -fsSL "$source_url/targets/macrodetails/$shape.target.gz" -o "$study/$shape.gz"
done
for unit in eye-left-closure eye-right-closure mouth-corner-puller; do
  curl -fsSL "$source_url/targets/expression/units/caucasian/$unit.target.gz" -o "$study/$unit.gz"
done
python3 Tools/Humans/faces.py "$study" "$study/view"
python3 Tools/Humans/outfits.py "$CLOTHES" "$study/view"
cp Tools/Humans/index.html Tools/Humans/rig.mjs Tools/Humans/portrait.mjs Tools/Runa/Runa.glb "$study/view/"
cp Tools/Humans/check.mjs Tools/Humans/render.cjs "$study/"
(cd "$study" && node check.mjs && FRAMES=1 node render.cjs)
echo "$study"
```

Open Faces, Front, Side, Rear and Play PNGs. For a silent loop, run this in the output folder with FFmpeg.

```sh
ffmpeg -framerate 30 -i Frame%02d.png -c:v libx264 -pix_fmt yuv420p -movflags +faststart Walk.mp4
ffmpeg -framerate 30 -i Look%02d.png -c:v libx264 -pix_fmt yuv420p -movflags +faststart Look.mp4
```

## Editing and assessment

- **rig.mjs** samples Runa's Walk clip, aligns it to the forward left boot, transfers chest and head turns and uses the arm swing to guide relaxed sleeves. A common phase controls hip weight transfer and both two-link legs. Support lasts 56% of a step cycle as in WalkingRig. The implied distance per cycle is 0.396 / 0.56 model units. Actor placement and bearing are applied after posing in the origin frame.
- **faces.py** extracts only the head and neck. Adjust the target mixture here. **portrait.mjs** supplies pigment, features, hair, cloth and attachments in the bind pose. The mantle responds to elbow position and phase. Braid and hair are attached geometry. This is a limited walk study with independent blink and smile targets. Cloth collision, grips and work cycles remain outside the study.
- **check.mjs** checks ankle targets, support travel against the implied root speed, loop closure and maximum joint travel in 120 subdivisions. These measure joints, not sole or sleeve contact. **render.cjs** renders the same mesh at each distance via a local-only browser route. Play approximates the elevated angle. Check actual controls, gameplay scale, interactions and cost in Unity separately before adoption.

Keep generated evidence, dependency caches and licensed inputs outside the checkout. The study is independent of shipped asset generation.
