#!/bin/bash
set -euo pipefail
root="$HOME/Library/Application Support/Beyond the Hills/Release"
label=dk.broesby.beyondthehills.publish
plist="$HOME/Library/LaunchAgents/$label.plist"
(cd "$(dirname "$0")/WebCache" && npm ci --ignore-scripts --no-audit --no-fund && npm run build)
mkdir -p "$root" "$HOME/Library/LaunchAgents"
install -m 700 "$(dirname "$0")/unity-batch.sh" "$root/unity-batch.sh"
install -m 700 "$(dirname "$0")/release-head.sh" "$root/release-head.sh"
install -m 700 "$(dirname "$0")/package-web.sh" "$root/package-web.sh"
install -m 700 "$(dirname "$0")/release-mac.sh" "$root/release-mac.sh"
install -m 600 "$(dirname "$0")/web-assets.py" "$(dirname "$0")/valley-cache.js" "$root/"
cat > "$plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0"><dict>
  <key>Label</key><string>$label</string>
  <key>ProgramArguments</key><array><string>/bin/bash</string><string>$root/release-mac.sh</string></array>
  <key>RunAtLoad</key><true/>
  <key>StartInterval</key><integer>90</integer>
  <key>StandardOutPath</key><string>$root/releases.log</string>
  <key>StandardErrorPath</key><string>$root/releases.log</string>
</dict></plist>
PLIST
plutil -lint "$plist"
launchctl bootout "gui/$UID/$label" 2>/dev/null || true
launchctl bootstrap "gui/$UID" "$plist"
