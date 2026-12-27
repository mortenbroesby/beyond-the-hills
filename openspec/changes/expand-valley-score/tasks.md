- [x] 1. Check both shuffled rounds, overlaps, mute and special cues in the player.
- [x] 2. Compose, render, measure and audition three additions and wire them into playback.
- [x] 3. Record player evidence, asset costs and limitations.

## Verification

The new seven-track assertion first failed against the four-track playlist. Built ValleyBuild.ProofMac and ran recovery and troll-cave at 1280×720. Seeking before each transition exercised two complete rounds, positive equal midpoint volumes, no repeats across the boundary, mute during overlap, independent nature and returning to title. Cave entry, combat, mute and exit passed.

Rendered quiet_music from Tools/score.py with the pinned uv dependencies. Decoded stereo Vorbis at 32 kHz. Measurements include 4× peak oversampling.

| Piece | Seconds | LUFS | dBTP | Ogg bytes |
| --- | ---: | ---: | ---: | ---: |
| Snowmelt | 66.56 | −21.96 | −7.69 | 544373 |
| Across the Footbridge | 61.92 | −21.97 | −7.86 | 620929 |
| Cloudberry Hill | 62.72 | −21.97 | −7.54 | 600852 |

Auditioned excerpts and four transitions. Simulated all 42 distinct directed fades using 2.5 seconds of square-root gains. Worst true peak was −8.76 dBTP. A continuous round lasts about 415 seconds after overlaps. The original four files are unchanged.

Ran `python3 Tools/web-inputs.py origin/main` (+1,767,609 source bytes with metadata), `python3 -B Tools/check-openspec.py origin/main` and `openspec validate --all --strict`. Actual Web startup size depends on the trusted export. Browser playback and physical phones remain untested locally.

## Cloudberry Hill revision

- [ ] 4. Revise and listen to the recurring phrase, check export levels and verify the unaffected pieces remain unchanged.

- [ ] 5. Check the piano and whistle handoff in Across the Footbridge and recheck both tracks in the rotation.

- [ ] 6. Listen through the revised Snowmelt and confirm its timing, mix and transitions.
