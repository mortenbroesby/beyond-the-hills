## One journey to prove

Marta has no pickaxe, no money and no ore. She grows grain from wild seeds, sells her harvest, buys a basic pickaxe and walks to the public mine. She brings two ore home and uses a hall log to smelt iron. She can repeat that journey after every local seam and expedition deposit is empty.

## Why preserve the existing mines?

[Built quarries](../../../Assets/Simulation/Town.cs) supply stone. Their [underground entrances](../../../Assets/Simulation/Mining.cs) share 6, 12 and 18 ore. [Iron Tor](../../../Assets/Simulation/Expeditions.cs) yields two ore on each of three trips. Keep those 42 units finite. Try a slower public working face that trades time for ore, one unit per completed swing, with no lifetime limit. Reuse the pickaxe, carrying and smelting rules. The player should still prefer a productive nearby seam.

## A small market trial

Use one map-authored shop and one mine, with different locations and silhouettes per valley where useful. Reserve footprints and access, leave roads optional and player planned, and show directions from the map. Neither counts as a village building, employer or warehouse. The village cannot suspend, demolish or drain them. Resident interactions start outside with a tap, so entering buildings can evolve independently.

Try a personal purse and posted prices. Sell freshly grown grain from the pack, buy a basic pickaxe or other agreed essentials. Quote the amount, total, remaining balance and pack space before confirmation. Keep fresh seed accounting explicit. A sale is an export, so it cannot also credit the hall or return a communal seed. Check wild seed recovery with no bridge and no remaining seed stock. Do not let withdrawing free hall goods, recycling a purchase or buying and reselling generate money. Keep the fallback tool available even if ordinary wares sell out.

The owner requested the services and renewable access. A purse, catalogue, harvest eligibility, mine speed and shop supply rules are proposals to test. Compare the cost of the first replacement pickaxe with a normal craft before fixing prices. Keep building materials, iron and village logistics under their existing rules until separately reviewed.
