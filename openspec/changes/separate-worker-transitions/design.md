## Design

Keep selection, spacing, clock, steering and scheduling order unchanged. Dispatch one existing Work value per call. Split local transitions by destination, keeping route progress, arrival and unloading separate from order selection. Move processor timing into ProductionWork so the half-tick remainder, motor and district drive can be verified without a town. Use existing worker fields only. Keep the serialized classes, field order and enum values unchanged. No new packages, callbacks or per-step allocations.

## Risks

A full hall must retain a carried feeder load. Only fresh cargo returns seed. A rack receives a log once, and delivery at the sawmill is distinct from the next return trip. A worker handing in a final building part starts work without spending a work tick then. Verify transitions at one-tick boundaries plus whole-day lab and player runs.
