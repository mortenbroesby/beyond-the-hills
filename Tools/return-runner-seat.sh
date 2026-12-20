#!/usr/bin/env bash
# Run only inside the disposable Linux editor. Never echo Unity's license logs.
set -euo pipefail
scratch=$(mktemp -d)
trap 'rm -rf "$scratch"' EXIT
cd "$scratch"
log="$scratch/return.log"
confirmed() {
  grep -Eqi 'Successfully returned ULF license|Successfully returned the entitlement license|License has been returned' "$log"
}
if [[ -f "$HOME/.local/share/unity3d/Unity/Unity_lic.ulf" ]]; then
  timeout 60 "$CLIENT" --return-ulf >"$log" 2>&1 || true
  if confirmed; then echo "Runner file seat returned"; exit 0; fi
fi
# An entitlement seat must be returned through the editor with the account.
# Do not load the game project or its Editor scripts in this process.
mkdir empty
for attempt in 1 2; do
  status=0
  timeout 90 "$EDITOR" -batchmode -nographics -logFile /dev/stdout -quit \
    -returnlicense -username "$UNITY_EMAIL" -password "$UNITY_PASSWORD" \
    -projectPath "$scratch/empty" >"$log" 2>&1 || status=$?
  if confirmed; then echo "Runner entitlement returned"; exit 0; fi
  echo "No return confirmation on attempt $attempt (editor exit $status)"
  if [[ $attempt == 1 ]]; then sleep 5; fi
done
exit 1
