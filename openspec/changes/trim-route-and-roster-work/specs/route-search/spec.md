## ADDED Requirements
### Requirement: Preserve route and worker choices
The game SHALL reduce repeated lookup work without changing movement or work order.
#### Scenario: Mixed routes
- **WHEN** a resident walks uphill, returns downhill, or changes maps and bridge availability
- **THEN** cost and path retain the original direction, corner rules and tie order
#### Scenario: Competing workers
- **WHEN** crew slots fill before a named worker is visited
- **THEN** the named worker retains the reservation and other workers stay eligible according to live assignments
