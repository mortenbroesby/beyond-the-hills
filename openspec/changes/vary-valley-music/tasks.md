- [x] 1. Check menu playback, rotation, transitions, muting and nature independence in the packaged player.
- [x] 2. Compose an original opening theme and three village pieces. Check duration, loudness, peaks and file size.
- [x] 3. Connect the score to the game, confirm the opening and document browser behaviour.

## Score checks

Generated with the pinned Python dependencies in [score.py](../../../Tools/score.py). Decoded each stereo Vorbis file at 32 kHz, checked duration, measured integrated loudness and estimated true peaks with 4× oversampling. Rowan measures −21.99 LUFS.

| Piece | Playback | Seconds | LUFS | Peak dBTP | Bytes |
| --- | --- | ---: | ---: | ---: | ---: |
| Lights on the Fjord | Menu | 71.04 | −22.99 | −10.15 | 777082 |
| The Weaver’s Waltz | Village | 55.68 | −21.99 | −6.69 | 636610 |
| Turning Tide | Village | 65.28 | −21.99 | −8.72 | 750113 |
| Hearth Embers | Village | 64.80 | −21.98 | −6.51 | 691914 |

The opening uses the saved Music preference once Unity has started. The web loading artwork stays quiet. A browser can require a gesture to allow sound. The separate listening preview played all four pieces in mobile-sized Chrome. Actual device autoplay remains a phone check.

## Player checks

`ValleyBuild.Mac` and packaged `-valleyProof` reached the audio assertions at 1280 × 720. Verified the loop on the title, the fade on entering play, four distinct pieces by seeking near their ends, no adjacent repeat at the boundary, mute during overlap and the independent forest and river mix. `python3 Tools/check-openspec.py origin/main`, `python3 Tools/valleys.py --check` and `openspec validate --all --strict` passed.
