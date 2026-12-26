#!/usr/bin/env bash
# No network, editor, runner credentials or release writes.
set -euo pipefail
cd "$(dirname "$0")"
sha=aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa
other=bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb
gh() {
  case "$*" in
    "api repos/example/valley/git/ref/heads/main --jq .object.sha")
      [[ "$tip" != offline ]] || return 1
      echo "$tip" ;;
    "api repos/example/valley/compare/$GITHUB_SHA...main?per_page=1 --jq .merge_base_commit.sha")
      [[ "$base" != offline ]] || return 1
      echo "$base" ;;
    "api --paginate repos/example/valley/releases?per_page=100 "*)
      [[ "$existing" != offline ]] || return 1
      echo "$existing" ;;
    "release view valley-10-aaaaaaaa --json isDraft --jq .isDraft") echo false ;;
    *) return 2 ;;
  esac
}
export -f gh
export tip="$sha"
result=$(bash release-head.sh example/valley "$sha")
[[ $result == true ]]
tip=$other
result=$(bash release-head.sh example/valley "$sha")
[[ $result == false ]]
for tip in offline malformed ""; do
  if bash release-head.sh example/valley "$sha" >/dev/null 2>&1; then
    echo "Expected lookup failure" >&2
    exit 1
  fi
done
echo "Passed current, superseded and unavailable main checks"

# A started when current. B and C have since arrived, but A is still on main.
fixture=$(mktemp -d)
trap 'rm -r "$fixture"' EXIT
export GITHUB_OUTPUT="$fixture/output" GITHUB_REPOSITORY=example/valley
export GITHUB_SHA=$sha GITHUB_RUN_NUMBER=10 base=$sha
tip=$other
ln -s "$PWD" "$fixture/Tools"
(
  cd "$fixture"
  export existing=valley-10-aaaaaaaa
  printf '{"version":"%s","commit":"%s"}' "$existing" "$sha" > version.json
  zip -q valley.zip version.json
  bash Tools/publish-web.sh
  grep -Fx "tag=$existing" "$GITHUB_OUTPUT"
  rejected() {
    : > "$GITHUB_OUTPUT"
    if bash Tools/publish-web.sh; then echo "Unsafe release accepted" >&2; exit 1; fi
    [[ ! -s "$GITHUB_OUTPUT" ]]
  }
  for base in "$other" malformed offline ""; do rejected; done
  base=$sha
  for existing in valley-11-bbbbbbbb valley-10-bbbbbbbb offline; do rejected; done
  existing=valley-10-aaaaaaaa
  printf '{"version":"%s","commit":"%s"}' "$existing" "$other" > version.json
  zip -q valley.zip version.json
  rejected
)

# A sleeping fallback must not publish the previous successful run while the
# newest one is pending, or a stale success once the branch has moved.
export HOME="$fixture" candidate="$sha"
root="$HOME/Library/Application Support/Beyond the Hills/Release"
mkdir -p "$root"
cp release-head.sh "$root/"
gh() {
  case "$*" in
    "api repos/mortenbroesby/beyond-the-hills/actions/workflows/valley.yml/runs?event=push&branch=main&per_page=1 "*)
      printf '10\t%s\t%s\t%s\n' "$candidate" "$state" "$result" ;;
    "api repos/mortenbroesby/beyond-the-hills/git/ref/heads/main --jq .object.sha")
      echo "$tip" ;;
    *) echo "$*" >> "$HOME/unexpected"; return 1 ;;
  esac
}
export -f gh
state=pending result=pending bash release-mac.sh
state=completed result=success bash release-mac.sh
[[ ! -e "$HOME/unexpected" && ! -e "$root/processed" ]]
echo "Passed completed cloud publication and sleeping Mac selection"
