## Decision
Keep the cumulative diff with rename detection disabled. Require the active metadata to be removed from its original location, the destination to be new under a valid archive date and the same change ID, and the original and archived files to match. Do not rely on Git pairing identical metadata from several changes. Other files retain their existing rules.

## Verification
Use temporary repositories with multiple identical manifests and both staged and committed changes. Prove that unrelated implementation, metadata copies, edits and mismatched paths still require active task coverage. Check the real archive independently of the tooling tasks. Review the older backlog separately because checked tasks alone do not establish current acceptance.
