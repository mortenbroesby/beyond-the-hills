- [x] 1. Check direct movement against obstruction and prevent false running.
- [x] 2. Add the approved painted pair and permanent caption without changing the gesture.
- [x] 3. Check packaged portrait, landscape and desktop, both sides of founding and both paces.
- [x] 4. Repair the Meadow proof’s workshop siting to reach the founded dial after the hall enlargement.

## Verification

Based on 446b723e. The packaged runa-pace check first failed at X −0.6481482 when a fir offset made a walk look like a run. Rebuilt ValleyBuild.ProofMac and passed runa-pace and dock at 390×844, 844×390 and 1280×720 with VALLEY_PHONE_INSETS=1. Runa crosses the fir both ways without running, settles against the river, slides along the bank and walks away. The larger hall’s sawmill clearance required moving the dock proof's sawmill one tile east.

Play → River Meadow → Start as Runa. The cap shows the selected pose, the caption names the next action. Verified idle, drag and release before and after founding. The dial remains in the lower-left cradle in portrait and at the lower-left safe edge in landscape. Desktop has no touch dial. Also inspected the portrait runa-stride sequence. Physical touch comfort and WebGL remain untested. Strict OpenSpec and cumulative coverage passed.

## First press clarification after #701

- [x] 5. Replace the crown with a short repeatable hint for the first tap only.
- [x] 6. Check both directions, timeout, cancellation, drag, idle and the packaged layouts.
- [x] 7. Check the first-use cue, immediate dismissal, later taps and a second journey.

After #701, rebuilt ValleyBuild.ProofMac with the smaller cue. Both runa-pace and dock passed at 390×844, 844×390 and 1280×720 with VALLEY_PHONE_INSETS=1. The first contact clears the hint and still counts toward the pair. Later single taps show the opposite action for 1.5 seconds. The portrait Field kit and landscape stick stayed anchored through drag and release. Desktop has no stick. Proof skips preference writes, so persistence across launches, physical touch and WebGL remain unverified.
