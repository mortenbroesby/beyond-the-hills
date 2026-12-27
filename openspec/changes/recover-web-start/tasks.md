- [x] 1. Reproduce a failed load and add a browser regression check using the current template.
- [x] 2. Add bounded recovery and a manual restart, retaining version, progress and saved data.
- [x] 3. Check both orientations, interrupted and successful startup, package validation wiring and retry safeguards.

## Evidence

Chrome with the template over real v248 player files, 390×844, aborted the first Web.data request. Before the change this reproduced an undefined subarray at Web.loader.js 1:17951. After the change a tap on Try again loaded the main menu with the same version. The original template also failed the new missing-script test.

Run node Tools/recover-web.cjs alongside Tools/smoke-web.cjs in the WebGL replay. Controlled startup exercises a missing script, hidden failure, one retry, repeated failure, late progress, a 45-second stall, recovery, storage retention and subsequent app switches. Inspected 844×390 and 390×844. The template alone changes startup. Physical iOS suspension and the owner's exact network conditions remain unverified.
