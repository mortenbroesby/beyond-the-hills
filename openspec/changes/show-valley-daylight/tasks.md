- [x] 1.1 Derive display time, sky marker and continuous light from the existing simulation clock.
- [x] 1.2 Render a readable dial and labels in both roles and match room time.
- [x] 1.3 Light the valley through dawn, noon, sunset and night while keeping warm windows and readable play.
- [x] 1.4 Validate with simulation, both player orientations, captures, OpenSpec and coverage.

## Evidence

- Release simulation passed 74 groups including 03:00 rollover, 12:00 noon, 20:00 supper, 22:00 night and midnight. Strict OpenSpec and cumulative coverage passed.
- Unity Mac `-valleyScenario daylight` passed at 390×844 and 844×390 after integrating the mayor changes. Verified daily report access, paused and accelerated time, restore, rollover, both roles and room header.
- Compare [dawn](../../../captures/SkyClock/Dawn.png), [noon](../../../captures/SkyClock/Noon.png), [sunset](../../../captures/SkyClock/Sunset.png) and [night](../../../captures/SkyClock/Night.png) on the same staged village. Review the [portrait clock](../../../captures/SkyClock/Moon.png) on a physical phone before closing human acceptance. Seasons remain separate.
