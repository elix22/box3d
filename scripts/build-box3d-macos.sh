#!/bin/bash
# Box3D for macOS: ./build-box3d-macos.sh [arm64|x86_64] [Release|Debug]  ->  libs/macos/<arm64|X64>/<release|debug>/libbox3d.dylib
set -e
source "$(dirname "$0")/common.sh"
ARCH="${1:-arm64}"; BUILD_TYPE="${2:-Release}"
ARCH_DIR="$ARCH"; [ "$ARCH" = "x86_64" ] && ARCH_DIR="X64"
BUILD_DIR="$BOX3D_DIR/build-macos-$ARCH"
cmake -S "$BOX3D_DIR" -B "$BUILD_DIR" "${BOX3D_CMAKE_COMMON[@]}" -DCMAKE_BUILD_TYPE="$BUILD_TYPE" \
    -DCMAKE_OSX_ARCHITECTURES="$ARCH" -DCMAKE_OSX_DEPLOYMENT_TARGET=11.0 -DBOX3D_VALIDATE="$(validate_flag "$BUILD_TYPE")"
cmake --build "$BUILD_DIR" --config "$BUILD_TYPE" --target box3d -j 8
SRC=$(find "$BUILD_DIR/bin" -name "libbox3d*.dylib" -type f | head -1)
OUT="$BOX3D_DIR/libs/macos/$ARCH_DIR/$(lower "$BUILD_TYPE")"
mkdir -p "$OUT"; rm -f "$OUT"/libbox3d*.dylib
cp "$SRC" "$OUT/libbox3d.dylib"
install_name_tool -id "@loader_path/libbox3d.dylib" "$OUT/libbox3d.dylib"
codesign --force --sign - "$OUT/libbox3d.dylib"
file "$OUT/libbox3d.dylib"
