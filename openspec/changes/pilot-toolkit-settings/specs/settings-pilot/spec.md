## ADDED Requirements

### Requirement: Isolated title Settings trial
The comparison SHALL retain title behavior and leave ordinary players unchanged.

#### Scenario: Settings interaction
- **WHEN** a player opens trial Settings from the title and activates any of the five rows
- **THEN** only that setting changes and it follows the existing preference lifetime

#### Scenario: Navigation
- **WHEN** the player visits the roadmap and returns, closes Settings or presses Escape
- **THEN** navigation returns to the expected panel and hidden trial controls cannot receive input

#### Scenario: Layout and comparison
- **WHEN** a narrow or wide viewport displays Settings in either mode
- **THEN** the version, five rows and navigation fit and the comparison records captures and matched frame timing

#### Scenario: Ordinary build
- **WHEN** the trial define is absent
- **THEN** no retained panel or comparison instrumentation is created

### Requirement: Reviewable design refinement
The pilot SHALL show a distinct hierarchy for sound, controls and play while retaining the established materials and actions.

#### Scenario: Owner comparison
- **WHEN** desktop and portrait captures are compared
- **THEN** the candidate separates groups, keeps every option visible and presents a clear primary return action
