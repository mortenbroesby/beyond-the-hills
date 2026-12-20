#!/usr/bin/env bash
# Package a clean ValleyBuild.Web export. Write valley.zip in the caller's directory.
set -euo pipefail
number=$1
sha=$2
[[ $number =~ ^[1-9][0-9]*$ && $sha =~ ^[0-9a-f]{40}$ ]]
output="$PWD/valley.zip"
cd Builds/Web
assets=(index.html manifest.webmanifest troll.png Build/{Dusk,DuskWide}.jpg Build/Web.{data,wasm,loader.js,framework.js})
for file in "${assets[@]}"; do test -s "$file" && test ! -L "$file" || exit 1; done
grep -Fq "productVersion:\"1.0.$number\"" index.html
grep -Fq ">v1.0.$number</span>" index.html
for asset in data wasm loader.js framework.js; do
  grep -Fq "Build/Web.$asset\"" index.html
done
sed -i "s|Build/Web\\.\\([A-Za-z.]*\\)\"|Build/Web.\\1?v=$sha\"|g" index.html
printf '{"version":"valley-%s-%s","commit":"%s"}\n' "$number" "${sha:0:8}" "$sha" > version.json
test ! -e "$output"
zip -q "$output" version.json "${assets[@]}"
