## Design

Keep Site as the serialized owner and RoomVisit as the transient walker. Separate default furnishing and structural storage checks from movement. Check bounded chest addresses once, then use the existing accessibility test for enterable rooms. Retain the outdoor timber exception and empty-floor rules. Avoid per-cell closures, new persistent state and changes to inventory iteration order.

## Risks

Lofts use whole-building offsets. Unfinished sites use the small buffer. Pin these cases and exact defaults before extraction.
