## 1. Working forge

- [x] 1.1 Test drive choice, power allocation, recovery and staffed output.
- [x] 1.2 Connect forge drives to placement, local grid and inspector.
- [x] 1.3 Reproduce the approved long-arm forge, stroke and impact in all orientations.
- [x] 1.4 Pose the assigned resident with apron, tongs and treadle, then restore normal work.
- [x] 1.5 Check the four round log columns and the clear view through the front.
- [x] 1.6 Inspect the partially filled bucket from the playable camera.

## 2. Review

- [x] 2.1 Review player views, phone controls, worker fit and reduced motion.
- [x] 2.2 Verify simulation, Mac and Web, record evidence and limitations.
- [ ] 2.3 Owner accepts the finished game view.

## Evidence

- Before implementation, the targeted wind build failed at the missing ForgeWheel API. Strict proposal validation passed for 332 entries.
- The focused WindChecks.Run test includes actual powered and riverside orders, returning one iron, a motor restored in service, removal and reconnection, feeder rejection and fallback. The full --wind path passed before the final test expansion. A standalone .NET runner passed the expanded checks against the same simulation sources.
- The presentation compiles with VALLEY_PROOF against Unity 6000.3.31f1 managed assemblies. Check the packaged player with -valleyScenario forge and forge-motion before accepting the visuals.
- The initial 1260×800 ProofMac forge scenario passed at 56a2eadc. Reviewing Forge2Lift and Forge11Lift showed the eave obscured the high stroke. Shorten and raise it for the roundwood pass. Recheck the packaged pose from five angles against Runa and recheck the independent belt and wheel clutches.
- At b2cb5d14 the desktop forge scenario passed with the full raised head visible beneath the revised roof. The five-angle fit review exposed a knee through the fixed apron panel. Fit the lower panel to the treadle stroke and bring the belt in at the back before acceptance.
- The a18c3cf2 Mac runs passed at 1260×800, 390×844 and 844×390. In the 144-frame clip the knee still showed during recovery. Check the fit at impact with the pedal raised, limit its return and bow the lower panel around the knee.
- d6d3397f, including #502. ValleyBuild.ProofMac and -valleyScenario forge passed at 1260×800, 390×844 and 844×390. Reviewed Forge2Lift, Forge3Impact, Forge11Lift, Forge16Lift, ForgeSteady, Forge18Idle and the four camera bearings. The hammer clears the eave and both palms stay within 0.018 world units of the grips. The 144-frame forge-motion recording covers all drives. Smith0/90/135/180/270 show the assigned worker beside standing Runa at peak treadle height. The knee clears the panel. The stiff lower leather still lifts as one piece.
- Village view, Forge9Controls and ForgeDrivePanel. The orders, install, recovery and Back controls stay inside their bottom panels on all three layouts, with no overlapping joystick in village mode. Phone dimensions here are Mac player windows. The proof seeds a workshop, then uses the real order and dispatch. It does not time the route from a fresh start or test physical phone input.
- d6d3397f passed ValleyBuild.Web, dotnet run --project Tests -c Release, locked restore and Release run of Tools/SimulationProperties and all six Tools/VillageLab/test_lab.py tests. No deployment.
- Tools/settings-web.cjs and Tools/screens-web.cjs passed with the candidate Web export in Chrome at desktop and emulated phone sizes. These verify ordinary controls and navigation, not a late-game forge in Web. In the 390-resident capture the joystick sits at bottom left and actions at bottom right. The existing note from Signe is outside the forge work.
- After integrating #501 at f1d6458e, rebuilt ProofMac and passed forge (1260×800 and 390×844), crew and runa-stride. The merge retains both grips for paired studs and the separate smith targets. Web and motion footage predate the #501 integration. Physical phone and owner visual acceptance remain open.
- aaf5e5ca. Rebuilt ProofMac and passed forge at 1260×800 and 390×844, plus the 144-frame forge-motion capture. Forge1Start in portrait and Forge2Lift and Forge6Turn on desktop show a recessed teal surface, stave ends, handle and two iron bands. The close portrait crop cuts into the right edge of the yard. The wider portrait view shows the complete bucket. The Web export predates this model-only adjustment.
