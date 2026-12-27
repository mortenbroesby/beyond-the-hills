- [x] 1. Reproduce the missing ready control and cover the playback paths.
- [x] 2. Add the ready menu action and vary village openers.
- [x] 3. Check responsive title layouts, mute, autoplay, village entry and saved returns.

## Evidence

- The original packaged Web 803 omitted the ready action. Tapping the intended row twice left Music enabled. The browser check now observes the page with user activation disabled before tapping, with captures separate from the first gesture.
- On local Unity Web 805 with the Satin menu from #361, `node Tools/title-music.cjs` passed in Chrome touch emulation. The suspended context started the title on one tap, the second muted it, and reload preserved mute. Starting a village and continuing the save on reload produced distinct Web Audio buffers (64.80 and 55.68 seconds).
- Inspected blocked.png and playing.png at 390×844, 844.png at 844×390 and 1280.png at 1280×720. The action stays in the title group below Settings and above the version for Play and Continue. No gameplay HUD or joystick changes.
- With autoplay allowed and no user activation, the HTML theme advanced past one second through Unity handoff. `node Tools/opening-web.cjs` passed opening, restore and replacement. `Tools/package-web.sh` estimated 51,319,396 of 55,000,000 startup bytes. No physical Safari or native player run.
- A temporary .NET harness ran the actual NextPiece method against stub preferences over 8,000 sessions including every prior opener, missing and stale names. All eligible first picks occurred, with six distinct pieces per round and no round-boundary repeats over 24,000 rounds.
