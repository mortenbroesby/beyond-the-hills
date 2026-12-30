## 1. Loose clusters
- [x] 1.1 Reproduce scattered starters and rectangular extra orders.
- [x] 1.2 Share automatic placement, retain hand painting and delivery.
- [x] 1.3 Check constrained land, recovery, food, scenarios and packaged views.
- [ ] 1.4 Owner visual acceptance.

## Verification

- Before implementation the four-facing test failed on the group count. Focused Release runs of ForagerChecks, VillageScenarioChecks and VillageHelpChecks passed, including a lone legal manual square, painted travel and recovery. The inn journeys fed 25/25 and 35/35. Eight berries for four villagers now prevented automatic fishing in the first journey. After verifying the journey, the takeover check explicitly empties the berry reserve to exercise reclaiming control. No assistance rule changed.
- ValleyBuild.ProofMac passed berry-garden (1280×800 and 390×844, three bearings each), forager and outdoor-work. Compare [open ground](../../../captures/Forager/Open.jpg), [beside a cottage](../../../captures/Forager/Clusters.jpg) and [portrait](../../../captures/Forager/Portrait.jpg). The fixtures remove competing trees and finds, add a road and run planting jobs. Fruit ages are staged for legibility. The cottage pushes one trio away from its yard.
- The latest inspector UI landed after these captures. Physical phone and fresh WebGL rendering remain untested. Owner review of placement in ordinary play remains open.
- The first CI run changed the Building Rush starting garden and overflowed the decision trace. Pinned the six original hand-painted starting cells in developer fixtures only. Release Tests --decisions reproduced the mill release at tick 2508 with 12,753 retained records and zero drops. No trace assertion or buffer size changed.
- Compared Easy 1 and 2, with zero and twelve starting loaves. The seventh arrival retained its original day and tick in all four cases. For Easy 1 without bread the third dawn now lacks two loaves and the bakery finishes a day earlier. Check admission while the bakery is still unfinished, including when both events occur on day four.
