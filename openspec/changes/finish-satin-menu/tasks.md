## 1. Main menu
- [x] 1.1 Exercise the fresh, trial and saved states.
- [x] 1.2 Generate the text-free Satin artwork and apply it only to Landing.
- [x] 1.3 Review full screens in the packaged player, run strict validation and record evidence.

## Evidence

- Owner selected Satin from the Brass variations. Decision 27. I want to spot Play and return to my journey. Only Landing uses the new artwork. Original daylight paintings, native labels, focus, command rectangles, Settings and loading stay in place.
- Rendered with node Tools/satin-menu.cjs using playwright-core and installed Chrome. A second render in an empty staging directory produced a byte-identical PNG.
- Unity 6000.3.31f1 ValleyBuild.ProofMac with scripted satin-menu and recovery passed at 390×844, 844×390 and 1280×720. Inspected Builds/Hour-{width}-satin-menu/{Fresh,Trial,Saved,Journey,Settings}.png. One lower-centre or left stack leaves the traveller visible with the version immediately below. No gameplay joystick on the title. Inlays clear Continue and the undecorated trial fits Try expansion. Regular game restores Play. Settings and roadmap return, Play opens the journey, cancelling New valley preserves Continue and the saved Runa journey resumes.
- git diff --cached --check, python3 Tools/check-openspec.py origin/main and openspec validate --all --strict passed. Browser study presses checked at three sizes. Packaged WebGL, physical touch and manual mouse feedback not tested. Next owner check is the feel of the bevel on device.
