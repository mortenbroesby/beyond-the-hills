## 1. Cast
- [x] 1.1 Sculpt four body profiles and twelve designs. Check reproducibility and vertex counts.
- [x] 1.2 Use the shared rig for all current residents, the hero and hosts. Check work poses, cloak and saves.
- [x] 1.3 Compare the models together and inspect them in the game. Share via Cloudflare.
- [x] 1.4 Verify Astrid after welcome-at-square, keeping her design and hero portraits distinct.

### Reproducing the models

The [cast list](../../../Tools/Marta/cast.mjs) sets build, hair, colour, smile and tilt. The [sculpt](../../../Tools/Marta/sculpt.mjs) shapes the face, clothing and hair. The [bake](../../../Tools/Marta/bake.mjs) reduces each mesh and packs two bone influences with occlusion and colour. The [rig](../../../Assets/World/ResidentRig.cs) gives each model its in-world height. Runa's cloak, pack and braid are added in Unity.

Run from the root with Node 22. To update the checked-in assets, copy the new bytes onto the matching files in Assets/Resources, keeping their Unity metadata.

```sh
set -e
study="$(mktemp -d)"
mkdir -p "$study/Tools" "$study/Assets/Resources"
cp -R Tools/Marta "$study/Tools/"
npm install --prefix "$study" --ignore-scripts three@0.174.0 meshoptimizer@0.24.0
node "$study/Tools/Marta/bake.mjs"
for file in "$study"/Assets/Resources/*.bytes; do
    cmp "$file" "Assets/Resources/$(basename "$file")"
done
```

### Visual review

The first lineup exposed gaps in the hair, lost eye detail and a collar that hid Runa's chin. Added crown coverage, independent iris geometry, a raised smile line and a lower mantle. Ida initially fell below the existing minimum depth. The fuller heads on the uncovered designs retain the same 0.2-unit check. The original cast capture refreshed with zero elapsed time, leaving walkers at their previous locations. It now settles the walkers and checks all eight centres are in frame.

All twelve files matched the independent Node 22 rebuild byte for byte. Unity 6000.3.31f1 captured [the cast](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ValleyCast.jpg) and [the eight founders in the valley](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Founders.jpg) with the same camera and material. Each posed mesh passed the 12,000-vertex, height, depth, ground and grip checks. A phone-sized browser loaded all twelve captures through a temporary Cloudflare tunnel and advanced from Astrid to Runa.

Unity 6000.3.31f1 via Tools/unity-batch.sh and ValleyBuild.Mac passed the full player proof at 1280 × 720 (VALLEY PASS 168.75) and the separate square scenario at 390 × 844. Checked Astrid's welcome and ninth supper, Runa's cloak, walking, deliveries, equipment, indoor scenes and recovery. The independent .NET 8 run passed all 77 checks. Physical phone performance and owner preference among the new variants remain open.
