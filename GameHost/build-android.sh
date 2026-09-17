#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$SCRIPT_DIR"

dotnet restore GameHost.csproj
dotnet build GameHost.csproj -c Release -f net10.0-android

APK="$(find "$SCRIPT_DIR/bin/Release/net10.0-android" -type f -name '*.apk' | head -n 1 || true)"

if [[ -z "$APK" ]]; then
  echo "ERROR: APK was not produced."
  exit 1
fi

echo "APK: $APK"
