# Marta hands her post to Lykke

In the packaged Mac player, open the hall’s daily report, then **Families → Households → Generations**. Runa can read the same histories from **Sky clock → Daily report**. Village manages the posts.

| Step | 1280×720 | 390×844 | 844×390 |
| --- | --- | --- | --- |
| Find Generations beside Back | [Desktop](Directory.jpg) | [Portrait](Directory390.jpg) | [Landscape](Directory844.jpg) |
| Count fed nights | [Desktop](Child.jpg) | [Portrait](Child390.jpg) | [Landscape](Child844.jpg) |
| Check the permanent choice | [Desktop](Confirm.jpg) | [Portrait](Confirm390.jpg) | [Landscape](Confirm844.jpg) |
| Inspect the successor after reload | [Desktop](Heir.jpg) | [Portrait](Heir390.jpg) | [Landscape](Heir844.jpg) |
| Return to the world | [Desktop](Return.jpg) | [Portrait](Return390.jpg) | [Landscape](Return844.jpg) |

## What happened

1. Sten was born on day 9 and [entered work on day 13](Grown.jpg). He finished a cottage. Marta could see [when retirement would open](Early.jpg).
2. Lykke was born on day 11 and finished her first cottage on day 15. Marta had served fourteen dawns. **Another successor** moved from Sten to [Lykke](Choice.jpg) for builder post 2.
3. **Review** led to **Cancel** at the same position. Cancel and Back left Marta in post. On a second visit, **Retire now** transferred the post once. [Marta remembered Lykke](Retired.jpg).
4. The player saved and reloaded. Lykke remembered Marta, post 1 stayed empty and both home numbers, hammer experience, equipped tools, chest log counts and latest meals matched. Lykke worked on [another cottage](Later.jpg) through completion. Twelve of twelve ate supper. After another reload Runa could inspect [Marta](Personal.jpg) and [Lykke](PersonalHeir.jpg) without a transfer action.

## Reproduce

Run the [succession scenario](../../Assets/Play/Proof/SuccessionProof.cs) with Unity 6000.3.31f1 `ValleyBuild.ProofMac`, hints off. Each run starts through River Meadow, Normal, Start with a village and I’ll build. The directory uses that public opening. The comparison then restarts the inhabited village at seed 9. It stages supplies, knowledge for the home if needed, no reserved haulers and two possession markers (Marta’s hammer and Lykke’s two chest logs). It advances simulation time and accepts guests directly. Births, ageing, construction, meals and the post transfer run through ordinary rules. The player uses bound controls for family policy, builder selection and the retirement decision.

On all three layouts the report holds the controls inside the book. Back stays in its footer. On phones the stick returns at the lower-left safe edge. Separate `dock` runs checked idle, drag and release before and after founding. These are automated player checks using submitted controls on a Mac. Physical touch, Web and first-time human comprehension remain untested here.
