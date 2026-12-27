- [x] 1. Cover early dismissal, both motion preferences and chest interaction in the player.
- [x] 2. Try panel and press feedback and a hinged chest independently of commands.
- [x] 3. Compare isolated DOTween and native builds and retain one approach.
- [x] 4. Check packaged layouts, gameplay and recovery and record limits.

## Decision and evidence

Keep native [UI Toolkit transitions](https://docs.unity3d.com/6000.3/Documentation/Manual/UIE-Transitions.html) on the retained panel group. Use unscaled time for the first title reveal, journal press and lid rotation. Keep the title and speaker steady. Hold daylight for 400 ms and fade the controls together over 600 ms. The Web player also accounts for the loader's 450 ms fade. Returning to the menu and Reduce motion skip the opening. The inventory obscures much of the opening lid, so closing is the clearest view. No command waits on a callback.

Before integrating the lantern artwork, compare ValleyBuild.ProofMac with -valleyScenario interface-motion at 390×844 and 1280×720. Both builds passed opening, rapid Play/Back, journal, public chest, interruption and reduced motion. The isolated [DOTween 1.3.045](https://dotween.demigiant.com/download.php) build used the runtime and module utilities with physics disabled. The DLL alone reported a missing module. It used linked, cancellable unscaled tweens for the panel, press and lid, keeping the same daylight clock. The [default license](https://dotween.demigiant.com/license.php) permits commercial use. No paid tooling was needed. Removed the test library, utilities and tween code because the transitions did not justify extra lifetime and setup handling.

| Mac proof | App KiB (du -sk) | Portrait wall seconds | Wide wall seconds |
| --- | ---: | ---: | ---: |
| Before trial | 241236 | — | — |
| Native | 241240 | 14.21 | 16.63 |
| DOTween | 241428 | 12.46 | 12.02 |

One run per size with /usr/bin/time -l includes startup, captures and host contention. These are smoke timings, insufficient for a performance ranking. The comparison submitted Journal through Toolkit, without a physical long press.

With #367 integrated, run interface-motion again at both sizes and 844×390. Inspect daylight, fade, settled menu, setup, journal and room captures. VALLEY_MENU_FRAMES=1 captures intermediate title frames. The native proof additionally checks icon interpolation, immediate reduced title, early Play during the fade and a private lid reversal. Run satin-menu, chest-scale, chest-transfer, lantern and recovery at 1280×720. Phone dimensions are Mac player windows. Actual touch feel and final pacing remain for owner review.

The initial recovery run caught an out-of-range insertion when switching to About & roadmap. After isolating title composition, recovery, interface-motion and satin-menu passed again at 1280×720. The rerun player included a temporary, opt-in proof recorder for owner comparison. Neither that hook nor a logo fade ships. Packaged WebGL 809 passed the local Chrome opening and save flow with additional touch taps for the roadmap and its close button. The early screenshot showed the steady lantern and landscape before menu choices. No deployment.

Web tests ran before #368 moved About & roadmap to Settings. Opening and title-music assertions printed success, but the idle Node processes needed termination during cleanup. After integrating #368, repeated Mac recovery via Settings, interface-motion and satin-menu at 1280×720. The alternate staged logo is for preview only.
