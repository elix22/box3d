#!/bin/bash
# Box3D for iOS (device): ./build-box3d-ios.sh [Release|Debug]  ->  libs/ios/<release|debug>/box3d.framework
set -e
source "$(dirname "$0")/common.sh"
BUILD_TYPE="${1:-Release}"
BUILD_DIR="$BOX3D_DIR/build-ios"
rm -rf "$BUILD_DIR"
cmake -S "$BOX3D_DIR" -B "$BUILD_DIR" -G Xcode "${BOX3D_CMAKE_COMMON[@]}" -DCMAKE_BUILD_TYPE="$BUILD_TYPE" \
    -DCMAKE_SYSTEM_NAME=iOS -DCMAKE_OSX_ARCHITECTURES=arm64 -DCMAKE_OSX_DEPLOYMENT_TARGET=15.0 \
    -DCMAKE_XCODE_ATTRIBUTE_CODE_SIGNING_ALLOWED=NO -DCMAKE_XCODE_ATTRIBUTE_DEVELOPMENT_TEAM="" \
    -DBOX3D_VALIDATE="$(validate_flag "$BUILD_TYPE")"
cmake --build "$BUILD_DIR" --config "$BUILD_TYPE" --target box3d
FW=$(find "$BUILD_DIR" -name "box3d.framework" -type d | head -1)
[ -n "$FW" ] || { echo "box3d.framework not found"; exit 1; }
OUT="$BOX3D_DIR/libs/ios/$(lower "$BUILD_TYPE")"
mkdir -p "$OUT"; rm -rf "$OUT/box3d.framework"; cp -R "$FW" "$OUT/box3d.framework"
/usr/libexec/PlistBuddy -c "Set :MinimumOSVersion 15.0" "$OUT/box3d.framework/Info.plist" 2>/dev/null \
  || /usr/libexec/PlistBuddy -c "Add :MinimumOSVersion string 15.0" "$OUT/box3d.framework/Info.plist"
file "$OUT/box3d.framework/box3d"
