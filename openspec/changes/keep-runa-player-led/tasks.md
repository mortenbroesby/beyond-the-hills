## Player authority

- [x] 1. Reserve idle assistance for Village and validate authority on restore. Check fishing, timber, explicit jobs and earned loads.
- [x] 2. Remove automatic handoff prompts and update the affected player journeys and decision records.
- [x] 3. Replay both roles, the mill, fishing and daylight delivery across desktop and phone layouts. Review controls, restore and CI.
- [x] 4. Check selection on the walk and at the bank separately. Verify Reel, Stop and a spent attempt through restore and a role change.
- [x] 5. Check control at the woodcutter gate after a loaded restore, including the absence of an empty trip to the hall.
- [x] 6. Put off the letter if shown and inspect the carried fish without obscuring it in the close portrait view.

## Playing as Runa

Unity 6000.3.31f1 ProofMac on 178e517a with this change. In `opening-mill` use Play → River Meadow → Normal → Start as Runa, hints off. Found the village, take grain to Nils, reload during grinding and let it finish. [Collect the flour](../../../captures/FirstHalfHour/README.md#two-trips-home) without a takeover or a walk back. In `quiet-yard`, switch to Runa with a catch already on its way. The catch arrives before she can fish again.

| Window | Join the cast | Wait at the rack |
| --- | --- | --- |
| 390×844 | [Stop and Reel](../../../captures/PlayerControl/Joined390.jpg) | [Field kit](../../../captures/PlayerControl/Rack390.jpg) |
| 844×390 | [Stop and Reel](../../../captures/PlayerControl/Joined844.jpg) | [Field kit](../../../captures/PlayerControl/Rack844.jpg) |
| 1280×720 | [Stop and Reel](../../../captures/PlayerControl/Joined1280.jpg) | [Mouse controls](../../../captures/PlayerControl/Rack1280.jpg) |

In `village-help` the prepared village starts work after 160 ticks. Select Runa before the first cast. She stops and stays under control for 360 ticks. Return to Village, wait for the line, select Runa, reload and reel. After switching away and back through another save the spent attempt stays spent. Stop leaves Runa waiting. Restore a load of timber and select her before delivery. The rack gains one log. She stays put for another 360 ticks. The fishing controls sit directly above the dock. The stick stays against the lower left edge on both phone layouts.

Replayed `village-help`, `carry-fish`, `opening-mill`, `quiet-yard`, `market-day` and `role-tab` in all three windows. Checks use automated inputs and batched time. No physical touch or WebGL run for this handoff. The simulation tests include a rejected personal idle timer and a rejected automatic walk under player control.

At close zoom in portrait, an arrival letter covered the fish. In the revised proof, choose Later before inspecting [the catch](../../../captures/PlayerControl/Delivery390.jpg). Ordinary notifications are unchanged. Additional desktop runs passed for `river-orders`, `harbour`, `return-walk`, `opening-knot` and `quiet-camp`.
