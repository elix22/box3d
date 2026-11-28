#!/bin/bash
# Build every Box3D library this machine can (CI builds them all: .github/workflows/build-libs.yml).
set -e
D="$(dirname "$0")"
case "$(uname -s)" in
    Darwin*) "$D/build-box3d-macos.sh" arm64; "$D/build-box3d-macos.sh" x86_64; "$D/build-box3d-ios.sh" ;;
    Linux*)  "$D/build-box3d-linux.sh" ;;
esac
if [ -n "$ANDROID_NDK$ANDROID_NDK_HOME" ]; then "$D/build-box3d-android-all.sh"; fi
if command -v emcmake > /dev/null; then "$D/build-box3d-web.sh"; fi
