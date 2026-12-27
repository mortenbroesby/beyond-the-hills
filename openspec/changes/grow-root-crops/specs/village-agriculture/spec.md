## ADDED Requirements

### Requirement: Root crops reach supper
Players SHALL be able to grow carrots and potatoes in gardens and crew-managed fields and feed villagers with delivered produce.

#### Scenario: The player paints mixed crops
- **WHEN** a player chooses wheat, barley, carrots or potatoes and confirms reachable ground
- **THEN** the order preserves the chosen crop, consumes its appropriate seed at sowing and displays distinct stages on continuous detailed soil

#### Scenario: A farmer carries roots
- **WHEN** a worker harvests carrots or potatoes and a checkpoint is restored during delivery
- **THEN** the correct harvest reaches the gate once, returns mixed seed and provides two or four root servings respectively without producing grain

#### Scenario: Supper and the next planting
- **WHEN** the village eats delivered roots and orders another round
- **THEN** servings are consumed normally and the crew follows repeat, once or finish without duplicating seed or bypassing grain storage

#### Scenario: Personal gardening
- **WHEN** Runa grows and returns carrots or potatoes
- **THEN** the same pantry receives the harvest and mixed seed is recovered

#### Scenario: A phone player selects a crop
- **WHEN** field controls appear in portrait or landscape
- **THEN** all four choices remain accessible and anchored, with planting feedback for the chosen crop
