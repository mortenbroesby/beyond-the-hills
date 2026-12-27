## 1. Prototype
- [x] 1.1 Model Marta and connect facing, gait, work and cargo to the active resident.
- [x] 1.2 Exercise the model in the Mac proof, check the economy and inspect captures.
- [x] 1.3 Check the phone-sized WebGL opening and close view.
- [x] 1.4 Review silhouette, movement and grip with owner before applying the rig to a second resident.

## Trial evidence · 20 December 2026

Renderer 129db73c. Decisions 08, 24, 26 and 27. One original deforming mesh uses linked limb sections, shared boot roll and a common hand and timber pose. The rest of the cast retains the existing renderer. No simulation or checkpoint schema changes.

- Ran `dotnet run --project Tests -c Release` with .NET 8.0.416. The simulation passed.
- Ran Unity 6000.3.31f1 `ValleyBuild.Mac` and the [packaged proof](../../../../README.md#build-and-check) via the audio wrapper on Intel Mac, 1280 × 720. Exit 0 and VALLEY PASS including [log pickup](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MartaReturn.png), handoff, walls, projection, same-build restore and foreign-build rejection.
- [16 staged headings](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MartaBearings.gif) show the centre 570 × 570 of Marta0 through Marta15 from the proof, half a second each. These sample eight empty and eight loaded directions at size 0.85. Tests check model depth, heading and log transform. The first test inherited a passing offset, then ticked a synthetic worker after completion. Reset fixture offsets and task, closed site inspection and stopped the final tick.
- Ran `ValleyBuild.Web` and tested the built game in Chrome with software WebGL. Checked the versioned loader in 390 × 844 and 844 × 390. Tapped Play in portrait, zoomed by wheel and used D to walk. [First harvest advanced to 1/5](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MartaWeb.png). Chrome reported an AudioContext device or renderer error. Web audio, physical phone performance and Windows remain unverified.

## Review

The face and clothing still look carved beside the illustrated cast. Hands support the cylinder from below without finger articulation. The chopping gesture uses the arms and torso without a modelled axe. The portrait, terrain, menu and UI are unchanged. Review proportions, stride and grip before a second resident. The checkpoint does not cover the whole M2 milestone.

## 2. Playable sculpt comparison
- [x] 2.1 Bake and bind the kerchief study to Marta alone, retaining work, grip and gait.
- [x] 2.2 Verify a WebGL build and inspect close and village views through a temporary public preview.
- [x] 2.3 Owner reviews the playable comparison before any other resident changes.
- [x] 2.4 Rebuild the shared hammer and check its size, working pose and stowed placement.

### Bake and comparison · 21 December

The first Unity trial exceeded the existing 12,000-vertex ceiling (17,558). The reduced [sculpt](../../../../Tools/Marta/sculpt.mjs) uses 11,258 vertices and 17,969 triangles. A second bake matched SHA-256 `b37ae5ad8a68ffd13841229124d88ad4913ab6a15504656a1057949ce0e369b3`. Rebuild from the repository root with Node 22 in a temporary directory, keeping dependencies outside the project.

```sh
study="$(mktemp -d)"
mkdir -p "$study/Tools" "$study/Assets/Resources"
cp -R Tools/Marta "$study/Tools/"
npm install --prefix "$study" --ignore-scripts three@0.174.0 meshoptimizer@0.24.0
node "$study/Tools/Marta/bake.mjs"
cmp "$study/Assets/Resources/Marta.bytes" Assets/Resources/Marta.bytes
```

The game uses the original study geometry and the valley's existing stride and action poses. No standalone demo clips or third-party models ship. The shared hammer spans about 0.243 world units from butt to head, previously 0.4725. The proof checks scale relative to the moving figure and the grip origin.

The first reduced-mesh Mac run passed with 11,258 vertices, eight loaded and eight empty headings, tool bounds, builder loans, restore and delivery. A rear view showed the packed hammer floating beside the hip. Attach the head to the posed belt and recheck in the final player. The hammer scope was committed separately in 7508a1b before 294ea9f.

Final comparison used Unity 6000.3.31f1 via Tools/unity-batch.sh, ValleyBuild.Web and ValleyBuild.Mac. Verified loading in both orientations, menu and map setup in a phone-sized Chrome context via Cloudflare, plus near and village views, lift, strike and stowed placement in the Mac player. The temporary gallery includes the old and new hammer, eight headings and construction. Owner requested merge and adoption for the cast, with more individual and less realistic shapes. Physical devices remain untested.
