# Spider warning sources

These three mouth-sound excerpts come from [insectSpiderWaterScreamsSounds.flac by qubodup](https://freesound.org/people/qubodup/sounds/89727/), published on Freesound under [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). They are performed sound effects.

Run `python3 Tools/cave_calls.py` from the repository root to rebuild the mono game cue offline. The script layers the rattle with a slowed screech and a later hiss. Only the mix ships in Unity.

The source was the [high-quality MP3 preview](https://cdn.freesound.org/previews/89/89727_71257-hq.mp3), SHA-256 `67a68cf351bef402d18f592b993fd53d2071d9f27cca412a9645871d927cbf25`. Decoded on macOS with `afconvert -f WAVE -d LEI16@24000 -c 1 input.mp3 decoded.wav`. The checked-in PCM excerpts use these time ranges from that decode.

| File | Start (seconds) | Duration (seconds) |
| --- | ---: | ---: |
| rattle.wav | 0.12 | 1.32 |
| screech.wav | 120.09 | 0.50 |
| hiss.wav | 33.00 | 0.60 |
