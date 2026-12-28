## Match portraits

- [x] 1.1 Reproduce the arrival mismatch and check all names, future slots and local speakers.
- [x] 1.2 Bake matching portraits, share the model lookup and remove obsolete art paths.
- [x] 1.3 Inspect the roster and player screens across sizes, check repeat generation and document the workflow.
- [x] 1.4 Restore Journal access after My supper and verify the miller portrait with millstory.

## Evidence

- Before the change the childhood proof failed with “Portrait follows slot 19 for Marta”. It now checks all 64 named resident appearances at the original template, shuffled slot 0, first and last arrival slots and synthetic slot 43. The simulation capacity stays 32.
- Unity 6000.3.31f1 Mac player, ValleyBuild.ProofMac. The population scenario reproduced the committed 70-view sheet byte for byte. The 64 resident variants, traveller and five speakers use fitted meshes. Signe, Nils and Edda use the alternate camera for local conversations.
- Ran childhood, crowd, dock, lanternday and millstory at 480 × 852, 852 × 393 and 1280 × 800. Inspected both ends of People, the inn, post and mill speakers, and the anchored joystick at rest, steering and release before and after founding. Ran lantern, population and mill-yard at 480 × 852.
- The miller route first failed to open Journal after My supper. Closing the meal page now restores the trail. The proof stops at each destination before Runa resumes autonomous work. The alternate yard fixture starts the repair with a stocked rack and still verifies one log transferred and spent.
- Checked Tools/opening-web.cjs syntax with Node. The physical phone and built WebGL opening were not exercised locally.
