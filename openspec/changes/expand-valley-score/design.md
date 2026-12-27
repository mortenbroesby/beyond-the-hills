## Context

The village uses two persistent voices with a 2.5-second equal-power fade. The score generator renders stereo Vorbis at 32 kHz.

## Decisions

Keep that mixer and the four originals. Pair a quiet piano voice with familiar plucked strings, wood and bowed tones. Target −22 LUFS and leave gentle entries and releases for arbitrary neighbours. Use independent deterministic rendering so older assets stay intact.

## Risks

Check true peaks, encoded sizes and overlapping playback. Keep browser cold-start limits in place.
