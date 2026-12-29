## 1. Neighbour greetings
- [x] 1.1 Check shared stops, turn timing, interruptions and festival precedence in simulation.
- [x] 1.2 Show reciprocal gestures on the existing rig with reduced motion protection.
- [x] 1.3 Check the packaged Mac player and record evidence and limitations.
- [x] 1.4 Owner reviewed the original motion and requested the natural idle amendment below.

## Evidence

- Decisions 08, 13 and 27. The Release build of Tests ran to completion. The invited cottage walk resumes its greeting after a copy, and a delivery or reassignment stops it. Scheduled square visitors take turns and retain the festival dance.
- Unity 6000.3.31f1 ValleyBuild.ProofMac with `-valleyScenario greetings` passed. Reviewed Greeting, Nod, Reply and Quiet at 1280×720. Ida and Oskar face each other, exchange hand movements and lower their hands under reduced motion. The initial captures exposed an idle pose cache hit. The final cache includes hand and head motion, and the proof refreshes the world after advancing while paused.
- The square camera is staged close for inspection. Cottage interaction was checked in simulation only. Web, phone and owner assessment of the timing at normal play zoom remain open.

## 2. Arrival follow-up
- [x] 2.1 Check slow spacing and ordinary movement in a moving player sequence.
- [x] 2.2 Verify the first greeting and departure at village zoom, close up and with reduced motion.

Unity 6000.3.31f1 ValleyBuild.ProofMac with `-valleyScenario greetings` passed after sampling 20 individual frames instead of jumping to the first gesture. Before the fix a moving capture showed both actors striding in place through that gesture. After the fix, the same Mac square at camera sizes 7.5 and 1.6 showed planted feet, a greeting and reply, and normal departure. With reduced motion the pair stayed quiet until departure. Each temporary recording sampled 140 frames at 20 Hz. The nod remains subtle at village zoom. The capture used a staged square on base 53521d83. Phone gameplay and live cottage motion remain unverified.

## 3. Natural idle amendment
- [x] 3.1 Replace the alternating gestures with independent idle motion and update the pose checks.
- [x] 3.2 Inspect sustained motion at village and close zoom, reduced motion and return to walking.
- [x] 3.3 Owner approved the revised idle for merge.

Release simulation suite passed. Unity 6000.3.31f1 ProofMac greetings sampled each head joint after landing and checked motion, pause and reduced motion. Inspected 340-frame Mac captures at 20 Hz at camera sizes 1.6 and 7.5 and with reduced motion. In the staged 16-second rest the neighbours shift independently, keep their hands low, then walk away. The quiet sequence holds the pose. At village zoom the movement is subtle. Captures predate integration of #469. No game Web or physical phone check.

## Acceptance

[The approved idle](https://github.com/mortenbroesby/beyond-the-hills/pull/470) supersedes the earlier gesture choreography. After integration of #469 the packaged Mac greetings and trade-shift scenarios passed together. Coverage, simulation and replay passed on the reviewed head. The merge at 0b0ce0da was verified on remote main. The owner approved this version for merge. No physical phone game test or manual deployment was performed.
