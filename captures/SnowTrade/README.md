# A trade with Snowstead

As Runa, follow the rumour to Snowstead and choose a gift. Meet the growers again and choose **Snowstead trade**. Propose a price, then switch to Village and open **More → Explore and trade → Snowstead trade**. Closing leaves the proposal alone. Village can decline it, send the shipment or cancel before settlement. Payment comes from village stores.

| Step | 1280×720 | 390×844 | 844×390 |
| --- | --- | --- | --- |
| Meet the growers | [Desktop](Arrival.jpg) | [Portrait](Arrival390.jpg) | [Landscape](Arrival844.jpg) |
| Compare prices as Runa | [Desktop](GrainOffers.jpg) | [Portrait](GrainOffers390.jpg) | [Landscape](GrainOffers844.jpg) |
| Approve as Village | [Desktop](GrainReview.jpg) | [Portrait](GrainReview390.jpg) | [Landscape](GrainReview844.jpg) |
| Reload in transit | [Desktop](GrainJourney.jpg) | [Portrait](GrainJourney390.jpg) | [Landscape](GrainJourney844.jpg) |
| Wait for payment | [Desktop](GrainDelay.jpg) | [Portrait](GrainDelay390.jpg) | [Landscape](GrainDelay844.jpg) |
| Confirm delivery | [Desktop](GrainDelivered.jpg) | [Portrait](GrainDelivered390.jpg) | [Landscape](GrainDelivered844.jpg) |
| Check the extra bed and supper | [Desktop](GrainInvite.jpg) | [Portrait](GrainInvite390.jpg) | [Landscape](GrainInvite844.jpg) |
| Walk back on day three | [Desktop](GrainReturn.jpg) | [Portrait](GrainReturn390.jpg) | [Landscape](GrainReturn844.jpg) |
| Return to growers | [Desktop](GrainStores.jpg) | [Portrait](GrainStores390.jpg) | [Landscape](GrainStores844.jpg) |
| Return to millers | [Desktop](FlourStores.jpg) | [Portrait](FlourStores390.jpg) | [Landscape](FlourStores844.jpg) |

## Where the goods went

Both branches started with nine planks, seven stone, five grain and no flour in the village. Snowstead had three grain and two flour. The same 828-tick round trip took place in both directions of trade. The first dispatch was cancelled. On the second, both parties waited when only one payment item remained on arrival. Restoring the original payment stock let the shipment settle once.

| Choice | Village on day three | Snowstead on day three | Production each dawn before the cap |
| --- | --- | --- | --- |
| Two planks for three grain | 7 planks, 7 stone, 8 grain, 0 flour | 2 planks, 6 grain, 4 flour | 3 grain and 1 flour |
| Two stone for two flour | 9 planks, 5 stone, 5 grain, 2 flour | 2 stone, 5 grain, 4 flour | 1 grain and 2 flour |

Runa walked home after the first delivery. After two dawns Elin was waiting at the square. Welcoming her changed six residents to seven and two free beds to one. The account identified her after reload and on Runa’s return. The [simulation checks](../../Tests/ExchangeChecks.cs) compare her harvest with a later occupant of the same roster slot.

## How to repeat the comparison

Run `exchange` with Unity 6000.3.31f1 ProofMac. The [player test](../../Assets/Play/Proof/ExchangeProof.cs) opens River Meadow with hints off, chooses Start with a village and I’ll build, then uses Normal seed 9 for a matched comparison. It prepares public stock, saves after the straw lesson, forks the save, submits screen actions and role/menu commands, simulates travel, injects a payment shortage, replenishes stores and advances two dawns. It checks reloads in transit, during the shortage and either side of the invitation. These are Mac windows with automated input. Hardware touch, Web and unprompted human discovery need separate evidence.

The trade and guest panels group actions inside the centred frame. Outside the panel the meeting prompt sits above the field kit. On both phone layouts the joystick rests at the lower left. Repeat `dock` before and after founding to compare rest, drag and release.
