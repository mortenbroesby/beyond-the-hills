## ADDED Requirements

### Requirement: Optional personal reeling
Personal shore fishing SHALL support faster catches with timed input without requiring participation.

#### Scenario: Passive cast
- **WHEN** Runa waits without input, mistimes her tap or a villager works a fishery
- **THEN** the ordinary timer and reward are unchanged

#### Scenario: Active cast
- **WHEN** Runa is fishing at the bank and the player taps Reel in the marked band
- **THEN** the remaining wait shortens once for that pass
- **AND** completion grants one ordinary catch and one ordinary skill update

#### Scenario: Interrupted cast
- **WHEN** pausing, loading, cancelling or starting another cast
- **THEN** pausing cannot advance play, restoring cannot repeat an attempt and cancellation grants nothing and carries no bonus into the next cast

### Requirement: One-thumb play
The fishing card SHALL expose stable touch targets and feedback for solo and village Runa.

#### Scenario: Play on a phone
- **WHEN** casting in portrait or short landscape
- **THEN** the player can see the float, timing cue and result and tap Reel or stop without covering the joystick or pack
