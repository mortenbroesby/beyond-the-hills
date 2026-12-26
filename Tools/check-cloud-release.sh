#!/usr/bin/env bash
# A later merge may be waiting. Only publish commits still reachable from main.
set -euo pipefail
[[ $GITHUB_SHA =~ ^[0-9a-f]{40}$ ]]
base=$(gh api "repos/$GITHUB_REPOSITORY/compare/$GITHUB_SHA...main?per_page=1" --jq .merge_base_commit.sha)
if [[ "$base" != "$GITHUB_SHA" ]]; then
  echo "Cannot confirm $GITHUB_SHA is on main" >&2
  exit 1
fi
bash Tools/check-release-order.sh "$1"
