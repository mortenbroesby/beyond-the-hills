## Design

Capture plank and stone availability for one hypothetical search only. Keep the existing weighted search, exact seeded tie keys including unrelated completed buildings, first-step replacement delay and stable discovery order. Seven possible additions give at most 128 distinct combinations. Keep temporary state local, with no mutable shared scratch storage. Never reuse inventory facts after a real delivery or worker decision.

Builder assignments retain descending rank, insertion order, the first attempt for status reporting and the existing crew limit. Reuse an observed crew count only until the next assignment. Leave worker eligibility to the scheduler.

## Risks

Equal costs and cheaper replacement paths can change the first order without changing the final workshops. Compare exact choices and full settlement traces. Also check blocked sites and simultaneous crews.
