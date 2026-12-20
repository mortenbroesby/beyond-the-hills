#!/bin/bash
set -euo pipefail

# On the publisher Mac, Core Audio can hang in AppleHDAHALPlugIn during
# device discovery, even with -nographics. Keep Unity audio and imports
# enabled. Only this process tree skips the built-in hardware driver.
driver=/System/Library/Extensions/AppleHDA.kext/Contents/PlugIns/AppleHDAHALPlugIn.bundle
if [[ -d "$driver" && -x /usr/bin/sandbox-exec ]]; then
  exec /usr/bin/sandbox-exec -p "(version 1)(allow default)(deny file-read* (subpath \"$driver\"))" "$@"
fi
exec "$@"
