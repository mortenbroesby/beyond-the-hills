#!/bin/bash
# Installed separately. Only trusted, successfully tested main pushes run locally.
set -euo pipefail
export PATH="/usr/local/bin:/opt/homebrew/bin:/usr/bin:/bin:/usr/sbin:/sbin"
export GH_PROMPT_DISABLED=1 GIT_TERMINAL_PROMPT=0
repo=mortenbroesby/beyond-the-hills
root="$HOME/Library/Application Support/Beyond the Hills/Release"
mkdir -p "$root/project"
cd "$root"
last=0
if [[ -s processed ]]; then last=$(cat processed); fi
# Only the latest push is eligible, even if an older success is available.
gh api "repos/$repo/actions/workflows/valley.yml/runs?event=push&branch=main&per_page=1" \
  --jq '.workflow_runs[] | [.run_number,.head_sha,.status,(.conclusion // "pending")] | @tsv' > runs.tmp
while read -r number sha status result; do
  (( number > last )) || continue
  [[ "$status" == completed ]] || break
  [[ "$result" == success ]] || continue
  [[ "$sha" =~ ^[0-9a-f]{40}$ && "$number" =~ ^[0-9]+$ ]]
  current=$(bash "$root/release-head.sh" "$repo" "$sha")
  [[ $current == true ]] || break
  tag="valley-$number-${sha:0:8}"
  echo "$(date -u) $tag"
  if ! gh release view "$tag" -R "$repo" --json isDraft --jq '.isDraft' | grep -qx false; then
    # Keep the user's checkout untouched. Never accept a pull request checkout.
    if [[ ! -d source.git ]]; then git init -q --bare source.git; fi
    git -C source.git -c http.version=HTTP/1.1 fetch -q "https://github.com/$repo.git" refs/heads/main:refs/heads/main
    git -C source.git merge-base --is-ancestor "$sha" FETCH_HEAD
    staging=$(mktemp -d "$root/input.XXXXXXXX")
    trap 'rm -r "$staging"' EXIT
    git -C source.git archive "$sha" Assets Packages ProjectSettings | tar xf - -C "$staging"
    for folder in Assets Packages ProjectSettings; do
      mkdir -p "project/$folder"
      rsync -a --delete --checksum "$staging/$folder/" "project/$folder/"
    done
    rm -r "$staging"
    trap - EXIT
    version=$(awk '/^m_EditorVersion:/{print $2}' project/ProjectSettings/ProjectVersion.txt)
    [[ "$version" =~ ^[0-9.]+f[0-9]+$ ]]
    editor="$HOME/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity"
    VALLEY_RELEASE="$number" "$root/unity-batch.sh" "$editor" -batchmode -nographics -quit -projectPath "$root/project" -buildTarget WebGL \
      -executeMethod ValleyBuild.Web -logFile "$root/build.log"
    grep -q 'Built Builds/Web' build.log
    (
      cd project/Builds/Web
      for asset in index.html manifest.webmanifest troll.png Build/{Dusk,DuskWide}.jpg Build/Web.{data,wasm,loader.js,framework.js}; do test -s "$asset"; done
      printf '{"version":"%s","commit":"%s"}\n' "$tag" "$sha" > version.json
      sed -i '' "s|Build/Web\\.\\([A-Za-z.]*\\)\"|Build/Web.\\1?v=$sha\"|g" index.html
      zip -q "$root/$tag.zip" index.html version.json manifest.webmanifest troll.png Build/{Dusk,DuskWide}.jpg Build/Web.{data,wasm,loader.js,framework.js}
    )
    mv "$tag.zip" valley.zip
    current=$(bash "$root/release-head.sh" "$repo" "$sha")
    [[ $current == true ]] || break
    if ! gh release view "$tag" -R "$repo" >/dev/null 2>&1; then
      gh release create "$tag" --draft --target "$sha" --title "Valley $number" \
        --notes "Unity web build of $sha. Play at https://beyond-the-hills.vercel.app/" -R "$repo"
    fi
    gh release upload "$tag" valley.zip --clobber -R "$repo"
    gh release edit "$tag" --draft=false -R "$repo"
  fi
  # Wait for the Pages deployment before processing another release.
  live=$(curl -fsS --max-time 25 "https://mortenbroesby.github.io/beyond-the-hills/version.json?v=$sha" || true)
  if [[ "$live" != *"$sha"* ]]; then
    if [[ ! -f dispatched || "$(cat dispatched)" != "$tag" ]]; then
      current=$(bash "$root/release-head.sh" "$repo" "$sha")
      [[ $current == true ]] || break
      gh workflow run pages.yml --ref main -f "tag=$tag" -R "$repo"
      echo "$tag" > dispatched
    fi
    break
  fi
  echo "$number" > processed.tmp
  mv processed.tmp processed
done < runs.tmp
