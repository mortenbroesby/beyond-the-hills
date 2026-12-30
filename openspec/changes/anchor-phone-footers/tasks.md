## Work
- [x] 1. Audit bottom surfaces and compare inset layouts. Owner rejected extended backings.
- [x] 2. Lower the original rounded controls and limit steering to touch-first layouts.
- [x] 3. Verify phone inset fixtures, no-inset and desktop layouts in a packaged player.
- [x] 4. Check the curved lower border at rest, held and released.

## Verification

Decision 27. In the 390 × 844 fixture the dock moves down by 29 pixels. Five pixels of the bottom inset plus the field kit’s own margin keep the rounded lower border visible. Side and top insets stay in place. The first attempt to vary height once per refresh broke rapid journal navigation. Resolving height for the current panel also covers a second layout within that refresh.

- Built with `ValleyBuild.ProofMac`. Ran `VALLEY_PHONE_INSETS=1` at 390 × 844 and 844 × 390 with `-valleyScenario` set to dock, meadow-map, role-tab, builder-book, touch-kit, chest-scale, phone and worker-card. All 16 passed. Reviewed village, construction, character, inside and outside views.
- After tracing the bottom of the boot, repeated dock and touch-kit with the portrait inset. Ran dock, role-tab and runa-pace without simulated insets at both phone sizes and at 1280 × 720. Checked [rest, drag, release and desktop](../../../captures/PhoneFooters). The desktop dock proof checks for an absent pace dial.
- Ran the WebGL input selector directly in Chrome with Playwright. Desktop, narrow mouse, desktop touch emulation and a phone profile with a mouse hid steering. iPhone portrait and landscape, Android and simulated iPadOS desktop mode showed it.
- Run `python3 Tools/check-openspec.py origin/main` and `openspec validate --all --strict`. Remaining acceptance is physical phone gesture clearance and full WebGL touch play.

- [x] 5. Replace the idle dial with concept A and verify travel, release and desktop absence.

Concept A follow-up. Generated an original transparent boot from the selected sheet. Unity imports it at up to 128 pixels on Standalone and WebGL. The 34-unit cap moves up to 23 units inside the 59-unit base. Input still uses the full throw.

Built ProofMac with the capped import and ran `dock` and `runa-pace` with `VALLEY_PHONE_INSETS=1` at 390 × 844, 844 × 390 and 1280 × 720. All six passed. Reviewed [rest, hold, release, walk, run and landscape](../../../captures/WalkingBoot) and desktop without steering. The earlier full-resolution trial also passed touch-kit in portrait. No physical phone test.
