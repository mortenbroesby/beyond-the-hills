#!/usr/bin/env bash
# Called only from the serialized trusted main release job.
set -euo pipefail
number=$GITHUB_RUN_NUMBER
sha=$GITHUB_SHA
[[ $number =~ ^[1-9][0-9]*$ && $sha =~ ^[0-9a-f]{40}$ ]] || exit 1
tag="valley-$number-${sha:0:8}"
export GH_REPO="$GITHUB_REPOSITORY"
current=$(bash Tools/release-head.sh "$GITHUB_REPOSITORY" "$sha")
[[ $current == true ]] || exit 0
bash Tools/check-release-order.sh "$tag"
unzip -p valley.zip version.json | jq -e --arg tag "$tag" --arg sha "$sha" '.version==$tag and .commit==$sha'
echo "tag=$tag" >> "$GITHUB_OUTPUT"
if draft=$(gh release view "$tag" --json isDraft --jq .isDraft); then
  if [[ $draft == false ]]; then
    echo "Reusing published $tag"
    exit 0
  fi
else
  gh release create "$tag" --draft --target "$sha" --title "Valley $number" \
    --notes "Unity web build of $sha. Play at https://beyond-the-hills.vercel.app/"
fi
gh release upload "$tag" valley.zip --clobber
gh release edit "$tag" --draft=false
