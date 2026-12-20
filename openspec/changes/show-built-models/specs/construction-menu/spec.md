## ADDED Requirements

### Requirement: Build shows finished models
The Build menu SHALL show each choice using the finished structure geometry, including the bridge.

#### Scenario: Browse
- **WHEN** a player scrolls through Build in portrait or landscape
- **THEN** each card depicts its completed model with the price or study requirement still readable and no project placed

#### Scenario: Site variants
- **WHEN** a player previews a valid cottage or sawmill site
- **THEN** the placement picture matches the cottage style or mill mechanism of that site

### Requirement: Visible locks
The menu and atlas SHALL distinguish research locks by greyscale artwork and explicit text.

#### Scenario: Locked to unlocked
- **WHEN** a study prerequisite is missing
- **THEN** its locked choices appear grey, explain the prerequisite on inspection and cannot be placed or studied

#### Scenario: Learn the prerequisite
- **WHEN** the village learns the required study
- **THEN** the matching choice returns to colour and normal interaction, even if materials for a permitted order are pending
