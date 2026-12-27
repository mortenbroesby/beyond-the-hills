## Order

- [x] 1. Try direct Mac Proof, inspect identity and run recovery.
- [x] 2. Remove duplicate settings writes and guard the scene and release version.
- [x] 3. Check invalid scene handling, Mac identity, recovery and settings preservation.
- [ ] 4. Package a numbered Web export, exercise both browser layouts and document the decision.

## Direct build

On 704678e3, Unity CLI 1.0.1 reported signed in and built Mac Proof with the Hub Editor bundle explicitly selected. Close the project first. Use a fresh destination.

```sh
app="$HOME/Applications/Unity/Hub/Editor/6000.3.31f1/Unity.app"
out=$(mktemp -d)
VALLEY_RELEASE=331 Tools/unity-batch.sh "$(command -v unity)" build \
  --editor-path "$app" --profile "Mac Proof" --non-interactive \
  --output "$out/Beyond the Hills.app" --log-file "$out/editor.log" --no-tail
```

The CLI needed fresh one-time keychain permission. It supplied -nographics automatically. Its player passed recovery at 1280×720 but reported 1.0. This route skips ValleyBuild. Use it for local checks only.

## Packaged players

With the shared scene disabled locally, ValleyBuild.ProofMac stopped with the expected first-scene diagnostic. Restored the scene list and reran the [batch commands](../../../README.md#packaged-players). With VALLEY_RELEASE=331 the proof player reported 1.0.331 and passed recovery at 1280×720. The next ordinary build without that variable returned to 1.0 and had neither proof nor profiling entry points. All three Mac executables retained dk.broesby.beyondthehills and x86_64 plus arm64. Tested on Intel. The tracked settings were clean after each packaged build.
