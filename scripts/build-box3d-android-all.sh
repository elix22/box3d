#!/bin/bash
# Box3D for every Android ABI the apps ship.
set -e
for ABI in arm64-v8a armeabi-v7a x86_64; do "$(dirname "$0")/build-box3d-android.sh" "$ABI" "${1:-Release}"; done
