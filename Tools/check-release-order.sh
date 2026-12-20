#!/usr/bin/env bash
set -euo pipefail
[[ $1 =~ ^valley-([1-9][0-9]*)-[0-9a-f]{8}$ ]] || exit 1
number=${BASH_REMATCH[1]}
# Include drafts so an interrupted newer upload is never overtaken by a retry.
tags=$(gh api --paginate "repos/$GITHUB_REPOSITORY/releases?per_page=100" --jq '.[].tag_name')
while read -r tag; do
  if [[ $tag =~ ^valley-([1-9][0-9]*)- && $tag != "$1" ]] && (( BASH_REMATCH[1] >= number )); then
    echo "Refusing to overwrite $tag with $1" >&2
    exit 1
  fi
done <<< "$tags"
