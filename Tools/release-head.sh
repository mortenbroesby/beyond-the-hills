#!/usr/bin/env bash
# Print a boolean only on a successful lookup. Callers must propagate errors.
set -euo pipefail
tip=$(gh api "repos/$1/git/ref/heads/main" --jq .object.sha)
[[ $tip =~ ^[0-9a-f]{40}$ && $2 =~ ^[0-9a-f]{40}$ ]] || exit 1
if [[ $tip == "$2" ]]; then
  echo true
else
  echo "Skipping $2 because main is now $tip" >&2
  echo false
fi
