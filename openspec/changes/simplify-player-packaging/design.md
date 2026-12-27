## Ownership

The five profiles inherit the checked-in project settings. CI already exports Assets, Packages and ProjectSettings together. A missing Valley scene must stop packaging instead of generating an empty replacement. Validate the first enabled scene before building. Restore the original bundle version in a finally block after numbered builds.

## Decision

Keep direct CLI builds optional for local checks. The CLI needed the explicit Editor bundle and a fresh keychain approval even with noninteractive flags. It does not run our packaging code. Preserve the existing Editor commands for unattended runs. Revert the builder change if the packaged identity, recovery or Web contract fails.
