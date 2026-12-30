- [x] 1.1 Derive display time, sky marker and continuous light from the existing simulation clock.
- [x] 1.2 Render a readable dial and labels in both roles and match room time.
- [x] 1.3 Light the valley through dawn, noon, sunset and night while keeping warm windows and readable play.
- [x] 1.4 Validate with simulation, both player orientations, captures, OpenSpec and coverage.

## Evidence

- Release simulation passed 74 groups including 03:00 rollover, 12:00 noon, 20:00 supper, 22:00 night and midnight. Strict OpenSpec and cumulative coverage passed.
- Unity Mac `-valleyScenario daylight` passed at 390×844 and 844×390 after integrating the mayor changes. Verified daily report access, paused and accelerated time, restore, rollover, both roles and room header.
- Compare [dawn](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SkyClock/Dawn.png), [noon](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SkyClock/Noon.png), [sunset](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SkyClock/Sunset.png) and [night](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SkyClock/Night.png) on the same staged village. Review the [portrait clock](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SkyClock/Moon.png) on a physical phone before closing human acceptance. Seasons remain separate.

## Panoramic field clock

- [x] 2.1 Paint the panorama and sample the day cycle without changing schedule, labels or input.
- [x] 2.2 Verify visual continuity, pause, clock interaction and phone and wide captures in the packaged player.

- [x] 2.3 Inspect the clear night sky around both moons at enlarged and actual sizes.

### Player checks · 30 December 2026

- Built with ValleyBuild.ProofMac. Used -valleyScenario fjord-clock at 390×844 with VALLEY_CLOCK_FRAMES=1. The proof checks a stationary texture while paused and a texture update within one display mark. The accelerated sequence samples one simulated second per frame, rather than measuring real-time frame rate.
- Compared consecutive 58×52 sky crops excluding text across the full day. All 240 intervals changed, with a mean absolute channel change below 1 out of 255 at midnight and the 03:00 rollover. The ivory marker fades at the calendar wrap. Checked enlarged midnight and compact dial captures before and after removing the repeated stars.
- The original generated FjordShore artwork has a transparent sky. Keep this layer fixed behind live text. The sun and moon move behind the painted ridge. Keep physical phone and WebGL visual checks open.
- Final Mac meadow 390×844, lanternday 844×390 and daylight 1280×720 passed including clock input, pause, report, speed and recovery.
