## 1. Loose clusters
- [x] 1.1 Reproduce scattered starters and rectangular extra orders.
- [x] 1.2 Share automatic placement, retain hand painting and delivery.
- [x] 1.3 Check constrained land, recovery, food, scenarios and packaged views.
- [ ] 1.4 Owner visual acceptance.

## Verification

- Before implementation the four-facing test failed on the group count. Focused Release runs of ForagerChecks, VillageScenarioChecks and VillageHelpChecks passed, including a lone legal manual square, painted travel and recovery. The inn journeys fed 25/25 and 35/35. Eight berries for four villagers now prevented automatic fishing in the first journey. After verifying the journey, the takeover check explicitly empties the berry reserve to exercise reclaiming control. No assistance rule changed.
- ValleyBuild.ProofMac passed berry-garden (1280×800 and 390×844, three bearings each), forager and outdoor-work. Compare [open ground](../../../captures/Forager/Open.jpg), [beside a cottage](../../../captures/Forager/Clusters.jpg) and [portrait](../../../captures/Forager/Portrait.jpg). The fixtures remove competing trees and finds, add a road and run planting jobs. Fruit ages are staged for legibility. The cottage pushes one trio away from its yard.
- The latest inspector UI landed after these captures. Physical phone and fresh WebGL rendering remain untested. Owner review of placement in ordinary play remains open.
