#!/bin/bash
# Box3D for Linux x64: ./build-box3d-linux.sh [Release|Debug]  ->  libs/linux/X64/<release|debug>/libbox3d.so
set -e
source "$(dirname "$0")/common.sh"
BUILD_TYPE="${1:-Release}"
BUILD_DIR="$BOX3D_DIR/build-linux"
cmake -S "$BOX3D_DIR" -B "$BUILD_DIR" "${BOX3D_CMAKE_COMMON[@]}" -DCMAKE_BUILD_TYPE="$BUILD_TYPE" -DBOX3D_VALIDATE="$(validate_flag "$BUILD_TYPE")"
cmake --build "$BUILD_DIR" --config "$BUILD_TYPE" --target box3d -j "$(nproc)"
SRC=$(find "$BUILD_DIR" -name "libbox3d.so" -type f | head -1)
OUT="$BOX3D_DIR/libs/linux/X64/$(lower "$BUILD_TYPE")"
mkdir -p "$OUT"; cp "$SRC" "$OUT/libbox3d.so"; file "$OUT/libbox3d.so"
