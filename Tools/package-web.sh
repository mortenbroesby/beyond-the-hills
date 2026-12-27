#!/usr/bin/env bash
# Package a clean ValleyBuild.Web export. Write valley.zip in the caller's directory.
set -euo pipefail
number=$1
sha=$2
[[ $number =~ ^[1-9][0-9]*$ && $sha =~ ^[0-9a-f]{40}$ ]]
output="$PWD/valley.zip"
cd Builds/Web
assets=(index.html manifest.webmanifest troll.png Build/{Dusk,DuskWide}.jpg Build/Web.{data,wasm,loader.js,framework.js})
# Only archive referenced sheets. Incremental exports may contain older hashes.
if grep -Fq 'surface.valleyArt=' index.html; then
  [[ -d Build/Art && ! -L Build/Art ]]
  sheets=()
  while IFS= read -r sheet; do
    sheets+=("$sheet")
  done < <(grep -Eo 'Build/Art/[A-Za-z]+-[0-9a-f]{32}\.(jpg|png)' index.html | sort -u)
  [[ ${#sheets[@]} -eq 10 ]] || { echo "Expected ten web illustrations" >&2; exit 1; }
  assets+=("${sheets[@]}")
fi
for file in "${assets[@]}"; do test -s "$file" && test ! -L "$file" || exit 1; done
grep -Fq "productVersion:\"1.0.$number\"" index.html
grep -Fq ">v1.0.$number</span>" index.html
for asset in data wasm loader.js framework.js; do
  grep -Fq "Build/Web.$asset\"" index.html
done
sed "s|Build/Web\\.\\([A-Za-z.]*\\)\"|Build/Web.\\1?v=$sha\"|g" index.html > index.html.tmp
mv index.html.tmp index.html
printf '{"version":"valley-%s-%s","commit":"%s"}\n' "$number" "${sha:0:8}" "$sha" > version.json
test ! -e "$output"
zip -q "$output" version.json "${assets[@]}"
