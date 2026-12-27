## Build and review

- [x] 0. Offer both starts and restore a saved role directly. Verify temporary planning and the handoff back.
- [x] 1. Separate role identity, handoff and time controls.
- [x] 2. Add illustrated resident work and pack access with contextual feedback.
- [x] 3. Add village needs, an actionable priority and direct management controls.
- [x] 4. Exercise cancellation, both roles and site actions in the packaged player.
- [x] 5. Play on touch and mouse, inspect captures, refine and record limits.
- [x] 5.1 Check preview costs, shortage, cancellation and distinct work icons in the packaged and web players.
- [ ] 6. Review hierarchy, feel and thumb reach with the owner before adoption.

## Evidence

Based on 90db508, built Mac with Unity 6000.3.31f1 via Tools/unity-batch.sh and ValleyBuild.Mac. Ran the packaged player with `-valleyProof "$PWD/Builds/Proof"`. Verified both starts, 40 seconds without an automatic order in Village, checkpoint restore, paused-site inspection, cancelled release with a selected square, resumption of stewardship, and preview cancellation. All passed. Ran `dotnet run --project Tests -c Release` (21 groups).

The first wide captures obscured the centre of the village with two stacked bars. Moved identity and time to opposite edges at wide aspect ratios. The first clean WebGL trial exposed the missing construction cost on the shortcut. Added a comparison of the cost and free supplies and tested a windmill with no stone. Replaced confusing duplicate symbols for a pack, windmill, sickle, trees and stones.

## Integrated checks on b211cb8

Rebuilt after integrating the settlement fields and keeper. All 22 simulation groups passed. Ran the packaged proof at 390×844 and 1280×720. Both passed, including farm care, four keeper bearings, restored offering, save rejection, the new role cases and the [no-stone check](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageCost.png). Compared [starting choices](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ChooseRole.png), [resident action](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentWork.png), [drawer](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentDrawer.png) and [village priorities](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillagePlan.png).

## WebGL playtest

Clean Unity export with ValleyBuild.Web. Drove the packaged player with Chrome via Playwright. Three runs completed without console or page errors.

- [Resident touch, 390×844](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentTouch.png). Closed the lesson, opened and closed Tools, gathered, asked to switch and backed out. The same soil was selected with six seeds. [Planted two beds](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentPairTouch.png), resized to landscape and back, packed a harvest and explicitly gave the grain at the hall. The receipt showed one grain and one seed. Confirmed Village, saved to title and used Continue to restore Village directly.
- [Village touch](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageTouch.png). Chose Village from a fresh start. Compared the windmill cost via Build with the woodcutter cost via Plan site. Cancelled both previews and Road. Checked Goods from planks and the daily report from beds. [Landscape view](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageWideTouch.png) at 844×390.
- Mouse, 1000×660. Placed a woodcutter, suspended it, closed inspection and followed the [paused job](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PausedJob.png) back to its site. Inspection left it suspended. Resumed work, returned to Marta and delivered a harvest directly. Liv ordered the sawmill.

Physical phone reach, Safari and Windows still need review. The owner should judge whether the resident suggestion stays useful after the first harvest and whether management priorities feel clear. The current suggestion covers gardening and fresh grain. Other personal jobs are in Tools.

## Clear the village view · 21 December 2026
- [x] 7. Check map hit testing for automatic, manual and suspended work. Preserve site inspection.
- [x] 8. Remove the entire project row and its unused suggestion logic. Reposition narrow rotation controls and update help.
- [x] 9. Verify both packaged layouts, the camp, the services drawer and checkpoint recovery. Record evidence and limitations.

### Village view evidence
- OpenSpec d8620ec preceded implementation on 257070f. Decisions 19, 26 and 27. The [village](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Growth.png) and [phone view](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PhoneVillagePlan.png) keep the same toolbar. [More](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageCommands.png) includes Mayor and Buildings. The [camp](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitCamp.png) keeps Build and direct inspection.
- Unity 6000.3.31f1 `ValleyBuild.Mac` and packaged `-valleyProof` at 1280×720 and 390×844 both reported VALLEY PASS. The former row centre accepts map input and the toolbar centre remains protected during planning, manual control, paused construction and founding. Checked site inspection, harvest, council handoff, same-build restore and foreign checkpoint rejection. All 57 groups passed with `dotnet run --project Tests -c Release`.
- Reviewed both layouts. No physical phone, manual mouse or new WebGL export in this pass. The remaining owner review concerns thumb reach and discoverability of More.
