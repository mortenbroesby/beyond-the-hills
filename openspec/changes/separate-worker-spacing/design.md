## Decisions

Keep Town as the simulation authority. Derive a transient wall snapshot from GridFootprint on every pass even if the number of solids is unchanged. Read live feet after every correction and keep iteration and worker order. Do not retain coordinates in saves or cache across map changes. Keep Unity independent.

## Risks and verification

Split movement and spacing responsibilities and verify refreshed clearance after a same-count edit. Compare exact feet, state, costs, settlement replay, simulation properties and Mac player.
